namespace CS.Dominio;

public sealed class Combinacion
{
    private readonly int? _dispersionBloquesProlog;

    public int Id { get; }
    public IReadOnlyList<Grupo> Grupos { get; }
    public ResultadoValidacion Resultado { get; }
    public IReadOnlyList<string> CarrerasOrigen { get; }

    public Combinacion(
        int id,
        IEnumerable<Grupo> grupos,
        ResultadoValidacion resultado,
        IEnumerable<string>? carrerasOrigen = null,
        int? dispersionBloques = null)
    {
        Id = id;
        Grupos = grupos.ToList().AsReadOnly();
        Resultado = resultado ?? throw new ArgumentNullException(nameof(resultado));
        CarrerasOrigen = (carrerasOrigen ?? Enumerable.Empty<string>()).ToList().AsReadOnly();
        _dispersionBloquesProlog = dispersionBloques;
    }

    public int CreditosTotales => Grupos.Sum(g => g.Curso.Creditos);

    public int DiasEnTec =>
        Grupos.SelectMany(g => g.Bloques).Select(b => b.Dia).Distinct().Count();

    public int Huecos
    {
        get
        {
            int total = 0;
            foreach (var dia in Grupos.SelectMany(g => g.Bloques).Select(b => b.Dia).Distinct())
            {
                var bloques = Grupos.SelectMany(g => g.Bloques)
                                    .Where(b => b.Dia == dia)
                                    .OrderBy(b => b.HoraInicio).ToList();
                for (int i = 1; i < bloques.Count; i++)
                {
                    var gap = (int)(bloques[i].HoraInicio - bloques[i - 1].HoraFin).TotalMinutes;
                    if (gap > 0) total += gap;
                }
            }
            return total;
        }
    }

    public double HoraPromedioInicioMinutos =>
        Grupos.SelectMany(g => g.Bloques)
              .Select(b => b.HoraInicio.Hour * 60 + b.HoraInicio.Minute)
              .DefaultIfEmpty(0)
              .Average();

    public int BloqueMin =>
        Grupos.Select(g => g.Curso.Bloque)
              .Where(b => b > 0)
              .DefaultIfEmpty(0)
              .Min();

    public int BloqueMax =>
        Grupos.Select(g => g.Curso.Bloque)
              .Where(b => b > 0)
              .DefaultIfEmpty(0)
              .Max();

    public int DispersionBloques =>
        _dispersionBloquesProlog ?? (BloqueMax > 0 && BloqueMin > 0 ? BloqueMax - BloqueMin : 0);

    public override string ToString() =>
        $"#{Id} — {(Resultado.EsValida ? "VÁLIDA" : Resultado.EstaPendiente ? "PENDIENTE" : "RECHAZADA: " + Resultado.Razon)} " +
        $"({Grupos.Count} cursos, {CreditosTotales} cr, {DiasEnTec} días)";
}