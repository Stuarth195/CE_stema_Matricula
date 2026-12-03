using CS.Dominio;

namespace CS.Ordenamiento;

public interface ICriterioOrdenamiento : IComparer<Combinacion>
{
    string Nombre { get; }
    string Descripcion { get; }
    double CalcularMetrica(Combinacion combinacion);
    string FormatearMetrica(Combinacion combinacion);
}