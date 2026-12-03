namespace CS.Dominio;

public sealed class Curso
{
    public string Codigo { get; }
    public string Nombre { get; }
    public int Creditos { get; }
    public string Area { get; }
    public string Carrera { get; }
    public int Bloque { get; }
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
        string? correquisito = null,
        int bloque = 0)
    {
        if (string.IsNullOrWhiteSpace(codigo)) throw new ArgumentException("Código requerido.");
        if (creditos < 0) throw new ArgumentOutOfRangeException(nameof(creditos));
        if (bloque < 0) throw new ArgumentOutOfRangeException(nameof(bloque));

        Codigo = codigo;
        Nombre = nombre;
        Creditos = creditos;
        Area = area;
        Carrera = carrera;
        Bloque = bloque;
        PuedeMatricular = puedeMatricular;
        Requisitos = (requisitos ?? Enumerable.Empty<string>()).Distinct().ToList().AsReadOnly();
        Correquisito = correquisito;
    }

    public Curso Enriquecer(Curso fuente)
        => new(fuente.Codigo,
               string.IsNullOrWhiteSpace(fuente.Nombre) ? Nombre : fuente.Nombre,
               fuente.Creditos,
               string.IsNullOrWhiteSpace(fuente.Area) ? Area : fuente.Area,
               string.IsNullOrWhiteSpace(fuente.Carrera) ? Carrera : fuente.Carrera,
               fuente.PuedeMatricular,
               fuente.Requisitos,
               fuente.Correquisito,
               fuente.Bloque > 0 ? fuente.Bloque : Bloque);

    public override string ToString() => $"{Codigo} - {Nombre} ({Creditos} cr)";
}
