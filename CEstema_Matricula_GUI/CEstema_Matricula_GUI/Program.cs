using System;
using System.Windows.Forms;
#if DEBUG
using System.Diagnostics;
using System.Linq;
using CS.Dominio;
#endif

namespace CEstema_Matricula_GUI
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

#if DEBUG
            try
            {
                // Ejecutar las pruebas aisladas de interfaz y controlador.
                if (args.Contains("--pruebas"))
                {
                    PruebasInterfaz.Ejecutar();
                    return;
                }

                // Comprobar la carga y el mapeo con los adaptadores reales.
                if (args.Contains("--pruebas-carga"))
                    PruebasCargaReal.Ejecutar();

                // Conectar la carga y el mapeo reales con criterios temporales.
                using (var formulario = new Form1())
                using (var controlador = new ControladorInterfaz<Combinacion>(
                    formulario,
                    ServicioCarga.Cargar,
                    (datos, criterio) => criterio switch
                    {
                        "prueba_asc" => datos.OrderBy(c => c.Id).ToList(),
                        "prueba_desc" => datos.OrderByDescending(c => c.Id).ToList(),
                        _ => throw new ArgumentException("Criterio de prueba desconocido.")
                    },
                    MapeadorVista.Convertir,
                    new[]
                    {
                        new CriterioOrdenVista("prueba_asc", "ID ascendente (prueba)"),
                        new CriterioOrdenVista("prueba_desc", "ID descendente (prueba)")
                    }))
                {
                    Debug.WriteLine("[INFO] Carga real; ordenamiento temporal de prueba.");
                    Application.Run(formulario);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] Inicio de aplicación: " + ex);
                MessageBox.Show(ex.Message, "Error de inicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.ExitCode = 1;
            }
#else
            // Evitar distribuir la configuración de pruebas como integración definitiva.
            MessageBox.Show("La conexión de los criterios definitivos de ordenamiento está pendiente.",
                "Integración pendiente", MessageBoxButtons.OK, MessageBoxIcon.Information);
#endif
        }
    }
}
