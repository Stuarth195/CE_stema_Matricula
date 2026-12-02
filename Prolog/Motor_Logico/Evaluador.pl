
:- module(evaluador, [
    evaluar_combinacion/4
]).

:- use_module('balance_Carrera.pl').
:- use_module('Limite_Area.pl').
:- use_module('Incompatibilidades.pl').
:- use_module('Dispersion_Bloques.pl').


% Predicado principal del motor logico.
% evaluar_combinacion(+Cursos, +Politicas, -Cumple, -Razon).

evaluar_combinacion(Cursos, Politicas, Cumple, Razon) :-
    resultado(Cursos, Politicas, CumpleReal, RazonReal),
    Cumple = CumpleReal,
    Razon = RazonReal.


% Regla 1: Balance de creditos entre carreras.

resultado(Cursos, Politicas, false, balance_carreras) :-
    \+ cumple_balance(Cursos, Politicas),
    !.


% Regla 2: Limite de cursos por area.

resultado(Cursos, Politicas, false, limite_area) :-
    \+ cumple_limite_area(Cursos, Politicas),
    !.


% Regla 3: Incompatibilidades entre cursos.

resultado(Cursos, Politicas, false, incompatibilidad) :-
    \+ cumple_incompatibilidades(Cursos, Politicas),
    !.


% Regla 4: Dispersion maxima entre bloques (semestres).
resultado(Cursos, Politicas, false, dispersion_bloques) :-
    \+ cumple_dispersion_bloques(Cursos, Politicas),
    !.


% Si ninguna regla falla, la combinacion es valida.

resultado(_, _, true, ninguna).
