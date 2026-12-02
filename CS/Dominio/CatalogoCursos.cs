namespace CS.Dominio;

public sealed class CatalogoCursos
{
    private readonly Dictionary<string, Curso> _porCodigo;

    public CatalogoCursos(IEnumerable<Curso> cursos)
        => _porCodigo = cursos.ToDictionary(c => c.Codigo, StringComparer.OrdinalIgnoreCase);

    public int Count => _porCodigo.Count;

    public Curso? Buscar(string codigo)
        => _porCodigo.TryGetValue(codigo, out var c) ? c : null;

    public bool Contiene(string codigo) => _porCodigo.ContainsKey(codigo);

    public IReadOnlyCollection<Curso> Todos => _porCodigo.Values;

    public static CatalogoCursos Vacio() => new(Enumerable.Empty<Curso>());
}
