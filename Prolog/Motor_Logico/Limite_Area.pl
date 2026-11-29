:- module(limite_area, [
    cumple_limite_area/2
]).

:- use_module(library(lists)).

% Obtiene las areas presentes sin duplicados.
areas_presentes(Cursos, Areas) :-
    findall(Area,
        member(curso(_, _, _, _, Area), Cursos),
        AreasRepetidas),
    sort(AreasRepetidas, Areas).

% Cuenta los cursos pertenecientes a un area determinada.
cursos_por_area(Cursos, Area, Cantidad) :-
    findall(Codigo,
        member(curso(Codigo, _, _, _, Area), Cursos),
        Codigos),
    length(Codigos, Cantidad).

% Verifica que ninguna area supere el maximo de cursos permitido.
cumple_limite_area(Cursos, Politicas) :-
    memberchk(max_cursos_area(Maximo), Politicas),
    areas_presentes(Cursos, Areas),
    forall(
        member(Area, Areas),
        (
            cursos_por_area(Cursos, Area, Cantidad),
            Cantidad =< Maximo
        )
    ).
