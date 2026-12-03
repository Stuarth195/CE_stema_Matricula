using CS.Dominio;

namespace CS.Ordenamiento;

public sealed class CriterioMenosHuecos : CriterioOrdenamientoBase
{
    public override string Nombre => "Menos huecos";

    public override string Descripcion =>
        "Minimiza el tiempo libre total entre clases dentro de un mismo día.";

    public override double CalcularMetrica(Combinacion combinacion)
        => combinacion.Huecos;

    public override string FormatearMetrica(Combinacion combinacion)
    {
        int totalMin = combinacion.Huecos;
        int horas = totalMin / 60;
        int minutos = totalMin % 60;
        return $"{horas}h {minutos:00}m";
    }

    protected override int Desempatar(Combinacion x, Combinacion y)
        => x.DiasEnTec.CompareTo(y.DiasEnTec);
}