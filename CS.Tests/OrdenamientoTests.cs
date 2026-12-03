using CS.Dominio;
using CS.Ordenamiento;
using Xunit;

namespace CS.Tests;

public sealed class OrdenamientoTests
{
    private static Grupo CrearGrupo(
        string codigo,
        int creditos,
        int bloque,
        params (DiaSemana Dia, int HoraIni, int MinIni, int HoraFin, int MinFin)[] horarios)
    {
        var curso = new Curso(
            codigo: codigo,
            nombre: $"Curso {codigo}",
            creditos: creditos,
            area: "computacion",
            carrera: "Ingeniería en Computadores",
            puedeMatricular: true,
            bloque: bloque);

        var bloques = horarios
            .Select(h => new BloqueHorario(
                h.Dia,
                new TimeOnly(h.HoraIni, h.MinIni),
                new TimeOnly(h.HoraFin, h.MinFin)))
            .ToList();

        return new Grupo(1, curso, bloques);
    }

    /// <summary>
    /// Comb 1 (Válida): 10 cr | 2 días (L, M) | 450 min huecos (7h 30m) | Prom. inicio 11:12 (672) | Disp. 0 (B6-B6)
    /// Comb 2 (Válida): 14 cr | 3 días (K, J, V) | 20 min huecos (0h 20m) | Prom. inicio 10:18 (618) | Disp. 2 (B5-B7)
    /// Comb 3 (Rechazada): 18 cr | 5 días (L-V) | 0 min huecos (0h 00m) | Prom. inicio 07:30 (450) | Disp. 6 (B2-B8)
    /// </summary>
    private static List<Combinacion> CrearEscenarioBase()
    {
        var comb1 = new Combinacion(
            id: 1,
            grupos:
            [
                CrearGrupo("CE1108", 4, 6, (DiaSemana.Lunes, 7, 30, 9, 20), (DiaSemana.Miercoles, 7, 30, 9, 20)),
                CrearGrupo("CE1109", 4, 6, (DiaSemana.Lunes, 13, 0, 14, 50), (DiaSemana.Miercoles, 13, 0, 14, 50)),
                CrearGrupo("CI3203", 2, 6, (DiaSemana.Lunes, 15, 0, 16, 50))
            ],
            resultado: new Valida());

        var comb2 = new Combinacion(
            id: 2,
            grupos:
            [
                CrearGrupo("CE4301", 4, 6, (DiaSemana.Martes, 9, 30, 11, 20), (DiaSemana.Jueves, 9, 30, 11, 20)),
                CrearGrupo("PI5516", 3, 5, (DiaSemana.Martes, 11, 30, 13, 20)),
                CrearGrupo("CE1111", 3, 7, (DiaSemana.Viernes, 9, 30, 11, 20)),
                CrearGrupo("CE4303", 4, 7, (DiaSemana.Jueves, 11, 30, 13, 20))
            ],
            resultado: new Valida());

        var comb3 = new Combinacion(
            id: 3,
            grupos:
            [
                CrearGrupo("CI1407", 2, 2, (DiaSemana.Lunes, 7, 30, 9, 20)),
                CrearGrupo("CE4303", 4, 7, (DiaSemana.Martes, 7, 30, 9, 20)),
                CrearGrupo("CE1116", 4, 7, (DiaSemana.Miercoles, 7, 30, 9, 20)),
                CrearGrupo("AE4208", 4, 8, (DiaSemana.Jueves, 7, 30, 9, 20)),
                CrearGrupo("CE4302", 4, 7, (DiaSemana.Viernes, 7, 30, 9, 20))
            ],
            resultado: new Rechazada("dispersion_bloques"));

        return [comb2, comb3, comb1];
    }

    [Fact]
    public void CriterioMenosDias_OrdenaAscendenteYFormatea()
    {
        var escenario = CrearEscenarioBase();
        var criterio = new CriterioMenosDias();
        var ordenador = new OrdenadorCombinaciones(criterio);

        var ordenadas = ordenador.Ordenar(escenario);

        Assert.Equal([1, 2, 3], ordenadas.Select(c => c.Id).ToArray());
        Assert.Equal("2 días", criterio.FormatearMetrica(ordenadas[0]));
        Assert.Equal("5 días", criterio.FormatearMetrica(ordenadas[2]));
    }

