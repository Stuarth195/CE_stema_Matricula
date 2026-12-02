:- module(pruebas_motor_logico, [
    combinacion_ejemplo/2,
    politicas_ejemplo/1,
    evaluar_combinacion_ejemplo/3,
    resultado_exportable_ejemplo/2,
    resultados_ejemplo/1,
    mostrar_json_ejemplo/0
]).

:- use_module('balance_Carrera.pl').
:- use_module('Limite_Area.pl').
:- use_module('Incompatibilidades.pl').
:- use_module('Evaluador.pl').
:- use_module(library(plunit)).
:- use_module(library(http/json)).

% ============================================================
% 1. DATOS FICTICIOS: simulan Entrada.pl y Politicas.pl.
% No corresponden a politicas ni a cursos oficiales del TEC.
% curso(Codigo, Grupo, Creditos, Carrera, Area).
% ============================================================

max_porcentaje(computadores, 80).
max_porcentaje(electronica, 80).
max_cursos_area(2).
incompatibles(a, b).
incompatibles(x, y).

% Adaptador de hechos a la lista que recibe el motor logico.
politica_ejemplo(max_porcentaje(Carrera, Maximo)) :-
    max_porcentaje(Carrera, Maximo).
politica_ejemplo(max_cursos_area(Maximo)) :-
    max_cursos_area(Maximo).
politica_ejemplo(incompatibles(Codigo1, Codigo2)) :-
    incompatibles(Codigo1, Codigo2).

politicas_ejemplo(Politicas) :-
    findall(Politica, politica_ejemplo(Politica), Politicas).

% 1: valida; 70% computadores, 30% electronica.
combinacion_ejemplo(1, [
    curso(c1, 1, 4, computadores, programacion),
    curso(c2, 2, 3, computadores, matematica),
    curso(e1, 1, 3, electronica, circuitos)
]).

% 2: solo incumple balance (90% computadores).
combinacion_ejemplo(2, [
    curso(c9, 1, 9, computadores, programacion),
    curso(e9, 1, 1, electronica, circuitos)
]).

% 3: solo incumple limite de area (3 cursos de programacion).
combinacion_ejemplo(3, [
    curso(c3, 1, 3, computadores, programacion),
    curso(c4, 2, 3, computadores, programacion),
    curso(e3, 1, 4, electronica, programacion)
]).

% 4: solo incumple incompatibilidad; orden invertido.
combinacion_ejemplo(4, [
    curso(b, 2, 4, electronica, circuitos),
    curso(a, 1, 4, computadores, programacion)
]).

% 5: incumple las tres reglas; debe reportar balance.
combinacion_ejemplo(5, [
    curso(a, 1, 4, computadores, programacion),
    curso(b, 2, 4, electronica, circuitos),
    curso(c5, 1, 8, computadores, programacion),
    curso(c6, 1, 8, computadores, programacion)
]).

% 6: incumple area e incompatibilidad; debe reportar area.
combinacion_ejemplo(6, [
    curso(x, 1, 2, computadores, programacion),
    curso(y, 1, 2, computadores, programacion),
    curso(e6, 1, 4, electronica, programacion)
]).

% ============================================================
% 2. EJEMPLO DE INTEGRACION: referencia para Main.pl.
% Estos predicados NO son el Main definitivo.
% ============================================================

% Entrada: Id conocido o libre. Salida: veredicto y razon.
% Con Id libre, el backtracking recorre todas las combinaciones.
evaluar_combinacion_ejemplo(Id, Cumple, Razon) :-
    combinacion_ejemplo(Id, Cursos),
    politicas_ejemplo(Politicas),
    evaluar_combinacion(Cursos, Politicas, Cumple, Razon).

% Construye el formato JSON acordado (sin escribir archivos).
resultado_exportable_ejemplo(Id, Resultado) :-
    combinacion_ejemplo(Id, Cursos),
    politicas_ejemplo(Politicas),
    evaluar_combinacion(Cursos, Politicas, Cumple, Razon),
    findall(_{codigo:Codigo, grupo:Grupo},
        member(curso(Codigo, Grupo, _, _, _), Cursos), Pares),
    Resultado = _{id:Id, cursos:Pares, cumple:Cumple, razon:Razon}.

% Recopila todas las soluciones por backtracking.
resultados_ejemplo(Resultados) :-
    findall(Resultado, resultado_exportable_ejemplo(_, Resultado), Resultados).

