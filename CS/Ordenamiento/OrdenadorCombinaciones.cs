using CS.Dominio;

namespace CS.Ordenamiento;

public sealed class OrdenadorCombinaciones
{
    private ICriterioOrdenamiento _criterio;

    public OrdenadorCombinaciones(ICriterioOrdenamiento? criterioInicial = null)
    {
        _criterio = criterioInicial ?? new CriterioMenosDias();
    }

    public ICriterioOrdenamiento CriterioActual => _criterio;

    public void EstablecerCriterio(ICriterioOrdenamiento nuevoCriterio)
    {
        _criterio = nuevoCriterio ?? throw new ArgumentNullException(nameof(nuevoCriterio));
    }

    public IReadOnlyList<Combinacion> Ordenar(
        IEnumerable<Combinacion> combinaciones,
        bool validasPrimero = false)
    {
        ArgumentNullException.ThrowIfNull(combinaciones);

        if (!validasPrimero)
        {
            var lista = combinaciones.ToList();
            lista.Sort(_criterio);
            return lista;
        }

        return combinaciones
            .OrderByDescending(c => c.Resultado.EsValida)
            .ThenBy(c => c, _criterio)
            .ToList();
    }

    public string FormatearMetricaActual(Combinacion combinacion)
        => _criterio.FormatearMetrica(combinacion);

    public static IReadOnlyList<ICriterioOrdenamiento> ObtenerCriteriosDisponibles() =>
    [
        new CriterioMenosDias(),
        new CriterioMenosHuecos(),
        new CriterioHoraPromedioInicio(),
        new CriterioMayorCreditos(),
        new CriterioMenorDispersion()
    ];
}