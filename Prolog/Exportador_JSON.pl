:- module(exportador_json, [
    exportar_resultados/1,
    exportar_archivo/1,
    exportar_archivo/2
]).

:- use_module(library(http/json)).

% Serializa los resultados ya evaluados por Main.pl.
exportar_resultados(Stream) :-
    main_prolog:resultados(Resultados),
    json_write_dict(Stream, Resultados, [width(0)]),
    nl(Stream).

% Abre el archivo con UTF-8 y garantiza que el stream se cierre.
exportar_archivo(Path) :-
    setup_call_cleanup(
        open(Path, write, Stream, [encoding(utf8)]),
        exportar_resultados(Stream),
        close(Stream)
    ).

% Variante con una ruta alternativa usando una lista de resultados ya procesada.
exportar_archivo(Resultados, Path) :-
    setup_call_cleanup(
        open(Path, write, Stream, [encoding(utf8)]),
        (json_write_dict(Stream, Resultados, [width(0)]), nl(Stream)),
        close(Stream)
    ).