% Muestra el JSON en consola, sin alterar el sistema de archivos.
mostrar_json_ejemplo :-
    resultados_ejemplo(Resultados),
    json_write_dict(current_output, Resultados, [width(0)]),
    nl.

% ============================================================
% 3. PRUEBAS AUTOMATICAS (PLUnit).
% Ejecutar: swipl -q -s Motor_Logico/Pruebas.pl -g run_tests -t halt
% ============================================================

:- begin_tests(balance).

test(valida) :-
    combinacion_ejemplo(1, C), politicas_ejemplo(P), cumple_balance(C, P).

test(supera_maximo, [fail]) :-
    combinacion_ejemplo(2, C), politicas_ejemplo(P), cumple_balance(C, P).

test(exactamente_en_maximo) :-
    C = [curso(a,1,8,computadores,programacion), curso(b,1,2,electronica,circuitos)],
    cumple_balance(C, [max_porcentaje(computadores,80), max_porcentaje(electronica,20)]).

test(una_carrera_maximo_100) :-
    cumple_balance([curso(a,1,4,computadores,programacion)], [max_porcentaje(computadores,100)]).

test(una_carrera_maximo_80, [fail]) :-
    cumple_balance([curso(a,1,4,computadores,programacion)], [max_porcentaje(computadores,80)]).

test(sin_politica_carrera, [fail]) :-
    cumple_balance([curso(a,1,4,computadores,programacion)], []).

test(carrera_ausente_no_requiere_politica) :-
    cumple_balance([curso(a,1,4,computadores,programacion)], [max_porcentaje(computadores,100)]).

test(multimodo_carrera_conocida, true(Totales == [7])) :-
    combinacion_ejemplo(1,C), findall(T, creditos_carrera(C,computadores,T), Totales).

test(multimodo_carrera_libre, true(Pares == [computadores-7,electronica-3])) :-
    combinacion_ejemplo(1,C), findall(Carrera-T, creditos_carrera(C,Carrera,T), Pares).

test(carrera_no_presente, [fail]) :-
    combinacion_ejemplo(1,C), creditos_carrera(C,otra,_).

:- end_tests(balance).

:- begin_tests(area).

test(valida) :-
    combinacion_ejemplo(1,C), politicas_ejemplo(P), cumple_limite_area(C,P).

test(supera_maximo, [fail]) :-
    combinacion_ejemplo(3,C), politicas_ejemplo(P), cumple_limite_area(C,P).

test(exactamente_en_maximo) :-
    C = [curso(a,1,4,computadores,programacion), curso(b,2,3,electronica,programacion)],
    cumple_limite_area(C,[max_cursos_area(2)]).

test(maximo_cero, [fail]) :-
    cumple_limite_area([curso(a,1,4,computadores,programacion)],[max_cursos_area(0)]).

test(sin_politica, [fail]) :-
    cumple_limite_area([],[]).

test(cuenta_cursos_no_creditos) :-
    cumple_limite_area([curso(a,1,9,computadores,programacion)],[max_cursos_area(1)]).

:- end_tests(area).

:- begin_tests(incompatibilidades).

test(sin_incompatibilidades) :-
    combinacion_ejemplo(1,C), politicas_ejemplo(P), cumple_incompatibilidades(C,P).

test(par_directo, [fail]) :-
    C = [curso(a,1,4,computadores,programacion), curso(b,1,4,electronica,circuitos)],
    cumple_incompatibilidades(C,[incompatibles(a,b)]).

test(par_invertido, [fail]) :-
    combinacion_ejemplo(4,C), politicas_ejemplo(P), cumple_incompatibilidades(C,P).

test(simetria_predicado) :-
    once(cursos_incompatibles(b,a,[incompatibles(a,b)])).

test(par_en_el_final, [fail]) :-
    C = [curso(c1,1,2,computadores,matematica), curso(x,1,3,computadores,programacion), curso(y,1,3,electronica,circuitos)],
    cumple_incompatibilidades(C,[incompatibles(x,y)]).

test(un_curso) :-
    cumple_incompatibilidades([curso(a,1,4,computadores,programacion)],[incompatibles(a,b)]).

test(sin_pares_declarados) :-
    combinacion_ejemplo(4,C), cumple_incompatibilidades(C,[]).

:- end_tests(incompatibilidades).

:- begin_tests(evaluador).

