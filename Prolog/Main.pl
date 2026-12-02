:- module(main_prolog, [
    main/0,
    evaluar_combinacion/3,
    resultado_exportable/2,
    resultados/1,
    procesar_combinaciones/3
]).

:- use_module('Motor_Logico/Evaluador.pl', [evaluar_combinacion/4]).
:- use_module(library(lists), [member/2]).
:- use_module('Exportador_JSON.pl', [exportar_archivo/2]).







% UNICA DEPENDENCIA TEMPORAL: sustituir por el modulo real de Claudio.
% El proveedor debe exportar combinacion/2 y obtener_politicas/1.
:- use_module('Entrada_Simulada.pl', [combinacion/2, obtener_politicas/1]).












% Obtiene una instantanea de la entrada. No modifica hechos.
datos_entrada(Combinaciones, Politicas) :-
    obtener_politicas(Politicas),
    findall(combinacion(Id, Cursos), combinacion(Id, Cursos), Combinaciones).

% Consulta por ID o enumera todas las combinaciones por backtracking.
evaluar_combinacion(Id, Cumple, Razon) :-
    obtener_politicas(Politicas),
    combinacion(Id, Cursos),
    evaluar_combinacion(Cursos, Politicas, Cumple, Razon).

% Construye el resultado de una combinacion usando el motor existente.
% Se conservan el ID y los pares curso-grupo.
% Los diccionarios son datos Prolog, no texto JSON ni archivos.
resultado_combinacion(combinacion(Id, Cursos), Politicas, Resultado) :-
    evaluar_combinacion(Cursos, Politicas, Cumple, Razon),
    findall(par{codigo:Codigo, grupo:Grupo},
        member(curso(Codigo, Grupo, _, _, _), Cursos), Pares),
    Resultado = resultado{id:Id, cursos:Pares, cumple:Cumple, razon:Razon}.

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

% INTERFAZ PARA DAVID: recibe una lista de diccionarios lista para serializar.
resultados(Resultados) :-
    datos_entrada(Combinaciones, Politicas),
    procesar_combinaciones(Combinaciones, Politicas, Resultados).

% Ejecucion de demostracion: muestra exactamente los datos que procesa.
% Cuando la integracion este lista, se puede quitar este debug sin alterar
% resultados/1 ni procesar_combinaciones/3.
main :-
    datos_entrada(Combinaciones, Politicas),
    format('~n=== INPUT: DATOS RECIBIDOS DE CLAUDIO ===~n', []),
    format('Politicas: ~q~n~n', [Politicas]),
    forall(member(Combinacion, Combinaciones),
        format('~q.~n', [Combinacion])),
    procesar_combinaciones(Combinaciones, Politicas, Resultados),
    exportar_archivo(Resultados, '../catalogo_resultados.json'),
    format('~n=== OUTPUT: DATOS PARA DAVID (ANTES DE JSON) ===~n', []),
    forall(member(Resultado, Resultados),
        format('~q.~n', [Resultado])),
    length(Combinaciones, CantidadEntrada),
    length(Resultados, CantidadSalida),
    format('~nCombinaciones recibidas: ~d~nResultados entregados: ~d~n',
        [CantidadEntrada, CantidadSalida]).