    [Fact]
    public void CriterioMenosDias_DesempataPorMenosHuecos()
    {
        var conMasHuecos = new Combinacion(
            10,
            [
                CrearGrupo("CE1101", 3, 1, (DiaSemana.Lunes, 7, 30, 9, 20)),
                CrearGrupo("CE1104", 3, 1, (DiaSemana.Lunes, 13, 0, 14, 50))
            ],
            new Valida());

        var conMenosHuecos = new Combinacion(
            20,
            [
                CrearGrupo("CE1101", 3, 1, (DiaSemana.Lunes, 7, 30, 9, 20)),
                CrearGrupo("CE1104", 3, 1, (DiaSemana.Lunes, 9, 30, 11, 20))
            ],
            new Valida());

        var ordenador = new OrdenadorCombinaciones(new CriterioMenosDias());
        var ordenadas = ordenador.Ordenar([conMasHuecos, conMenosHuecos]);

        Assert.Equal([20, 10], ordenadas.Select(c => c.Id).ToArray());
        Assert.Equal("1 día", ordenador.FormatearMetricaActual(ordenadas[0]));
    }

    [Fact]
    public void CriterioMenosHuecos_OrdenaAscendenteYFormateaHorasMinutos()
    {
        var escenario = CrearEscenarioBase();
        var criterio = new CriterioMenosHuecos();
        var ordenador = new OrdenadorCombinaciones(criterio);

        var ordenadas = ordenador.Ordenar(escenario);

        Assert.Equal([3, 2, 1], ordenadas.Select(c => c.Id).ToArray());
        Assert.Equal("0h 00m", criterio.FormatearMetrica(ordenadas[0]));
        Assert.Equal("0h 20m", criterio.FormatearMetrica(ordenadas[1]));
        Assert.Equal("7h 30m", criterio.FormatearMetrica(ordenadas[2]));
    }

    [Fact]
    public void CriterioHoraPromedioInicio_OrdenaDeMenorAMayorYFormateaHora()
    {
        var escenario = CrearEscenarioBase();
        var criterio = new CriterioHoraPromedioInicio();
        var ordenador = new OrdenadorCombinaciones(criterio);

        var ordenadas = ordenador.Ordenar(escenario);

        Assert.Equal([3, 2, 1], ordenadas.Select(c => c.Id).ToArray());
        Assert.Equal("07:30", criterio.FormatearMetrica(ordenadas[0]));
        Assert.Equal("10:18", criterio.FormatearMetrica(ordenadas[1]));
        Assert.Equal("11:12", criterio.FormatearMetrica(ordenadas[2]));
    }

    [Fact]
    public void CriterioMayorCreditos_OrdenaDescendenteYFormatea()
    {
        var escenario = CrearEscenarioBase();
        var criterio = new CriterioMayorCreditos();
        var ordenador = new OrdenadorCombinaciones(criterio);

        var ordenadas = ordenador.Ordenar(escenario);

        Assert.Equal([3, 2, 1], ordenadas.Select(c => c.Id).ToArray());
        Assert.Equal("18 créditos", criterio.FormatearMetrica(ordenadas[0]));
        Assert.Equal("10 créditos", criterio.FormatearMetrica(ordenadas[2]));
    }

    [Fact]
    public void CriterioMenorDispersion_OrdenaAscendenteYFormateaRangoDeBloques()
    {
        var escenario = CrearEscenarioBase();
        var criterio = new CriterioMenorDispersion();
        var ordenador = new OrdenadorCombinaciones(criterio);

        var ordenadas = ordenador.Ordenar(escenario);

        Assert.Equal([1, 2, 3], ordenadas.Select(c => c.Id).ToArray());
        Assert.Equal("Disp. 0 (B6-B6)", criterio.FormatearMetrica(ordenadas[0]));
        Assert.Equal("Disp. 2 (B5-B7)", criterio.FormatearMetrica(ordenadas[1]));
        Assert.Equal("Disp. 6 (B2-B8)", criterio.FormatearMetrica(ordenadas[2]));
    }

