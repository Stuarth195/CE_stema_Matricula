#lang typed/racket

(require typed/json)
(require "Estructuras.rkt")
(require "Importar.rkt")

;; ============================================================
;; PRUEBAS DE IMPORTACION DE PREFERENCIAS DEL ESTUDIANTE
;;
;; Ejecutar todas:    racket PruebasPreferencias.rkt
;; Ejecutar una sola: racket PruebasPreferencias.rkt curso-interes|preferencia|todas [ruta_estudiante.json]
;; ============================================================

(: ruta-archivo-pref-default String)
(define ruta-archivo-pref-default
  "../Data/Estudiantes/Estudiante_CE_1.json")

(: mostrar-encabezado (-> String Void))
(define (mostrar-encabezado nombre)
  (newline)
  (displayln "============================================================")
  (printf "  ~a\n" nombre)
  (displayln "============================================================"))

(: obtener-lista-json (-> Any Symbol (Listof Any)))
(define (obtener-lista-json objeto clave)
  (if (hash? objeto)
      (let ([valor (hash-ref objeto clave (lambda () '()))])
        (if (list? valor) valor '()))
      '()))

(: primer-objeto-json (-> (Listof Any) String Any))
(define (primer-objeto-json elementos descripcion)
  (cond
    [(null? elementos)
     (error 'Pruebas (format "No se encontraron ~a en el JSON de preferencias." descripcion))]
    [(hash? (car elementos)) (car elementos)]
    [else
     (error 'Pruebas
            (format "El primer elemento de ~a no es un objeto JSON." descripcion))]))

(: cargar-json-pref (-> String Any))
(define (cargar-json-pref ruta)
  (unless (file-exists? ruta)
    (error 'Pruebas
           (format "No existe el archivo JSON de preferencias en la ruta:\n~a" ruta)))
  (let ([datos (leer-json-intermedio ruta)])
    (unless (hash? datos)
      (error 'Pruebas "La raiz del archivo JSON de preferencias debe ser un objeto."))
    datos))

(: imprimir-preferencia (-> Preferencia Void))
(define (imprimir-preferencia pref)
  (printf "Carnet: ~a | Carrera: ~a\n"
          (Preferencia-carnet pref)
          (Preferencia-carrera pref))
  (printf "Créditos Min: ~a | Créditos Max: ~a\n"
          (Preferencia-creditos-min pref)
          (Preferencia-creditos-max pref))
  (displayln "Cursos de interés:")
  (for ([ci (Preferencia-cursos-interes pref)])
    (printf "  - Curso: ~a | Grupos: ~a\n"
            (Curso-Interes-codigo ci)
            (Curso-Interes-grupos ci))))

(: prueba-curso-interes (-> Any Void))
(define (prueba-curso-interes datos)
  (mostrar-encabezado "PRUEBA 1/2 - CURSO-INTERES (INDIVIDUAL)")
  (let* ([curso-json (primer-objeto-json (obtener-lista-json datos 'cursos_interes)
                                         "cursos_interes")]
         [curso-interes (parsear-curso-interes curso-json)])
    (displayln "Objeto Curso-Interes importado:")
    (displayln curso-interes)
    (printf "Código: ~a | Grupos preferidos: ~a\n"
            (Curso-Interes-codigo curso-interes)
            (Curso-Interes-grupos curso-interes))
    (displayln "--- FIN DE PRUEBA 1 ---")))

(: prueba-preferencia (-> Any Void))
(define (prueba-preferencia datos)
  (mostrar-encabezado "PRUEBA 2/2 - PREFERENCIA COMPLETA")
  (let ([preferencia (parsear-preferencia datos)])
    (displayln "Objeto Preferencia completo importado:")
    (displayln preferencia)
    (imprimir-preferencia preferencia)
    (displayln "--- FIN DE PRUEBA 2 ---")))

(module+ main
  (define argumentos (current-command-line-arguments))
  (define n-args (vector-length argumentos))

  (: seleccion String)
  (define seleccion
    (if (zero? n-args) "todas" (vector-ref argumentos 0)))

  (: ruta String)
  (define ruta
    (if (= n-args 2) (vector-ref argumentos 1) ruta-archivo-pref-default))

  (when (> n-args 2)
    (error 'Pruebas "Use: racket PruebasPreferencias.rkt [curso-interes|preferencia|todas] [ruta_estudiante.json]"))
  (unless (member seleccion '("curso-interes" "preferencia" "todas"))
    (error 'Pruebas "Opcion invalida. Use curso-interes, preferencia o todas."))

  (printf "Archivo JSON Preferencias: ~a\n" ruta)
  (let ([datos (cargar-json-pref ruta)])
    (cond
      [(string=? seleccion "curso-interes") (prueba-curso-interes datos)]
      [(string=? seleccion "preferencia")   (prueba-preferencia datos)]
      [else
       (prueba-curso-interes datos)
       (prueba-preferencia datos)
       (newline)
       (displayln "=== FINALIZARON LAS PRUEBAS DE PREFERENCIAS ===")])))