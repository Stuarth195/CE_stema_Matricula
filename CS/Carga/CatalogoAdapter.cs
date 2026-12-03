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
                ParsearBoolFlexible(dto.PuedeMatricular, porDefecto: false),
                dto.Requisitos,
                dto.Correquisito,
                dto.Bloque));
        }

        return new CatalogoCursos(cursos);
    }

    private static bool ParsearBoolFlexible(JsonElement? elemento, bool porDefecto)
    {
        if (elemento is not { } el) return porDefecto;

        return el.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Number => el.TryGetInt32(out int n) ? n != 0 : porDefecto,
            JsonValueKind.String => el.GetString()?.Trim().ToLowerInvariant() switch
            {
                "true" or "1" or "si" or "sí" => true,
                "false" or "0" or "no" => false,
                _ => porDefecto
            },
            _ => porDefecto
        };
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
        [JsonPropertyName("bloque")] public int Bloque { get; set; }
        [JsonPropertyName("requisitos")] public List<string> Requisitos { get; set; } = new();
        [JsonPropertyName("correquisito")] public string? Correquisito { get; set; }
        [JsonPropertyName("puede_matricular")] public JsonElement? PuedeMatricular { get; set; }
    }
}