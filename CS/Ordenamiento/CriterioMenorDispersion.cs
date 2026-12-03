using CS.Dominio;

namespace CS.Ordenamiento;

public sealed class CriterioMenorDispersion : CriterioOrdenamientoBase
{
    public override string Nombre => "Menor dispersión de bloques";

    public override string Descripcion =>
        "Prioriza combinaciones cuyos cursos pertenezcan a bloques más cercanos entre sí.";

    public override double CalcularMetrica(Combinacion combinacion)
        => combinacion.DispersionBloques;

    public override string FormatearMetrica(Combinacion combinacion)
    {
        if (combinacion.BloqueMin > 0 && combinacion.BloqueMax > 0)
            return $"Disp. {combinacion.DispersionBloques} (B{combinacion.BloqueMin}-B{combinacion.BloqueMax})";

        return $"Disp. {combinacion.DispersionBloques}";
    }

    protected override int Desempatar(Combinacion x, Combinacion y)
        => y.CreditosTotales.CompareTo(x.CreditosTotales);
}