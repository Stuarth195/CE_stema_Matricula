using System;
using System.Windows.Forms;
using System.Diagnostics;
using System.Linq;
using CS.Dominio;
using CS.Ordenamiento;

namespace CEstema_Matricula_GUI
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
#if DEBUG
                // Ejecutar las pruebas aisladas de interfaz y controlador.
                if (args.Contains("--pruebas"))
                {
                    PruebasInterfaz.Ejecutar();
                    return;
                }

                // Comprobar la carga y el mapeo con los adaptadores reales.
                if (args.Contains("--pruebas-carga"))
                    PruebasCargaReal.Ejecutar();

#endif

                // Obtener las estrategias disponibles y asociarlas a identificadores únicos.
                var criterios = OrdenadorCombinaciones.ObtenerCriteriosDisponibles();
                var criteriosPorId = criterios.ToDictionary(
                    criterio => criterio.GetType().Name, StringComparer.Ordinal);

                // Preparar las opciones del selector sin trasladar la lógica a la vista.
                var criteriosVista = criterios.Select(criterio =>
                    new CriterioOrdenVista(criterio.GetType().Name, criterio.Nombre)).ToList();

                // Inicializar el contexto Strategy con el primer criterio disponible.
                var ordenador = new OrdenadorCombinaciones(criterios[0]);

                Debug.WriteLine("[OK] Estrategias disponibles: " + criterios.Count);
                foreach (var criterio in criterios)
                    Debug.WriteLine("[INFO] Criterio: " + criterio.Nombre);

                // Conectar la carga, el ordenamiento y el mapeo definitivos.
                using (var formulario = new Form1())
                using (var controlador = new ControladorInterfaz<Combinacion>(
                    formulario,
                    ServicioCarga.Cargar,
                    (datos, identificador) =>
                    {
                        // Resolver la estrategia seleccionada por el usuario.
                        if (!criteriosPorId.TryGetValue(identificador, out var estrategia))
                            throw new ArgumentException("Criterio desconocido: " + identificador);

                        // Intercambiar la estrategia sin recargar los archivos.
                        ordenador.EstablecerCriterio(estrategia);
                        Debug.WriteLine("[INFO] Estrategia activa: " + estrategia.Nombre);

                        // Delegar el ordenamiento sin modificar la colección original.
                        var resultado = ordenador.Ordenar(datos);
                        Debug.WriteLine("[OK] Combinaciones ordenadas: " + resultado.Count);
                        return resultado;
                    },
                    MapeadorVista.Convertir,
                    criteriosVista))
                {
                    Debug.WriteLine("[OK] Integración de componentes completada.");
                    Application.Run(formulario);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] Inicio de aplicación: " + ex);
                MessageBox.Show(ex.Message, "Error de inicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.ExitCode = 1;
            }
        }
    }
}
