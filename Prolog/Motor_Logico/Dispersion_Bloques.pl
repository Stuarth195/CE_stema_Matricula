:- module(dispersion_bloques, [
    cumple_dispersion_bloques/2
]).

:- use_module(library(lists), [member/2, memberchk/2, min_list/2, max_list/2]).

% Extrae la lista de bloques de los cursos de la combinacion.
% Contrato: curso(Codigo, Grupo, Creditos, Carrera, Area, Bloque).
bloques_presentes(Cursos, Bloques) :-
    findall(Bloque,
        member(curso(_, _, _, _, _, Bloque), Cursos),
        Bloques).

% Una combinacion vacia cumple por vacuidad si la politica esta definida.
cumple_dispersion_bloques([], Politicas) :-
    memberchk(max_dispersion_bloques(_), Politicas),
    !.

% Verifica que (MaxBloque - MinBloque) =< MaxDispersion.
cumple_dispersion_bloques(Cursos, Politicas) :-
    memberchk(max_dispersion_bloques(MaxDispersion), Politicas),
    bloques_presentes(Cursos, Bloques),
    min_list(Bloques, MinBloque),
    max_list(Bloques, MaxBloque),
    MaxBloque - MinBloque =< MaxDispersion.