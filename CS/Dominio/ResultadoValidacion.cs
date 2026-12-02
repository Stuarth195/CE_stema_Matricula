namespace CS.Dominio;

public abstract class ResultadoValidacion
{
    public abstract bool EsValida { get; }
    public abstract bool EstaPendiente { get; }
    public abstract string Razon { get; }
}

public sealed class Valida : ResultadoValidacion
{
    public override bool EsValida => true;
    public override bool EstaPendiente => false;
    public override string Razon => string.Empty;
}

public sealed class Rechazada : ResultadoValidacion
{
    private readonly string _razon;
    public Rechazada(string razon) => _razon = razon;
    public override bool EsValida => false;
    public override bool EstaPendiente => false;
    public override string Razon => _razon;
}

public sealed class PendienteValidacion : ResultadoValidacion
{
    public override bool EsValida => false;
    public override bool EstaPendiente => true;
    public override string Razon => "pendiente de validación (Prolog)";
}
