#lang typed/racket

(require "Estructuras.rkt"
         "Importar.rkt"
         "Generacion.rkt"
         "Filtrado.rkt"
         "Output.rkt")

;; ============================================================
;; MAIN - CEmestre
;; ============================================================

(: quitar-tilde (-> Char Char))
(define (quitar-tilde ch)
  (case ch
    [(#\á) #\a] [(#\Á) #\A]
    [(#\é) #\e] [(#\É) #\E]
    [(#\í) #\i] [(#\Í) #\I]
    [(#\ó) #\o] [(#\Ó) #\O]
    [(#\ú) #\u] [(#\Ú) #\U]
    [(#\ñ) #\n] [(#\Ñ) #\N]
    [else ch]))

;; Normaliza la carrera para formar un nombre de archivo seguro (igual que C)
(: sanitizar-para-archivo (-> String String))
(define (sanitizar-para-archivo texto)
  (let loop ([chars : (Listof Char) (string->list texto)]
             [acum : (Listof Char) '()])
    (cond
      [(null? chars)
       (let ([limpios (if (and (pair? acum) (char=? (car acum) #\_))
                          (cdr acum)
                          acum)])
         (list->string (reverse limpios)))]
      [else
       (let ([c (quitar-tilde (car chars))])
         (cond
           [(or (char-alphabetic? c) (char-numeric? c) (char=? c #\_) (char=? c #\-))
            (loop (cdr chars) (cons c acum))]
           [(char-whitespace? c)
            (if (and (pair? acum) (not (char=? (car acum) #\_)))
                (loop (cdr chars) (cons #\_ acum))
                (loop (cdr chars) acum))]
           [else
            (loop (cdr chars) acum)]))])))

(: resolver-ruta-salida (-> (U String #f) Preferencia String))
(define (resolver-ruta-salida ruta-explicita preferencias)
  (if (string? ruta-explicita)
      ruta-explicita
      (let ([carrera-limpia (sanitizar-para-archivo (Preferencia-carrera preferencias))])
        (if (string=? carrera-limpia "")
            "combinaciones_salida.json"
            (string-append "combinaciones_salida_" carrera-limpia ".json")))))

(: cargar-lista-cursos (-> String (Listof Curso)))
(define (cargar-lista-cursos ruta-catalogo)
  (let ([datos (leer-json-intermedio ruta-catalogo)])
    (if (hash? datos)
        (let ([cursos-json (hash-ref datos 'cursos (lambda () #f))])
          (if (list? cursos-json)
              (map parsear-curso cursos-json)
              (error 'cargar-lista-cursos
                     "El campo 'cursos' no existe o no es una lista.")))
        (error 'cargar-lista-cursos
               "La raiz del catalogo JSON debe ser un objeto."))))

(: imprimir-preferencias (-> Preferencia Void))
(define (imprimir-preferencias preferencias)
  (displayln "\n========== PREFERENCIAS DEL ESTUDIANTE ==========")
  (writeln preferencias)
  (displayln "================================================="))

(: imprimir-lista-cursos (-> (Listof Curso) Void))
(define (imprimir-lista-cursos lista-cursos)
  (displayln "\n=============== CATALOGO DE CURSOS ===============")
  (printf "Total de cursos cargados: ~a\n" (length lista-cursos))
  (for ([curso (in-list lista-cursos)]
        [numero (in-naturals 1)])
    (printf "\n[~a] ~a - ~a (Bloque ~a | Area: ~a)\n"
            numero
            (Curso-codigo curso)
            (Curso-nombre curso)
            (Curso-bloque curso)
            (Curso-area curso))
    (writeln curso))
  (displayln "\n================ FIN DEL CATALOGO ================"))

(: guardar-combinaciones (-> String (Sequenceof Combinacion) Void))
(define (guardar-combinaciones ruta-salida combinaciones)
  (exportar-combinaciones-json ruta-salida combinaciones))

(: ejecutar-main (-> String String (U String #f) Void))
(define (ejecutar-main ruta-preferencias ruta-catalogo ruta-salida-opcional)
  (let* ([preferencias : Preferencia
                        (leer-preferencias-estudiante ruta-preferencias)]
         [lista-cursos : (Listof Curso)
                       (cargar-lista-cursos ruta-catalogo)]
         [ruta-salida : String
                      (resolver-ruta-salida ruta-salida-opcional preferencias)])

    (imprimir-preferencias preferencias)
    (imprimir-lista-cursos lista-cursos)

    ;; Pipeline 100% perezoso basado en Streams:
    (let* ([stream-generado (generar-combinaciones-stream lista-cursos preferencias)]
           [stream-filtrado (filtrar-por-creditos
                             stream-generado
                             (Preferencia-creditos-min preferencias)
                             (Preferencia-creditos-max preferencias))]
           [secuencia-salida (stream->secuencia stream-filtrado)])

      (guardar-combinaciones ruta-salida secuencia-salida))

    (printf "\nCombinaciones generadas mediante streams, filtradas y exportadas con éxito en: ~a\n"
            ruta-salida)
    (void)))

(module+ main
  (let* ([argumentos (current-command-line-arguments)]
         [n-args (vector-length argumentos)])
    (if (or (= n-args 2) (= n-args 3))
        (with-handlers
            ([exn:fail?
              (lambda ([e : exn:fail])
                (eprintf "ERROR: ~a\n" (exn-message e))
                (exit 1))])
          (ejecutar-main (vector-ref argumentos 0)
                         (vector-ref argumentos 1)
                         (if (= n-args 3) (vector-ref argumentos 2) #f)))
        (begin
          (eprintf "Uso: generador.exe <estudiante.json> <catalogo.json> [salida.json]\n")
          (eprintf "Ejemplo: racket main.rkt \"../Data/Estudiantes/Estudiante_CE_1.json\" \"../catalogo_salida_Ingenieria_en_Computadores.json\"\n")
          (exit 1)))))