namespace CS.Dominio;

public sealed class Curso
{
    public string Codigo { get; }
    public string Nombre { get; }
    public int Creditos { get; }
    public string Area { get; }
    public string Carrera { get; }
    public bool PuedeMatricular { get; }
    public IReadOnlyList<string> Requisitos { get; }
    public string? Correquisito { get; }

    public Curso(
        string codigo,
        string nombre,
        int creditos,
        string area = "",
        string carrera = "",
        bool puedeMatricular = true,
        IEnumerable<string>? requisitos = null,
        string? correquisito = null)
    {
        if (string.IsNullOrWhiteSpace(codigo)) throw new ArgumentException("Código requerido.");
        if (creditos < 0) throw new ArgumentOutOfRangeException(nameof(creditos));
        Codigo = codigo;
        Nombre = nombre;
        Creditos = creditos;
        Area = area;
        Carrera = carrera;
        PuedeMatricular = puedeMatricular;
        Requisitos = (requisitos ?? Enumerable.Empty<string>()).Distinct().ToList().AsReadOnly();
        Correquisito = correquisito;
    }

    public Curso Enriquecer(Curso fuente)
        => new(fuente.Codigo, fuente.Nombre, fuente.Creditos,
               fuente.Area, fuente.Carrera,
               fuente.PuedeMatricular, fuente.Requisitos, fuente.Correquisito);

    public override string ToString() => $"{Codigo} - {Nombre} ({Creditos} cr)";
}
