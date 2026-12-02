#lang typed/racket

(provide (all-defined-out))

;; 1. Estructura para los bloques horarios de cada grupo
(struct Horario-info ([dia : (U String #f)]
                      [inicio : (U String #f)]
                      [fin : (U String #f)]) #:transparent)

;; 2. Estructura para los grupos de un curso
(struct Grupo ([numero : Integer]
               [Horario-Grupo : (Listof Horario-info)]) #:transparent)

;; 3. Estructura principal para los cursos (actualizada para Etapa 3: bloque y area)
(struct Curso ([carrera : String]
               [codigo : String]
               [nombre : String]
               [creditos : Integer]
               [bloque : Integer]
               [area : String]
               [grupos : (Listof Grupo)]
               [requisitos : (Listof String)]
               [correquisito : (U String #f)]
               [choca-con-alguno : Boolean]
               [puede-matricular : Boolean]) #:transparent)

;; 4. Estructura actualizada para las preferencias del estudiante (JSON unificado con C)
(struct Preferencia ([carnet : String]
                     [carrera : String]
                     [cursos-interes : (Listof Curso-Interes)]
                     [creditos-min : Integer]
                     [creditos-max : Integer]) #:transparent)

;; 4.1 Estructura auxiliar para asociar un curso con los grupos de interés específicos
(struct Curso-Interes ([codigo : String]
                       [grupos : (Listof Integer)]) #:transparent)

;; 5. Estructura para las combinaciones válidas
(struct Combinacion ([pares : (Listof (Pairof Curso Grupo))]
                     [creditos-totales : Integer]
                     [carreras-origen : (Listof String)]) #:transparent)