    [Fact]
    public void CriterioMenorDispersion_DesempataPorMayorCantidadDeCreditosYLuegoId()
    {
        var pocosCreditos = new Combinacion(
            1,
            [CrearGrupo("CE1108", 3, 6, (DiaSemana.Lunes, 7, 30, 9, 20))],
            new Valida());

        var masCreditosIdAlto = new Combinacion(
            5,
            [
                CrearGrupo("CE1108", 4, 6, (DiaSemana.Lunes, 7, 30, 9, 20)),
                CrearGrupo("CE1109", 4, 6, (DiaSemana.Martes, 7, 30, 9, 20))
            ],
            new Valida());

        var masCreditosIdBajo = new Combinacion(
            2,
            [
                CrearGrupo("CE1110", 4, 6, (DiaSemana.Miercoles, 7, 30, 9, 20)),
                CrearGrupo("CE4301", 4, 6, (DiaSemana.Jueves, 7, 30, 9, 20))
            ],
            new Valida());

        var ordenador = new OrdenadorCombinaciones(new CriterioMenorDispersion());
        var ordenadas = ordenador.Ordenar([pocosCreditos, masCreditosIdAlto, masCreditosIdBajo]);

        Assert.Equal([2, 5, 1], ordenadas.Select(c => c.Id).ToArray());
    }

    [Fact]
    public void CriterioMenorDispersion_RespetaDispersionExplicitaDePrologSinBloquesEnCursos()
    {
        var sinBloques = new Combinacion(
            99,
            [CrearGrupo("CE9999", 4, 0, (DiaSemana.Lunes, 7, 30, 9, 20))],
            new Valida(),
            dispersionBloques: 3);

        var criterio = new CriterioMenorDispersion();

        Assert.Equal(3, criterio.CalcularMetrica(sinBloques));
        Assert.Equal("Disp. 3", criterio.FormatearMetrica(sinBloques));
    }

    [Fact]
    public void OrdenadorCombinaciones_IntercambiaEstrategiaEnEjecucionSinMutarEntrada()
    {
        var escenario = CrearEscenarioBase();
        var idsOriginales = escenario.Select(c => c.Id).ToArray();
        var ordenador = new OrdenadorCombinaciones(new CriterioMenosDias());

        var porDias = ordenador.Ordenar(escenario);
        Assert.Equal([1, 2, 3], porDias.Select(c => c.Id).ToArray());

        ordenador.EstablecerCriterio(new CriterioMayorCreditos());
        var porCreditos = ordenador.Ordenar(escenario);
        Assert.Equal([3, 2, 1], porCreditos.Select(c => c.Id).ToArray());

        // La lista original no debe modificarse
        Assert.Equal(idsOriginales, escenario.Select(c => c.Id).ToArray());
    }

    [Fact]
    public void OrdenadorCombinaciones_ValidasPrimeroSeparaValidasDeRechazadasManteniendoCriterio()
    {
        var escenario = CrearEscenarioBase();
        var ordenador = new OrdenadorCombinaciones(new CriterioMayorCreditos());

        var ordenadas = ordenador.Ordenar(escenario, validasPrimero: true);

        // Comb 2 (14 cr, Válida) -> Comb 1 (10 cr, Válida) -> Comb 3 (18 cr, Rechazada)
        Assert.Equal([2, 1, 3], ordenadas.Select(c => c.Id).ToArray());
        Assert.True(ordenadas[0].Resultado.EsValida);
        Assert.True(ordenadas[1].Resultado.EsValida);
        Assert.False(ordenadas[2].Resultado.EsValida);
    }

    [Fact]
    public void ObtenerCriteriosDisponibles_ExponeLasCincoEstrategiasPolimorficas()
    {
        var escenario = CrearEscenarioBase();
        var criterios = OrdenadorCombinaciones.ObtenerCriteriosDisponibles();

        Assert.Equal(5, criterios.Count);
        Assert.All(criterios, c =>
        {
            Assert.False(string.IsNullOrWhiteSpace(c.Nombre));
            Assert.False(string.IsNullOrWhiteSpace(c.Descripcion));
            Assert.Equal(c.Nombre, c.ToString());
            Assert.False(string.IsNullOrWhiteSpace(c.FormatearMetrica(escenario[0])));
        });
    }

    [Fact]
    public void OrdenadorCombinaciones_ValidaArgumentosNulos()
    {
        var ordenador = new OrdenadorCombinaciones();

        Assert.Throws<ArgumentNullException>(() => ordenador.EstablecerCriterio(null!));
        Assert.Throws<ArgumentNullException>(() => ordenador.Ordenar(null!));
    }
}