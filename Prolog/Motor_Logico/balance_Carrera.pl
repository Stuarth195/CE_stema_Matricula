:- module(balance_carrera, [
    cumple_balance/2,
    creditos_carrera/3
]).

:- use_module(library(lists)).

% Calcula los creditos totales de una combinacion.
creditos_totales(Cursos, Total) :-
    findall(Creditos,
        member(curso(_, _, Creditos, _, _), Cursos),
        ListaCreditos),
    sum_list(ListaCreditos, Total).

% Obtiene las carreras presentes sin duplicados.
carreras_presentes(Cursos, Carreras) :-
    findall(Carrera,
        member(curso(_, _, _, Carrera, _), Cursos),
        CarrerasRepetidas),
    sort(CarrerasRepetidas, Carreras).

% Predicado multimodo:
% creditos_carrera(+Cursos, +Carrera, -Total).
% creditos_carrera(+Cursos, -Carrera, -Total).
creditos_carrera(Cursos, Carrera, Total) :-
    carreras_presentes(Cursos, Carreras),
    member(Carrera, Carreras),
    findall(Creditos,
        member(curso(_, _, Creditos, Carrera, _), Cursos),
        ListaCreditos),
    sum_list(ListaCreditos, Total).

% Verifica que ninguna carrera supere su porcentaje maximo.
% Politicas es una lista de terminos max_porcentaje(Carrera, Maximo).
% Se presupone una politica por carrera y creditos no negativos.
cumple_balance(Cursos, Politicas) :-
    creditos_totales(Cursos, Total),
    forall(
        creditos_carrera(Cursos, Carrera, Creditos),
        (
            memberchk(max_porcentaje(Carrera, Maximo), Politicas),
            Creditos * 100 =< Total * Maximo
        )
    ).
