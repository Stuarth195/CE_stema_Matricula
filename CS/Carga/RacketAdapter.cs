using System.Text.Json;
using System.Text.Json.Serialization;
using CS.Dominio;

namespace CS.Carga;

public sealed class RacketAdapter : ICombinacionSource
{
    private readonly string _ruta;
    private readonly CatalogoCursos _catalogo;

    public RacketAdapter(string ruta, CatalogoCursos? catalogo = null)
    {
        _ruta = ruta;
        _catalogo = catalogo ?? CatalogoCursos.Vacio();
    }

    public IReadOnlyList<Combinacion> ObtenerCombinaciones()
    {
        if (!File.Exists(_ruta))
            throw new FormatoInvalidoException($"Archivo no encontrado: {_ruta}");

        RacketRoot? root;
        try
        {
            root = JsonSerializer.Deserialize<RacketRoot>(
                File.ReadAllText(_ruta),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException ex)
        {
            throw new FormatoInvalidoException($"JSON Racket inválido: {ex.Message}", ex);
        }

        if (root is null || root.Count == 0)
            throw new FormatoInvalidoException("El JSON de Racket está vacío.");

        var combinaciones = new List<Combinacion>(root.Count);
        var avisos = new List<string>();

        for (int i = 0; i < root.Count; i++)
        {
            var c = root[i];
            try
            {
                var grupos = c.Pares.Select(par => AdaptarPar(par, avisos)).ToList();
                combinaciones.Add(new Combinacion(
                    id: i + 1,
                    grupos: grupos,
                    resultado: new PendienteValidacion(),
                    carrerasOrigen: c.CarrerasOrigen));
            }
            catch (Exception ex) when (ex is not FormatoInvalidoException)
            {
                throw new FormatoInvalidoException(
                    $"Combinación índice {i} inválida: {ex.Message}", ex);
            }
        }

        foreach (var aviso in avisos.Distinct())
            Console.WriteLine($"AVISO: {aviso}");

        return combinaciones;
    }

    private Grupo AdaptarPar(ParDto par, List<string> avisos)
    {
        var cursoRacket = new Curso(
            par.Curso.Codigo,
            par.Curso.Nombre,
            par.Curso.Creditos,
            par.Curso.Area,
            par.Curso.Carrera,
            puedeMatricular: par.Curso.PuedeMatricular != 0,
            requisitos: par.Curso.Requisitos,
            correquisito: par.Curso.Correquisito);

        Curso curso = cursoRacket;
        if (_catalogo.Contiene(par.Curso.Codigo))
        {
            var delCatalogo = _catalogo.Buscar(par.Curso.Codigo)!;
            curso = cursoRacket.Enriquecer(delCatalogo);
            if (!delCatalogo.PuedeMatricular)
                avisos.Add($"{par.Curso.Codigo} no es matriculable según catálogo C");
        }
        else
        {
            avisos.Add($"{par.Curso.Codigo} no está en el catálogo C (sin metadatos)");
        }

        var bloques = par.Grupo.Bloques.Select(b =>
            new BloqueHorario(
                DiaSemanaExt.DesdeCodigo(b.Dia),
                ParsearHora(b.Inicio),
                ParsearHora(b.Fin))).ToList();

        return new Grupo(par.Grupo.Numero, curso, bloques);
    }

    private static TimeOnly ParsearHora(string hhmm)
    {
        if (!TimeOnly.TryParseExact(hhmm, "HH:mm", out var t))
            throw new FormatException($"Hora inválida: '{hhmm}'");
        return t;
    }

    private sealed class RacketRoot : List<CombinacionDto> { }

    private sealed class CombinacionDto
    {
        [JsonPropertyName("pares")] public List<ParDto> Pares { get; set; } = new();
        [JsonPropertyName("creditos_totales")] public int CreditosTotales { get; set; }
        [JsonPropertyName("carreras_origen")] public List<string> CarrerasOrigen { get; set; } = new();
    }

    private sealed class ParDto
    {
        [JsonPropertyName("grupo")] public GrupoDto Grupo { get; set; } = new();
        [JsonPropertyName("curso")] public CursoDto Curso { get; set; } = new();
    }

    private sealed class GrupoDto
    {
        [JsonPropertyName("numero")] public int Numero { get; set; }
        [JsonPropertyName("bloques")] public List<BloqueDto> Bloques { get; set; } = new();
    }

    private sealed class BloqueDto
    {
        [JsonPropertyName("dia")] public string Dia { get; set; } = "";
        [JsonPropertyName("inicio")] public string Inicio { get; set; } = "";
        [JsonPropertyName("fin")] public string Fin { get; set; } = "";
    }

    private sealed class CursoDto
    {
        [JsonPropertyName("codigo")] public string Codigo { get; set; } = "";
        [JsonPropertyName("nombre")] public string Nombre { get; set; } = "";
        [JsonPropertyName("creditos")] public int Creditos { get; set; }
        [JsonPropertyName("area")] public string Area { get; set; } = "";
        [JsonPropertyName("carrera")] public string Carrera { get; set; } = "";
        [JsonPropertyName("requisitos")] public List<string> Requisitos { get; set; } = new();
        [JsonPropertyName("correquisito")] public string? Correquisito { get; set; }
        [JsonPropertyName("puede_matricular")] public int PuedeMatricular { get; set; } = 1;
    }
}
