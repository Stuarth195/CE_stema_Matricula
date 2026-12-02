using CS.Dominio;

namespace CS.Modelo;

public sealed class CatalogoCombinaciones
{
    private List<Combinacion> _combinaciones = new();

    public IReadOnlyList<Combinacion> Combinaciones => _combinaciones;
    public Combinacion? Seleccionada { get; private set; }

    public void SetCombinaciones(IEnumerable<Combinacion> combinaciones)
        => _combinaciones = combinaciones.ToList();

    public void Seleccionar(Combinacion c) => Seleccionada = c;

    public IEnumerable<Combinacion> Validas =>
        _combinaciones.Where(c => c.Resultado.EsValida);

    public IEnumerable<Combinacion> Rechazadas =>
        _combinaciones.Where(c => c.Resultado is Rechazada);

    public IEnumerable<Combinacion> Pendientes =>
        _combinaciones.Where(c => c.Resultado.EstaPendiente);

    public int Total => _combinaciones.Count;
}
