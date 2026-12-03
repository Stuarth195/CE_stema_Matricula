using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using CS.Carga;
using CS.Dominio;

namespace CEstema_Matricula_GUI
{
    // Localiza los archivos de entrada y devuelve las combinaciones unificadas.
    public static class ServicioCarga
    {
        private const string NombreRacket = "catalogo_de_salida_racket.json";
        private const string NombreCatalogo = "catalogo_de_salida_C.json";

        // Recibe la ruta del JSON de validaciones y carga sus archivos asociados.
        public static IReadOnlyList<Combinacion> Cargar(string rutaProlog)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(rutaProlog))
                    throw new ArgumentException("La ruta de validaciones está vacía.", nameof(rutaProlog));

                rutaProlog = Path.GetFullPath(rutaProlog);
                string carpeta = Path.GetDirectoryName(rutaProlog)
                    ?? throw new InvalidOperationException("No se pudo determinar la carpeta de entrada.");

                string rutaRacket = Path.Combine(carpeta, NombreRacket);
                string rutaCatalogo = Path.Combine(carpeta, NombreCatalogo);

                // Comprobar que la selección corresponde al archivo de validaciones.
                string nombreSeleccionado = Path.GetFileName(rutaProlog);
                if (string.Equals(nombreSeleccionado, NombreRacket, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(nombreSeleccionado, NombreCatalogo, StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Seleccioná el JSON de Prolog, no el de C ni el de Racket.");

                // Comprobar los archivos obligatorios antes de cargar.
                if (!File.Exists(rutaProlog))
                    throw new FileNotFoundException("No se encontró el JSON de Prolog.", rutaProlog);
                if (!File.Exists(rutaRacket))
                    throw new FileNotFoundException("No se encontró el JSON de Racket en la misma carpeta.", rutaRacket);

                Debug.WriteLine("[INFO] Prolog: " + rutaProlog);
                Debug.WriteLine("[INFO] Racket: " + rutaRacket);

                // Cargar el catálogo adicional cuando esté disponible.
                CatalogoCursos catalogo = CatalogoCursos.Vacio();
                if (File.Exists(rutaCatalogo))
                {
                    catalogo = new CatalogoAdapter(rutaCatalogo).Cargar();
                    Debug.WriteLine("[OK] Catálogo cargado. Cursos: " + catalogo.Count);
                }
                else
                {
                    Debug.WriteLine("[INFO] Catálogo C no disponible. Se utilizarán los datos de Racket.");
                }

                // Obtener las combinaciones y asociar sus resultados de validación.
                ICombinacionSource fuente = new RacketAdapter(rutaRacket, catalogo);
                IReadOnlyList<Combinacion> combinaciones = fuente.ObtenerCombinaciones();
                Debug.WriteLine("[OK] Combinaciones de Racket: " + combinaciones.Count);

                IReadOnlyList<Combinacion> resultado = new PrologAdapter(rutaProlog).Fusionar(combinaciones);

                // Comprobar que todos los objetos poseen un estado representable.
                // No ejecutar reglas académicas ni modificar los resultados recibidos.
                var pendientes = resultado.Where(c => c.Resultado.EstaPendiente)
                    .Select(c => c.Id).ToList();
                if (pendientes.Count > 0)
                {
                    throw new FormatoInvalidoException(
                        "Hay " + pendientes.Count + " combinaciones sin resultado de Prolog. IDs: " +
                        string.Join(", ", pendientes.Take(10)) + (pendientes.Count > 10 ? "..." : ""));
                }

                Debug.WriteLine("[OK] Combinaciones unificadas: " + resultado.Count);
                Debug.WriteLine("[INFO] Válidas: " + resultado.Count(c => c.Resultado.EsValida));
                Debug.WriteLine("[INFO] Rechazadas: " + resultado.Count(c => c.Resultado is Rechazada));
                return resultado.ToList().AsReadOnly();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] ServicioCarga.Cargar: " + ex);
                throw;
            }
        }
    }
}
