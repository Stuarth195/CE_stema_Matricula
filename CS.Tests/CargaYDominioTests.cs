using CS.Carga;
using CS.Dominio;
using CS.Ordenamiento;
using Xunit;

namespace CS.Tests;

public sealed class CargaYDominioTests : IDisposable
{
    private readonly string _tempDir;

    public CargaYDominioTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"cemestre_tests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }

    private string EscribirArchivo(string nombre, string contenido)
    {
        var ruta = Path.Combine(_tempDir, nombre);
        File.WriteAllText(ruta, contenido);
        return ruta;
    }

    // -------------------------------------------------------------------------
    // 1. Invariantes y métricas de CS.Dominio
    // -------------------------------------------------------------------------

    [Fact]
    public void BloqueHorario_CalculaDuracionYRechazaRangoInvalido()
    {
        var valido = new BloqueHorario(DiaSemana.Lunes, new TimeOnly(7, 30), new TimeOnly(9, 20));
        Assert.Equal(110, valido.DuracionMinutos);

        Assert.Throws<ArgumentException>(() =>
            new BloqueHorario(DiaSemana.Lunes, new TimeOnly(9, 20), new TimeOnly(9, 20)));

        Assert.Throws<ArgumentException>(() =>
            new BloqueHorario(DiaSemana.Lunes, new TimeOnly(11, 0), new TimeOnly(9, 30)));
    }

    [Fact]
    public void DiaSemanaExt_DesdeCodigoNormalizaYRechazaDesconocido()
    {
        Assert.Equal(DiaSemana.Lunes, DiaSemanaExt.DesdeCodigo(" lun "));
        Assert.Equal(DiaSemana.Miercoles, DiaSemanaExt.DesdeCodigo("MiE"));
        Assert.Equal(DiaSemana.Sabado, DiaSemanaExt.DesdeCodigo("SAB"));

        Assert.Throws<ArgumentException>(() => DiaSemanaExt.DesdeCodigo("DOM"));
    }

