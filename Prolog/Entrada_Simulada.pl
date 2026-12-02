:- module(entrada_simulada, [combinacion/2, obtener_politicas/1]).

% SIMULACION TEMPORAL DE CLAUDIO.
% Codigos, creditos, areas y politicas ficticios; no son datos oficiales.
% Contrato: combinacion(Id, [curso(Codigo, Grupo, Creditos, Carrera, Area), ...]).

max_porcentaje(computadores, 80).
max_porcentaje(electronica, 80).
max_cursos_area(2).
incompatibles(ce_sim04, el_sim03).
incompatibles(ce_sim06, ce_sim07).

% Convierte los hechos de politica en la lista requerida por el motor.
politica(max_porcentaje(Carrera, Maximo)) :- max_porcentaje(Carrera, Maximo).
politica(max_cursos_area(Maximo)) :- max_cursos_area(Maximo).
politica(incompatibles(A, B)) :- incompatibles(A, B).

obtener_politicas(Politicas) :-
    findall(Politica, politica(Politica), Politicas).

% 1. Valida: 70% computadores, 30% electronica.
combinacion(1, [
    curso(ce_sim01, 1, 4, computadores, programacion),
    curso(ce_sim02, 2, 3, computadores, matematica),
    curso(el_sim01, 1, 3, electronica, circuitos)
]).

% 2. Solo balance: 100% computadores.
combinacion(2, [
    curso(ce_sim01, 2, 4, computadores, programacion),
    curso(ce_sim02, 1, 3, computadores, matematica)
]).

% 3. Solo area: tres cursos de programacion, balance 7/11 y 4/11.
combinacion(3, [
    curso(ce_sim01, 1, 4, computadores, programacion),
    curso(ce_sim03, 2, 3, computadores, programacion),
    curso(el_sim02, 1, 4, electronica, programacion)
]).

% 4. Solo incompatibilidad: el par se presenta en orden invertido.
combinacion(4, [
    curso(el_sim03, 2, 3, electronica, circuitos),
    curso(ce_sim04, 1, 3, computadores, programacion)
]).

% 5. Incumple las tres reglas: 15 de 18 creditos en computadores,
% tres cursos de programacion y el par ce_sim04/el_sim03.
combinacion(5, [
    curso(ce_sim04, 1, 3, computadores, programacion),
    curso(el_sim03, 2, 3, electronica, circuitos),
    curso(ce_sim03, 1, 3, computadores, programacion),
    curso(ce_sim06, 1, 3, computadores, programacion),
    curso(ce_sim08, 1, 3, computadores, matematica),
    curso(ce_sim09, 1, 3, computadores, matematica)
]).

% 6. Incumple area e incompatibilidad: balance 60/40.
combinacion(6, [
    curso(ce_sim06, 1, 3, computadores, programacion),
    curso(ce_sim07, 2, 3, computadores, programacion),
    curso(el_sim02, 1, 4, electronica, programacion)
]).
