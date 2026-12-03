using CS.Dominio;

namespace CS.Ordenamiento;

public sealed class CriterioHoraPromedioInicio : CriterioOrdenamientoBase
{
    public override string Nombre => "Hora promedio de inicio";

    public override string Descripcion =>
        "Ordena de menor a mayor según la hora promedio de entrada a clases.";

    public override double CalcularMetrica(Combinacion combinacion)
        => combinacion.HoraPromedioInicioMinutos;

    public override string FormatearMetrica(Combinacion combinacion)
    {
        int totalMin = (int)Math.Round(combinacion.HoraPromedioInicioMinutos);
        int horas = totalMin / 60;
        int minutos = totalMin % 60;
        return $"{horas:00}:{minutos:00}";
    }

    protected override int Desempatar(Combinacion x, Combinacion y)
        => x.Huecos.CompareTo(y.Huecos);
}