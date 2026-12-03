using System.Text.Json;
using System.Text.Json.Serialization;
using CS.Dominio;

namespace CS.Carga;

public sealed class PrologAdapter
{
    private readonly string _ruta;

    public PrologAdapter(string ruta) => _ruta = ruta;

    public IReadOnlyList<Combinacion> Fusionar(IReadOnlyList<Combinacion> combinaciones)
    {
        if (!File.Exists(_ruta))
            throw new FormatoInvalidoException($"Archivo no encontrado: {_ruta}");

        PrologRoot? root;
        try
        {
            root = JsonSerializer.Deserialize<PrologRoot>(
                File.ReadAllText(_ruta),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException ex)
        {
            throw new FormatoInvalidoException($"JSON Prolog inválido: {ex.Message}", ex);
        }

        if (root?.Combinaciones is null)
            throw new FormatoInvalidoException("JSON Prolog sin 'combinaciones'.");

        var porId = root.Combinaciones.ToDictionary(c => c.Id);

        var resultado = new List<Combinacion>(combinaciones.Count);
        foreach (var c in combinaciones)
        {
            if (!porId.TryGetValue(c.Id, out var v))
            {
                resultado.Add(c);
                continue;
            }

            ResultadoValidacion res = v.Cumple
                ? new Valida()
                : new Rechazada(string.IsNullOrWhiteSpace(v.Razon) ? "rechazada" : v.Razon);

            resultado.Add(new Combinacion(c.Id, c.Grupos, res, c.CarrerasOrigen, v.DispersionBloques));
        }

        if (root.Resumen is not null)
        {
            var validas = resultado.Count(x => x.Resultado.EsValida);
            var rechazadas = resultado.Count(x => x.Resultado is Rechazada);
            if (validas != root.Resumen.Validas || rechazadas != root.Resumen.Rechazadas)
                Console.WriteLine(
                    $"ADVERTENCIA: resumen Prolog dice válidas={root.Resumen.Validas}, " +
                    $"rechazadas={root.Resumen.Rechazadas}; calculado={validas}/{rechazadas}");
        }

        return resultado;
    }

    private sealed class PrologRoot
    {
        [JsonPropertyName("combinaciones")] public List<PrologCombinacionDto> Combinaciones { get; set; } = new();
        [JsonPropertyName("resumen")] public ResumenDto? Resumen { get; set; }
    }

    private sealed class PrologCombinacionDto
    {
        [JsonPropertyName("id")] public int Id { get; set; }
        [JsonPropertyName("cumple")] public bool Cumple { get; set; }
        [JsonPropertyName("razon")] public string Razon { get; set; } = "";
        [JsonPropertyName("dispersion_bloques")] public int? DispersionBloques { get; set; }
    }

    private sealed class ResumenDto
    {
        [JsonPropertyName("validas")] public int Validas { get; set; }
        [JsonPropertyName("rechazadas")] public int Rechazadas { get; set; }
        [JsonPropertyName("total_evaluadas")] public int TotalEvaluadas { get; set; }
    }
}