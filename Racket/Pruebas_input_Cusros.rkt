#lang typed/racket

(require typed/json)
(require "Estructuras.rkt")
(require "Importar.rkt")

;; ============================================================
;; PRUEBAS DE IMPORTACION DESDE EL JSON REAL GENERADO POR C
;;
;; Ejecutar todas:    racket Pruebas.rkt
;; Ejecutar una sola: racket Pruebas.rkt horario|grupo|curso|todas [ruta_catalogo.json]
;; ============================================================

(: ruta-archivo-default String)
(define ruta-archivo-default
  "../catalogo_salida_Ingenieria_en_Computadores.json")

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
     (error 'Pruebas (format "No se encontraron ~a en el JSON." descripcion))]
    [(hash? (car elementos)) (car elementos)]
    [else
     (error 'Pruebas
            (format "El primer elemento de ~a no es un objeto JSON." descripcion))]))

(: cargar-json (-> String Any))
(define (cargar-json ruta)
  (unless (file-exists? ruta)
    (error 'Pruebas
           (format "No existe el archivo JSON en la ruta:\n~a" ruta)))
  (let ([datos (leer-json-intermedio ruta)])
    (unless (hash? datos)
      (error 'Pruebas "La raiz del archivo JSON debe ser un objeto."))
    datos))

(: imprimir-horario-info (-> Horario-info Void))
(define (imprimir-horario-info horario)
  (printf "Dia: ~a | Inicio: ~a | Fin: ~a\n"
          (or (Horario-info-dia horario) "No asignado")
          (or (Horario-info-inicio horario) "No asignado")
          (or (Horario-info-fin horario) "No asignado")))

(: prueba-horario (-> Any Void))
(define (prueba-horario datos)
  (mostrar-encabezado "PRUEBA 1/3 - HORARIO-INFO (INDIVIDUAL)")
  (let* ([curso-json (primer-objeto-json (obtener-lista-json datos 'cursos)
                                         "cursos")]
         [grupo-json (primer-objeto-json (obtener-lista-json curso-json 'grupos)
                                         "grupos del primer curso")]
         [bloque-json (primer-objeto-json (obtener-lista-json grupo-json 'bloques)
                                          "bloques del primer grupo")]
         [horario (parsear-horario-info bloque-json)])
    (displayln "Objeto Horario-info importado:")
    (displayln horario)
    (imprimir-horario-info horario)
    (displayln "--- FIN DE PRUEBA 1 ---")))

(: prueba-grupo (-> Any Void))
(define (prueba-grupo datos)
  (mostrar-encabezado "PRUEBA 2/3 - GRUPO (INDIVIDUAL)")
  (let* ([curso-json (primer-objeto-json (obtener-lista-json datos 'cursos)
                                         "cursos")]
         [grupo-json (primer-objeto-json (obtener-lista-json curso-json 'grupos)
                                         "grupos del primer curso")]
         [grupo (parsear-grupo grupo-json)])
    (displayln "Objeto Grupo importado:")
    (displayln grupo)
    (displayln "--- FIN DE PRUEBA 2 ---")))

(: prueba-curso (-> Any Void))
(define (prueba-curso datos)
  (mostrar-encabezado "PRUEBA 3/3 - CURSO (GENERAL)")
  (let* ([curso-json (primer-objeto-json (obtener-lista-json datos 'cursos)
                                         "cursos")]
         [curso (parsear-curso curso-json)])
    (displayln "Objeto Curso completo importado:")
    (displayln curso)
    (printf "Carrera: ~a | Codigo: ~a | Bloque: ~a | Area: ~a\n"
            (Curso-carrera curso)
            (Curso-codigo curso)
            (Curso-bloque curso)
            (Curso-area curso))
    (displayln "--- FIN DE PRUEBA 3 ---")))

(module+ main
  (define argumentos (current-command-line-arguments))
  (define n-args (vector-length argumentos))

  (: seleccion String)
  (define seleccion
    (if (zero? n-args) "todas" (vector-ref argumentos 0)))

  (: ruta String)
  (define ruta
    (if (= n-args 2) (vector-ref argumentos 1) ruta-archivo-default))

  (when (> n-args 2)
    (error 'Pruebas "Use: racket Pruebas.rkt [horario|grupo|curso|todas] [ruta_catalogo.json]"))
  (unless (member seleccion '("horario" "grupo" "curso" "todas"))
    (error 'Pruebas "Opcion invalida. Use horario, grupo, curso o todas."))

  (printf "Archivo JSON: ~a\n" ruta)
  (let ([datos (cargar-json ruta)])
    (cond
      [(string=? seleccion "horario") (prueba-horario datos)]
      [(string=? seleccion "grupo")   (prueba-grupo datos)]
      [(string=? seleccion "curso")   (prueba-curso datos)]
      [else
       (prueba-horario datos)
       (prueba-grupo datos)
       (prueba-curso datos)
       (newline)
       (displayln "=== FINALIZARON LAS TRES PRUEBAS ===")])))