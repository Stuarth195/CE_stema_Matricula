:- module(exportador_json, [
    exportar_resultados/1,
    exportar_archivo/1,
    exportar_archivo/2
]).

:- use_module(library(http/json)).

exportar_resultados(Stream) :-
    main_prolog:resultados(Resultados),
    json_write_dict(Stream, Resultados),
    nl(Stream).

exportar_archivo(Path) :-
    setup_call_cleanup(
        open(Path, write, Stream, [encoding(utf8)]),
        exportar_resultados(Stream),
        close(Stream)
    ).

exportar_archivo(Datos, Path) :-
    setup_call_cleanup(
        open(Path, write, Stream, [encoding(utf8)]),
        (json_write_dict(Stream, Datos), nl(Stream)),
        close(Stream)
    ).
