namespace CS.Dominio;

public sealed class Combinacion
{
    public int Id { get; }
    public IReadOnlyList<Grupo> Grupos { get; }
    public ResultadoValidacion Resultado { get; }
    public IReadOnlyList<string> CarrerasOrigen { get; }

    public Combinacion(
        int id,
        IEnumerable<Grupo> grupos,
        ResultadoValidacion resultado,
        IEnumerable<string>? carrerasOrigen = null)
    {
        Id = id;
        Grupos = grupos.ToList().AsReadOnly();
        Resultado = resultado ?? throw new ArgumentNullException(nameof(resultado));
        CarrerasOrigen = (carrerasOrigen ?? Enumerable.Empty<string>()).ToList().AsReadOnly();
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

    public override string ToString() =>
        $"#{Id} — {(Resultado.EsValida ? "VÁLIDA" : Resultado.EstaPendiente ? "PENDIENTE" : "RECHAZADA: " + Resultado.Razon)} " +
        $"({Grupos.Count} cursos, {CreditosTotales} cr, {DiasEnTec} días)";
}
