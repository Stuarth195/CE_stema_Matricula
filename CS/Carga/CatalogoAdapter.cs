using System.Text.Json;
using System.Text.Json.Serialization;
using CS.Dominio;

namespace CS.Carga;

public sealed class CatalogoAdapter
{
    private readonly string _ruta;

    public CatalogoAdapter(string ruta) => _ruta = ruta;

    public CatalogoCursos Cargar()
    {
        if (!File.Exists(_ruta))
            throw new FormatoInvalidoException($"Archivo no encontrado: {_ruta}");

        CatalogoRoot? root;
        try
        {
            root = JsonSerializer.Deserialize<CatalogoRoot>(
                File.ReadAllText(_ruta),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException ex)
        {
            throw new FormatoInvalidoException($"JSON catálogo inválido: {ex.Message}", ex);
        }

        if (root?.Cursos is null || root.Cursos.Count == 0)
            throw new FormatoInvalidoException("El catálogo de C está vacío.");

        var cursos = new List<Curso>(root.Cursos.Count);
        foreach (var dto in root.Cursos)
        {
            if (string.IsNullOrWhiteSpace(dto.Codigo))
                throw new FormatoInvalidoException("Curso sin código en el catálogo.");

            cursos.Add(new Curso(
                dto.Codigo,
                dto.Nombre,
                dto.Creditos,
                dto.Area,
                dto.Carrera,
                dto.PuedeMatricular,
                dto.Requisitos,
                dto.Correquisito));
        }

        return new CatalogoCursos(cursos);
    }

    private sealed class CatalogoRoot
    {
        [JsonPropertyName("cursos")] public List<CursoDto> Cursos { get; set; } = new();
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
        [JsonPropertyName("puede_matricular")] public bool PuedeMatricular { get; set; }
    }
}
