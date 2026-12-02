using CS.Carga;
using CS.Modelo;

namespace CS;

public static class Program
{
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        if (args.Length < 3)
        {
            Console.Error.WriteLine("Uso:");
            Console.Error.WriteLine("  dotnet run -- <catalogo_C.json> <racket.json> <prolog.json>");
            Console.Error.WriteLine();
            Console.Error.WriteLine("Ejemplo:");
            Console.Error.WriteLine("  dotnet run -- ../outputs/catalogo_de_salida_C.json ");
            Console.Error.WriteLine("                ../outputs/catalogo_de_salida_racket.json ");
            Console.Error.WriteLine("                ../outputs/catalogo_de_salida_prolog.json");
            Environment.Exit(2);
        }

        var rutaC = args[0];
        var rutaRacket = args[1];
        var rutaProlog = args[2];

        Console.WriteLine($"C:       {Path.GetFullPath(rutaC)}");
        Console.WriteLine($"Racket:  {Path.GetFullPath(rutaRacket)}");
        Console.WriteLine($"Prolog:  {Path.GetFullPath(rutaProlog)}");
        Console.WriteLine(new string('=', 60));

        try
        {
            var catalogoC = new CatalogoAdapter(rutaC).Cargar();
            Console.WriteLine($"Catálogo C: {catalogoC.Count} cursos cargados");

            ICombinacionSource fuente = new RacketAdapter(rutaRacket, catalogoC);
            var combinaciones = fuente.ObtenerCombinaciones();

            combinaciones = new PrologAdapter(rutaProlog).Fusionar(combinaciones);

            var catalogo = new CatalogoCombinaciones();
            catalogo.SetCombinaciones(combinaciones);

            Console.WriteLine($"Total:       {catalogo.Total}");
            Console.WriteLine($"Válidas:     {catalogo.Validas.Count()}");
            Console.WriteLine($"Rechazadas:  {catalogo.Rechazadas.Count()}");
            Console.WriteLine($"Pendientes:  {catalogo.Pendientes.Count()}");
        }
        catch (FormatoInvalidoException ex)
        {
            Console.Error.WriteLine($"ERROR de formato: {ex.Message}");
            Environment.Exit(1);
        }
        catch (FileNotFoundException ex)
        {
            Console.Error.WriteLine($"ERROR: archivo no encontrado: {ex.FileName}");
            Environment.Exit(1);
        }
    }
}
