using CS.Dominio;

namespace CS.Ordenamiento;

public abstract class CriterioOrdenamientoBase : ICriterioOrdenamiento
{
    public abstract string Nombre { get; }
    public abstract string Descripcion { get; }

    /// <summary>
    /// Valor numérico real de la métrica (para mostrar o comparar).
    /// </summary>
    public abstract double CalcularMetrica(Combinacion combinacion);

    /// <summary>
    /// True si un menor valor de métrica es mejor; false si un mayor valor es mejor.
    /// </summary>
    protected virtual bool MenorEsMejor => true;

    public virtual string FormatearMetrica(Combinacion combinacion)
        => $"{CalcularMetrica(combinacion):0.##}";

    public int Compare(Combinacion? x, Combinacion? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return 1;
        if (y is null) return -1;

        double valorX = CalcularMetrica(x);
        double valorY = CalcularMetrica(y);

        int resultado = MenorEsMejor
            ? valorX.CompareTo(valorY)
            : valorY.CompareTo(valorX);

        if (resultado != 0)
            return resultado;

        int desempate = Desempatar(x, y);
        return desempate != 0 ? desempate : x.Id.CompareTo(y.Id);
    }

    /// <summary>
    /// Desempate opcional específico de cada estrategia antes de recurrir al Id.
    /// </summary>
    protected virtual int Desempatar(Combinacion x, Combinacion y) => 0;

    public override string ToString() => Nombre;
}