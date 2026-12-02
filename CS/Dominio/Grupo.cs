namespace CS.Dominio;

public sealed class Grupo
{
    public int Numero { get; }
    public Curso Curso { get; }
    public IReadOnlyList<BloqueHorario> Bloques { get; }

    public Grupo(int numero, Curso curso, IEnumerable<BloqueHorario> bloques)
    {
        Numero = numero;
        Curso = curso ?? throw new ArgumentNullException(nameof(curso));
        Bloques = bloques.ToList().AsReadOnly();
    }
}
