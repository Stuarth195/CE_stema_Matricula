:- module(main_prolog, [
    main/0,
    evaluar_combinacion/3,
    resultado_exportable/2,
    resultados/1,
    procesar_combinaciones/3,
    construir_reporte/2
]).

:- use_module('Motor_Logico/Evaluador.pl', [evaluar_combinacion/4]).
:- use_module(library(lists), [member/2, sum_list/2, min_list/2, max_list/2]).
:- use_module(library(filesex), [make_directory_path/1]).
:- use_module('Exportador_JSON.pl', [exportar_archivo/2]).
:- use_module('Entrada.pl', [
    combinacion/2,
    obtener_politicas/1,
    cargar_datos/2
]).

% Obtiene una instantanea de la entrada. No modifica hechos.
datos_entrada(Combinaciones, Politicas) :-
    obtener_politicas(Politicas),
    findall(combinacion(Id, Cursos), combinacion(Id, Cursos), Combinaciones).

% Consulta por ID o enumera todas las combinaciones por backtracking.
evaluar_combinacion(Id, Cumple, Razon) :-
    obtener_politicas(Politicas),
    combinacion(Id, Cursos),
    evaluar_combinacion(Cursos, Politicas, Cumple, Razon).

% Construye el resultado enriquecido de una combinacion usando el motor logico.
% Contrato de curso: curso(Codigo, Grupo, Creditos, Carrera, Area, Bloque).
resultado_combinacion(combinacion(Id, Cursos), Politicas, Resultado) :-
    evaluar_combinacion(Cursos, Politicas, Cumple, Razon),
    findall(
        curso_salida{
            codigo:Codigo,
            grupo:Grupo,
            creditos:Creditos,
            carrera:Carrera,
            area:Area,
            bloque:Bloque
        },
        member(curso(Codigo, Grupo, Creditos, Carrera, Area, Bloque), Cursos),
        CursosDetalle
    ),
    findall(C, member(curso(_, _, C, _, _, _), Cursos), ListaCreditos),
    sum_list(ListaCreditos, CreditosTotales),
    findall(B, member(curso(_, _, _, _, _, B), Cursos), ListaBloques),
    ( ListaBloques = []
    -> BloqueMin = 0, BloqueMax = 0
    ;  min_list(ListaBloques, BloqueMin),
       max_list(ListaBloques, BloqueMax)
    ),
    Dispersion is BloqueMax - BloqueMin,
    Resultado = resultado{
        id:Id,
        cumple:Cumple,
        razon:Razon,
        creditos_totales:CreditosTotales,
        bloque_min:BloqueMin,
        bloque_max:BloqueMax,
        dispersion_bloques:Dispersion,
        cursos:CursosDetalle
    }.

% Interfaz por ID para consultar un resultado o enumerarlos.
resultado_exportable(Id, Resultado) :-
    obtener_politicas(Politicas),
    combinacion(Id, Cursos),
    resultado_combinacion(combinacion(Id, Cursos), Politicas, Resultado).

% Nucleo de integracion: recibe datos ya cargados, devuelve todos los resultados.
% No imprime, no lee archivos y no escribe JSON.
procesar_combinaciones(Combinaciones, Politicas, Resultados) :-
    findall(Resultado,
        (member(Combinacion, Combinaciones),
         resultado_combinacion(Combinacion, Politicas, Resultado)),
        Resultados).

% Construye el objeto final con resumen estadistico y lista de combinaciones.
construir_reporte(Resultados, Reporte) :-
    length(Resultados, Total),
    findall(1, (member(R, Resultados), R.cumple == true), ValidasLista),
    length(ValidasLista, Validas),
    Rechazadas is Total - Validas,
    Reporte = reporte{
        resumen: resumen{
            total_evaluadas: Total,
            validas: Validas,
            rechazadas: Rechazadas
        },
        combinaciones: Resultados
    }.

% Devuelve la lista de diccionarios lista para serializar.
resultados(Resultados) :-
    datos_entrada(Combinaciones, Politicas),
    procesar_combinaciones(Combinaciones, Politicas, Resultados).

% Punto de entrada CLI para swipl.
% Uso: swipl -q -s Main.pl -g main -t halt -- [combinaciones.json] [Politica.pl] [salida.json]
main :-
    current_prolog_flag(argv, Argv),
    ( Argv = [RutaJSON, RutaPolitica, RutaSalida]
    -> true
    ;  Argv = [RutaJSON, RutaPolitica]
    -> RutaSalida = '../outputs/catalogo_de_salida_prolog.json'
    ;  RutaJSON = '../outputs/catalogo_de_salida_racket.json',
       RutaPolitica = 'Politica.pl',
       RutaSalida = '../outputs/catalogo_de_salida_prolog.json'
    ),
    file_directory_name(RutaSalida, DirSalida),
    make_directory_path(DirSalida),
    cargar_datos(RutaJSON, RutaPolitica),
    datos_entrada(Combinaciones, Politicas),
    procesar_combinaciones(Combinaciones, Politicas, Resultados),
    construir_reporte(Resultados, Reporte),
    exportar_archivo(Reporte, RutaSalida),
    length(Combinaciones, CantidadEntrada),
    length(Resultados, CantidadSalida),
    format('Combinaciones evaluadas: ~d~nResultados exportados a ~w: ~d~n',
        [CantidadEntrada, RutaSalida, CantidadSalida]).