namespace CS.Carga;

public sealed class FormatoInvalidoException : Exception
{
    public FormatoInvalidoException(string msg) : base(msg) { }
    public FormatoInvalidoException(string msg, Exception inner) : base(msg, inner) { }
}
