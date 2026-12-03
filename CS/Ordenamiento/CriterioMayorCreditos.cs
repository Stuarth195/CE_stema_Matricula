using CS.Dominio;

namespace CS.Ordenamiento;

public sealed class CriterioMayorCreditos : CriterioOrdenamientoBase
{
    public override string Nombre => "Mayor carga académica (créditos)";

    public override string Descripcion =>
        "Prioriza combinaciones con mayor cantidad de créditos matriculados.";

    protected override bool MenorEsMejor => false;

    public override double CalcularMetrica(Combinacion combinacion)
        => combinacion.CreditosTotales;

    public override string FormatearMetrica(Combinacion combinacion)
        => $"{combinacion.CreditosTotales} créditos";

    protected override int Desempatar(Combinacion x, Combinacion y)
        => x.Huecos.CompareTo(y.Huecos);
}