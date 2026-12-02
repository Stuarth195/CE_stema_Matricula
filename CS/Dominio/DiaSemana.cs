namespace CS.Dominio;

public enum DiaSemana
{
    Lunes, Martes, Miercoles, Jueves, Viernes, Sabado
}

public static class DiaSemanaExt
{
    public static DiaSemana DesdeCodigo(string codigo) => codigo.Trim().ToUpperInvariant() switch
    {
        "LUN" => DiaSemana.Lunes,
        "MAR" => DiaSemana.Martes,
        "MIE" => DiaSemana.Miercoles,
        "JUE" => DiaSemana.Jueves,
        "VIE" => DiaSemana.Viernes,
        "SAB" => DiaSemana.Sabado,
        _ => throw new ArgumentException($"Día desconocido: '{codigo}'")
    };
}