test(valida) :- once(evaluar_combinacion_ejemplo(1,true,ninguna)).
test(rechazo_balance) :- once(evaluar_combinacion_ejemplo(2,false,balance_carreras)).
test(rechazo_area) :- once(evaluar_combinacion_ejemplo(3,false,limite_area)).
test(rechazo_incompatibilidad) :- once(evaluar_combinacion_ejemplo(4,false,incompatibilidad)).
test(prioridad_balance) :- once(evaluar_combinacion_ejemplo(5,false,balance_carreras)).
test(prioridad_area) :- once(evaluar_combinacion_ejemplo(6,false,limite_area)).

test(tres_reglas_fallan) :-
    combinacion_ejemplo(5,C), politicas_ejemplo(P),
    \+ cumple_balance(C,P), \+ cumple_limite_area(C,P), \+ cumple_incompatibilidades(C,P).

test(resultado_unico, true(Resultados == [false-balance_carreras])) :-
    findall(V-R, evaluar_combinacion_ejemplo(5,V,R), Resultados).

test(no_permite_forzar_validez, [fail]) :- evaluar_combinacion_ejemplo(5,true,_).
test(no_permite_forzar_otra_razon, [fail]) :- evaluar_combinacion_ejemplo(5,false,limite_area).

test(cambio_politica_balance) :-
    combinacion_ejemplo(2,C),
    evaluar_combinacion(C,[max_porcentaje(computadores,90), max_porcentaje(electronica,80), max_cursos_area(2)],true,ninguna).

test(cambio_politica_area) :-
    combinacion_ejemplo(3,C),
    evaluar_combinacion(C,[max_porcentaje(computadores,80), max_porcentaje(electronica,80), max_cursos_area(3)],true,ninguna).

test(cambio_politica_incompatibilidad) :-
    combinacion_ejemplo(4,C),
    evaluar_combinacion(C,[max_porcentaje(computadores,80), max_porcentaje(electronica,80), max_cursos_area(2)],true,ninguna).

test(combinacion_vacia) :- evaluar_combinacion([],[max_cursos_area(2)],true,ninguna).

% Documenta el comportamiento actual: 0 <= 0 por multiplicacion cruzada.
% Si las combinaciones de cero creditos no son aceptables, Main debe validarlas.
test(total_cero_comportamiento_actual) :-
    evaluar_combinacion([curso(a,1,0,computadores,programacion)],
        [max_porcentaje(computadores,80),max_cursos_area(2)],true,ninguna).

:- end_tests(evaluador).

:- begin_tests(integracion).

test(backtracking_todas, true(Resultados == [1-true-ninguna,2-false-balance_carreras,3-false-limite_area,4-false-incompatibilidad,5-false-balance_carreras,6-false-limite_area])) :-
    findall(Id-V-R, evaluar_combinacion_ejemplo(Id,V,R), Resultados).

test(filtro_validas, true(Ids == [1])) :-
    findall(Id, evaluar_combinacion_ejemplo(Id,true,ninguna), Ids).

test(filtro_rechazadas, true(Ids == [2,3,4,5,6])) :-
    findall(Id, evaluar_combinacion_ejemplo(Id,false,_), Ids).

test(estructura_exportable) :-
    once(resultado_exportable_ejemplo(1,D)),
    get_dict(id,D,1), get_dict(cumple,D,true), get_dict(razon,D,ninguna),
    get_dict(cursos,D,Pares),
    Pares = [P1,P2,P3],
    get_dict(codigo,P1,c1), get_dict(grupo,P1,1),
    get_dict(codigo,P2,c2), get_dict(grupo,P2,2),
    get_dict(codigo,P3,e1), get_dict(grupo,P3,1).

test(exporta_validas_y_rechazadas, true(N == 6)) :-
    resultados_ejemplo(R), length(R,N).

test(serializacion_json_booleanos) :-
    with_output_to(atom(Json), mostrar_json_ejemplo),
    atom_json_dict(Json, Datos, []),
    Datos = [Primero, Segundo | _],
    get_dict(cumple,Primero,true), get_dict(cumple,Segundo,false).

:- end_tests(integracion).

% ============================================================
% 4. CONSULTAS MANUALES PARA SWI-PROLOG (sin el prefijo ?- al pegar).
% Cargar: consult('Motor_Logico/Pruebas.pl').
% run_tests.
% evaluar_combinacion_ejemplo(1, Cumple, Razon).
% evaluar_combinacion_ejemplo(Id, Cumple, Razon).
% evaluar_combinacion_ejemplo(Id, true, ninguna).
% resultado_exportable_ejemplo(1, Resultado).
% mostrar_json_ejemplo.
% En Main.pl, sustituir los hechos ficticios por los datos reales.
% No importar este archivo desde el Main de produccion.
% ============================================================