    [Fact]
    public void Curso_ValidaInvariantesYEnriqueceMetadatos()
    {
        Assert.Throws<ArgumentException>(() => new Curso("   ", "Sin código", 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Curso("CE1101", "Inválido", -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Curso("CE1101", "Inválido", 3, bloque: -1));

        var baseRacket = new Curso("CE1108", "Base", 4, area: "", carrera: "", puedeMatricular: true, bloque: 0);
        var delCatalogo = new Curso(
            "CE1108",
            "Especificación y Diseño de Software",
            4,
            area: "computacion",
            carrera: "Ingeniería en Computadores",
            puedeMatricular: true,
            requisitos: ["CE1103", "CE1103"],
            correquisito: "CE1109",
            bloque: 6);

        var enriquecido = baseRacket.Enriquecer(delCatalogo);

        Assert.Equal("Especificación y Diseño de Software", enriquecido.Nombre);
        Assert.Equal("computacion", enriquecido.Area);
        Assert.Equal("Ingeniería en Computadores", enriquecido.Carrera);
        Assert.Equal(6, enriquecido.Bloque);
        Assert.Equal(["CE1103"], enriquecido.Requisitos.ToArray());
        Assert.Equal("CE1109", enriquecido.Correquisito);
    }

    [Fact]
    public void CatalogoCursos_BuscaSinDistinguirMayusculasYManejaAusentes()
    {
        var curso = new Curso("CE1108", "Diseño de Software", 4, bloque: 6);
        var catalogo = new CatalogoCursos([curso]);

        Assert.Equal(1, catalogo.Count);
        Assert.True(catalogo.Contiene("ce1108"));
        Assert.Equal("Diseño de Software", catalogo.Buscar("Ce1108")?.Nombre);
        Assert.Null(catalogo.Buscar("NO_EXISTE"));
        Assert.Equal(0, CatalogoCursos.Vacio().Count);
    }

    [Fact]
    public void Combinacion_CalculaMetricasEnCasosLimite()
    {
        var c1 = new Curso("CE1101", "Curso 1", 4, bloque: 5);
        var c2 = new Curso("CE1102", "Curso 2", 3, bloque: 7);

        // Bloques contiguos sin espera (07:30-09:20 y 09:20-11:10) -> 0 min de hueco
        var sinHuecos = new Combinacion(
            1,
            [
                new Grupo(1, c1, [new BloqueHorario(DiaSemana.Lunes, new TimeOnly(7, 30), new TimeOnly(9, 20))]),
                new Grupo(1, c2, [new BloqueHorario(DiaSemana.Lunes, new TimeOnly(9, 20), new TimeOnly(11, 10))])
            ],
            new Valida());

        Assert.Equal(7, sinHuecos.CreditosTotales);
        Assert.Equal(1, sinHuecos.DiasEnTec);
        Assert.Equal(0, sinHuecos.Huecos);
        Assert.Equal(505.0, sinHuecos.HoraPromedioInicioMinutos);
        Assert.Equal(5, sinHuecos.BloqueMin);
        Assert.Equal(7, sinHuecos.BloqueMax);
        Assert.Equal(2, sinHuecos.DispersionBloques);

        // Múltiples huecos en un mismo día: 40 min (09:20-10:00) + 70 min (11:50-13:00) = 110 min
        var conMultiplesHuecos = new Combinacion(
            2,
            [
                new Grupo(1, c1,
                [
                    new BloqueHorario(DiaSemana.Martes, new TimeOnly(13, 0), new TimeOnly(14, 50)),
                    new BloqueHorario(DiaSemana.Martes, new TimeOnly(7, 30), new TimeOnly(9, 20))
                ]),
                new Grupo(1, c2, [new BloqueHorario(DiaSemana.Martes, new TimeOnly(10, 0), new TimeOnly(11, 50))])
            ],
            new Valida());

        Assert.Equal(110, conMultiplesHuecos.Huecos);

        // Combinación sin bloques horarios
        var vacia = new Combinacion(3, [], new PendienteValidacion());
        Assert.Equal(0, vacia.DiasEnTec);
        Assert.Equal(0, vacia.Huecos);
        Assert.Equal(0, vacia.HoraPromedioInicioMinutos);
        Assert.Equal(0, vacia.DispersionBloques);
    }

    // -------------------------------------------------------------------------
    // 2. Adaptadores de CS.Carga (C, Racket y Prolog)
    // -------------------------------------------------------------------------

    [Fact]
    public void CatalogoAdapter_CargaCursosDesdeJson()
    {
        var ruta = EscribirArchivo("catalogo.json", """
        {
          "cursos": [
            {
              "codigo": "CE1108",
              "nombre": "Especificación y Diseño",
              "creditos": 4,
              "area": "computacion",
              "carrera": "Ingeniería en Computadores",
              "bloque": 6,
              "requisitos": ["CE1103"],
              "correquisito": null,
              "puede_matricular": true
            },
            {
              "codigo": "PI5516",
              "nombre": "Gestión de Proyectos",
              "creditos": 3,
              "area": "gestion",
              "carrera": "Ingeniería en Computadores",
              "bloque": 5,
              "requisitos": [],
              "correquisito": null,
              "puede_matricular": false
            }
          ]
        }
        """);

        var catalogo = new CatalogoAdapter(ruta).Cargar();

        Assert.Equal(2, catalogo.Count);
        var ce1108 = catalogo.Buscar("CE1108");
        var pi5516 = catalogo.Buscar("PI5516");

        Assert.NotNull(ce1108);
        Assert.True(ce1108!.PuedeMatricular);
        Assert.Equal(6, ce1108.Bloque);

        Assert.NotNull(pi5516);
        Assert.False(pi5516!.PuedeMatricular);
        Assert.Equal(5, pi5516.Bloque);
    }

    [Fact]
    public void CatalogoAdapter_LanzaFormatoInvalidoEnEntradasErroneas()
    {
        var inexistente = Path.Combine(_tempDir, "no_existe.json");
        Assert.Throws<FormatoInvalidoException>(() => new CatalogoAdapter(inexistente).Cargar());

        var jsonMalformado = EscribirArchivo("catalogo_roto.json", "{ invalido");
        Assert.Throws<FormatoInvalidoException>(() => new CatalogoAdapter(jsonMalformado).Cargar());

        var catalogoVacio = EscribirArchivo("catalogo_vacio.json", """{ "cursos": [] }""");
        Assert.Throws<FormatoInvalidoException>(() => new CatalogoAdapter(catalogoVacio).Cargar());

        var sinCodigo = EscribirArchivo("catalogo_sin_codigo.json", """
        { "cursos": [ { "codigo": "", "nombre": "Sin código", "creditos": 3 } ] }
        """);
        Assert.Throws<FormatoInvalidoException>(() => new CatalogoAdapter(sinCodigo).Cargar());
    }

    [Fact]
    public void RacketAdapter_CargaCombinacionesYEnriqueceDesdeCatalogo()
    {
        var catalogo = new CatalogoCursos([
            new Curso("CE1108", "Diseño de Software", 4, "computacion", "Ingeniería en Computadores", true, bloque: 6),
            new Curso("PI5516", "Gestión", 3, "gestion", "Ingeniería en Computadores", true, bloque: 5)
        ]);

        var rutaRacket = EscribirArchivo("racket.json", """
        [
          {
            "creditos_totales": 7,
            "carreras_origen": ["Ingeniería en Computadores"],
            "pares": [
              {
                "curso": { "codigo": "CE1108", "nombre": "CE1108", "creditos": 4, "area": "", "carrera": "", "puede_matricular": true },
                "grupo": { "numero": 1, "bloques": [ { "dia": "LUN", "inicio": "07:30", "fin": "09:20" } ] }
              },
              {
                "curso": { "codigo": "PI5516", "nombre": "PI5516", "creditos": 3, "area": "", "carrera": "", "puede_matricular": true },
                "grupo": { "numero": 2, "bloques": [ { "dia": "LUN", "inicio": "10:00", "fin": "11:50" } ] }
              }
            ]
          }
        ]
        """);

        var combinaciones = new RacketAdapter(rutaRacket, catalogo).ObtenerCombinaciones();

        Assert.Single(combinaciones);
        var comb = combinaciones[0];
        Assert.Equal(1, comb.Id);
        Assert.True(comb.Resultado.EstaPendiente);
        Assert.Equal(7, comb.CreditosTotales);
        Assert.Equal(1, comb.DiasEnTec);
        Assert.Equal(40, comb.Huecos);
        Assert.Equal(1, comb.DispersionBloques);
        Assert.Equal("Diseño de Software", comb.Grupos[0].Curso.Nombre);
        Assert.Equal(["Ingeniería en Computadores"], comb.CarrerasOrigen.ToArray());
    }

    [Fact]
    public void RacketAdapter_LanzaFormatoInvalidoEnJsonVacioOHoraInvalida()
    {
        var vacio = EscribirArchivo("racket_vacio.json", "[]");
        Assert.Throws<FormatoInvalidoException>(() => new RacketAdapter(vacio).ObtenerCombinaciones());

        var horaInvalida = EscribirArchivo("racket_hora_invalida.json", """
        [
          {
            "pares": [
              {
                "curso": { "codigo": "CE1108", "nombre": "Diseño", "creditos": 4 },
                "grupo": { "numero": 1, "bloques": [ { "dia": "LUN", "inicio": "25:99", "fin": "26:00" } ] }
              }
            ]
          }
        ]
        """);
        Assert.Throws<FormatoInvalidoException>(() => new RacketAdapter(horaInvalida).ObtenerCombinaciones());
    }

    [Fact]
    public void PrologAdapter_FusionaVeredictosYMantienePendientesNoListados()
    {
        var curso = new Curso("CE1108", "Diseño", 4, bloque: 6);
        var grupo = new Grupo(1, curso, [new BloqueHorario(DiaSemana.Lunes, new TimeOnly(7, 30), new TimeOnly(9, 20))]);

        IReadOnlyList<Combinacion> baseCombs =
        [
            new Combinacion(1, [grupo], new PendienteValidacion()),
            new Combinacion(2, [grupo], new PendienteValidacion()),
            new Combinacion(3, [grupo], new PendienteValidacion())
        ];

        var rutaProlog = EscribirArchivo("prolog.json", """
        {
          "combinaciones": [
            { "id": 1, "cumple": true, "razon": "ninguna", "dispersion_bloques": 0 },
            { "id": 2, "cumple": false, "razon": "incompatibilidad", "dispersion_bloques": 2 }
          ],
          "resumen": { "total_evaluadas": 2, "validas": 1, "rechazadas": 1 }
        }
        """);

        var fusionadas = new PrologAdapter(rutaProlog).Fusionar(baseCombs);

        Assert.Equal(3, fusionadas.Count);

        Assert.True(fusionadas[0].Resultado.EsValida);
        Assert.False(fusionadas[1].Resultado.EsValida);
        Assert.Equal("incompatibilidad", fusionadas[1].Resultado.Razon);
        Assert.True(fusionadas[2].Resultado.EstaPendiente);
    }

    [Fact]
    public void PrologAdapter_LanzaFormatoInvalidoEnEntradasErroneas()
    {
        var inexistente = Path.Combine(_tempDir, "prolog_no_existe.json");
        Assert.Throws<FormatoInvalidoException>(() => new PrologAdapter(inexistente).Fusionar([]));

        var sinCombinaciones = EscribirArchivo("prolog_nulo.json", """{ "combinaciones": null }""");
        Assert.Throws<FormatoInvalidoException>(() => new PrologAdapter(sinCombinaciones).Fusionar([]));

        var jsonMalformado = EscribirArchivo("prolog_roto.json", "{ malformado");
        Assert.Throws<FormatoInvalidoException>(() => new PrologAdapter(jsonMalformado).Fusionar([]));
    }

    // -------------------------------------------------------------------------
    // 3. Prueba de integración: Carga (Integrante 1) -> Ordenamiento (Integrante 2)
    // -------------------------------------------------------------------------

    [Fact]
    public void Integracion_AdaptadoresYOrdenadorFuncionanEnCadena()
    {
        var rutaCatalogo = EscribirArchivo("int_catalogo.json", """
        {
          "cursos": [
            { "codigo": "CE1108", "nombre": "Diseño", "creditos": 4, "area": "computacion", "carrera": "CE", "bloque": 6, "puede_matricular": true },
            { "codigo": "CE1109", "nombre": "Micros", "creditos": 4, "area": "electronica", "carrera": "CE", "bloque": 6, "puede_matricular": true },
            { "codigo": "CE1110", "nombre": "Señales", "creditos": 4, "area": "electronica", "carrera": "CE", "bloque": 6, "puede_matricular": true }
          ]
        }
        """);

        var rutaRacket = EscribirArchivo("int_racket.json", """
        [
          {
            "creditos_totales": 8,
            "carreras_origen": ["CE"],
            "pares": [
              {
                "curso": { "codigo": "CE1108", "nombre": "CE1108", "creditos": 4 },
                "grupo": { "numero": 1, "bloques": [ { "dia": "LUN", "inicio": "07:30", "fin": "09:20" } ] }
              },
              {
                "curso": { "codigo": "CE1109", "nombre": "CE1109", "creditos": 4 },
                "grupo": { "numero": 1, "bloques": [ { "dia": "MAR", "inicio": "07:30", "fin": "09:20" } ] }
              }
            ]
          },
          {
            "creditos_totales": 12,
            "carreras_origen": ["CE"],
            "pares": [
              {
                "curso": { "codigo": "CE1108", "nombre": "CE1108", "creditos": 4 },
                "grupo": { "numero": 1, "bloques": [ { "dia": "LUN", "inicio": "07:30", "fin": "09:20" } ] }
              },
              {
                "curso": { "codigo": "CE1109", "nombre": "CE1109", "creditos": 4 },
                "grupo": { "numero": 1, "bloques": [ { "dia": "LUN", "inicio": "09:30", "fin": "11:20" } ] }
              },
              {
                "curso": { "codigo": "CE1110", "nombre": "CE1110", "creditos": 4 },
                "grupo": { "numero": 1, "bloques": [ { "dia": "LUN", "inicio": "13:00", "fin": "14:50" } ] }
              }
            ]
          }
        ]
        """);

        var rutaProlog = EscribirArchivo("int_prolog.json", """
        {
          "combinaciones": [
            { "id": 1, "cumple": true, "razon": "ninguna", "dispersion_bloques": 0 },
            { "id": 2, "cumple": false, "razon": "incompatibilidad", "dispersion_bloques": 0 }
          ],
          "resumen": { "total_evaluadas": 2, "validas": 1, "rechazadas": 1 }
        }
        """);

        var catalogo = new CatalogoAdapter(rutaCatalogo).Cargar();
        var baseCombs = new RacketAdapter(rutaRacket, catalogo).ObtenerCombinaciones();
        var fusionadas = new PrologAdapter(rutaProlog).Fusionar(baseCombs);

        var ordenador = new OrdenadorCombinaciones(new CriterioMenosDias());

        // Sin separar válidas primero: Comb 2 (1 día) queda antes que Comb 1 (2 días)
        var porDias = ordenador.Ordenar(fusionadas, validasPrimero: false);
        Assert.Equal([2, 1], porDias.Select(c => c.Id).ToArray());

        // Separando válidas primero con MayorCreditos: Comb 1 (válida, 8 cr) queda antes que Comb 2 (rechazada, 12 cr)
        ordenador.EstablecerCriterio(new CriterioMayorCreditos());
        var validasPrimero = ordenador.Ordenar(fusionadas, validasPrimero: true);
        Assert.Equal([1, 2], validasPrimero.Select(c => c.Id).ToArray());
    }
}