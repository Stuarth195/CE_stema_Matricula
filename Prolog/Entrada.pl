:- module(entrada, [
    combinacion/2,
    obtener_politicas/1,
    cargar_combinaciones/1,
    cargar_politicas/1,
    cargar_datos/2
]).

:- use_module(library(http/json)).
:- use_module(library(apply), [maplist/3]).

% Unico predicado dinamico permitido: almacena las combinaciones cargadas del JSON.
% Contrato: combinacion(Id, [curso(Codigo, Grupo, Creditos, Carrera, Area, Bloque), ...]).
:- dynamic combinacion/2.

% ------------------------------------------------------------
% 1. CARGA INTEGRAL (COMBINACIONES JSON + POLITICA PROLOG)
% ------------------------------------------------------------

cargar_datos(RutaJSON, RutaPolitica) :-
    cargar_politicas(RutaPolitica),
    cargar_combinaciones(RutaJSON).

% ------------------------------------------------------------
% 2. CARGA DE COMBINACIONES DESDE JSON DE RACKET
% ------------------------------------------------------------

cargar_combinaciones(RutaJSON) :-
    retractall(combinacion(_, _)),
    setup_call_cleanup(
        open(RutaJSON, read, Stream, [encoding(utf8)]),
        json_read_dict(Stream, ListaCombinaciones, [value_string_as(atom)]),
        close(Stream)
    ),
    registrar_combinaciones(ListaCombinaciones, 1).

registrar_combinaciones([], _).
registrar_combinaciones([CombDict | Resto], Id) :-
    get_dict(pares, CombDict, ParesJSON),
    maplist(par_json_a_curso, ParesJSON, Cursos),
    assertz(combinacion(Id, Cursos)),
    SiguienteId is Id + 1,
    registrar_combinaciones(Resto, SiguienteId).

% Convierte cada objeto {curso: {...}, grupo: {...}} al termino compuesto:
% curso(Codigo, Grupo, Creditos, Carrera, Area, Bloque)
par_json_a_curso(ParDict, curso(Codigo, Grupo, Creditos, Carrera, Area, Bloque)) :-
    get_dict(curso, ParDict, CursoDict),
    get_dict(grupo, ParDict, GrupoDict),
    get_dict(codigo, CursoDict, Codigo),
    get_dict(numero, GrupoDict, Grupo),
    get_dict(creditos, CursoDict, Creditos),
    get_dict(carrera, CursoDict, Carrera),
    get_dict(area, CursoDict, Area),
    get_dict(bloque, CursoDict, Bloque).

% ------------------------------------------------------------
% 3. CARGA DE POLITICAS DESDE ARCHIVO EXTERNO (Politica.pl)
% ------------------------------------------------------------

cargar_politicas(RutaPolitica) :-
    limpiar_politicas_previas,
    politica_datos:consult(RutaPolitica).

limpiar_politicas_previas :-
    ( current_predicate(politica_datos:max_porcentaje/2)
      -> abolish(politica_datos:max_porcentaje/2) ; true ),
    ( current_predicate(politica_datos:max_cursos_area/1)
      -> abolish(politica_datos:max_cursos_area/1) ; true ),
    ( current_predicate(politica_datos:incompatibles/2)
      -> abolish(politica_datos:incompatibles/2) ; true ),
    ( current_predicate(politica_datos:max_dispersion_bloques/1)
      -> abolish(politica_datos:max_dispersion_bloques/1) ; true ).

% Convierte los hechos cargados en politica_datos a la lista que recibe Evaluador.pl.
politica(max_porcentaje(Carrera, Maximo)) :-
    current_predicate(politica_datos:max_porcentaje/2),
    politica_datos:max_porcentaje(Carrera, Maximo).

politica(max_cursos_area(Maximo)) :-
    current_predicate(politica_datos:max_cursos_area/1),
    politica_datos:max_cursos_area(Maximo).

politica(incompatibles(A, B)) :-
    current_predicate(politica_datos:incompatibles/2),
    politica_datos:incompatibles(A, B).

politica(max_dispersion_bloques(Maximo)) :-
    current_predicate(politica_datos:max_dispersion_bloques/1),
    politica_datos:max_dispersion_bloques(Maximo).

obtener_politicas(Politicas) :-
    findall(Politica, politica(Politica), Politicas).