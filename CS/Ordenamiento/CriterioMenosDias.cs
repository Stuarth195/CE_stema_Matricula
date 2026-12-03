using CS.Dominio;

namespace CS.Ordenamiento;

public sealed class CriterioMenosDias : CriterioOrdenamientoBase
{
    public override string Nombre => "Menos días en el TEC";

    public override string Descripcion =>
        "Prioriza combinaciones concentradas en menos días de la semana.";

    public override double CalcularMetrica(Combinacion combinacion)
        => combinacion.DiasEnTec;

    public override string FormatearMetrica(Combinacion combinacion)
        => $"{combinacion.DiasEnTec} {(combinacion.DiasEnTec == 1 ? "día" : "días")}";

    protected override int Desempatar(Combinacion x, Combinacion y)
        => x.Huecos.CompareTo(y.Huecos);
}