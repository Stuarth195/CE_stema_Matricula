
:- module(incompatibilidades, [
    cumple_incompatibilidades/2,
    cursos_incompatibles/3
]).

:- use_module(library(lists)).


% Comprueba la incompatibilidad en ambos sentidos.
% Basta con declarar el par una sola vez en las politicas.

cursos_incompatibles(Codigo1, Codigo2, Politicas) :-
    member(incompatibles(Codigo1, Codigo2), Politicas).

cursos_incompatibles(Codigo1, Codigo2, Politicas) :-
    member(incompatibles(Codigo2, Codigo1), Politicas).


% Detecta un par incompatible dentro de la combinacion.
% Cada curso se compara solamente con los que le siguen.

existe_incompatibilidad([curso(Codigo1, _, _, _, _, _) | Resto], Politicas) :-
    member(curso(Codigo2, _, _, _, _, _), Resto),
    cursos_incompatibles(Codigo1, Codigo2, Politicas).

existe_incompatibilidad([_ | Resto], Politicas) :-
    existe_incompatibilidad(Resto, Politicas).


% La regla se cumple si no existe ningun par incompatible.

cumple_incompatibilidades(Cursos, Politicas) :-
    \+ existe_incompatibilidad(Cursos, Politicas).
