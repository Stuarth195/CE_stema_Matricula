using CS.Dominio;

namespace CS.Carga;

public interface ICombinacionSource
{
    IReadOnlyList<Combinacion> ObtenerCombinaciones();
}
