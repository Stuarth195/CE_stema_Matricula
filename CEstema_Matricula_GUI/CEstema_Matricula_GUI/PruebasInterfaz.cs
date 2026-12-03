#if DEBUG
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace CEstema_Matricula_GUI
{
    // Entorno de pruebas aislado. No se incluye en las compilaciones Release.
    internal static class PruebasInterfaz
    {
        private const string Normal = "{\"caso\":\"normal\"}";
        private const string Vacio = "{\"caso\":\"vacio\"}";
        private const string Duplicado = "{\"caso\":\"duplicado\"}";
        private const string Error = "{\"caso\":\"error\"}";

        // Modelo mínimo independiente de los contratos de presentación.
        private sealed class CombinacionPrueba
        {
            public string Id;
            public bool Valida;
            public string Motivo;
            public BloqueHorarioVista[] Bloques;
        }

        // Ejecuta las comprobaciones iniciales y deja la interfaz abierta para pruebas manuales.
        public static void Ejecutar()
        {
            string carpeta = Path.Combine(Path.GetTempPath(), "CEmestre-Pruebas-" + Guid.NewGuid().ToString("N"));
            try
            {
                Directory.CreateDirectory(carpeta);
                string rutaNormal = CrearArchivo(carpeta, "normal.json", Normal);
                string rutaVacia = CrearArchivo(carpeta, "vacio.json", Vacio);
                CrearArchivo(carpeta, "duplicado.json", Duplicado);
                CrearArchivo(carpeta, "error.json", Error);
                Debug.WriteLine("[INFO] Archivos de prueba: " + carpeta);

                int cargas = 0;
                int ordenamientos = 0;
                using (var formulario = new Form1())
                using (var controlador = new ControladorInterfaz<CombinacionPrueba>(
                    formulario,
                    ruta => { cargas++; return CargarSimulado(ruta); },
                    (datos, criterio) => { ordenamientos++; return OrdenarSimulado(datos, criterio); },
                    MapearSimulado,
                    new[] { new CriterioOrdenVista("asc", "ID ascendente (prueba)"),
                            new CriterioOrdenVista("desc", "ID descendente (prueba)") }))
                {
                    formulario.Shown += (sender, args) =>
                    {
                        try
                        {
                            EjecutarComprobaciones(formulario, controlador, rutaNormal, rutaVacia,
                                () => cargas, () => ordenamientos);
                            formulario.MostrarEstado("Pruebas automáticas aprobadas. Archivos: " + carpeta);
                        }
                        catch (Exception ex)
                        {
                            Debug.WriteLine("[ERROR] PRUEBAS: " + ex);
                            formulario.MostrarError("Fallaron las pruebas: " + ex.Message);
                        }
                    };
                    Application.Run(formulario);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] Entorno de pruebas: " + ex);
                MessageBox.Show(ex.Message, "Error de pruebas", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                try { if (Directory.Exists(carpeta)) Directory.Delete(carpeta, true); }
                catch (Exception ex) { Debug.WriteLine("[WARNING] Limpieza de archivos de prueba: " + ex); }
            }
        }

        private static string CrearArchivo(string carpeta, string nombre, string contenido)
        {
            string ruta = Path.Combine(carpeta, nombre);
            File.WriteAllText(ruta, contenido);
            return ruta;
        }

        // Lee un archivo de control y devuelve un escenario predefinido.
        // No interpreta el esquema de resultados de producción.
        private static IEnumerable<CombinacionPrueba> CargarSimulado(string ruta)
        {
            switch (File.ReadAllText(ruta).Trim())
            {
                case Normal: return CrearDatos();
                case Vacio: return new CombinacionPrueba[0];
                case Duplicado:
                    var datos = CrearDatos();
                    return new[] { datos[0], datos[0] };
                case Error: throw new InvalidDataException("Fallo de carga simulado.");
                default: throw new InvalidDataException("Archivo no reconocido por el componente de prueba.");
            }
        }

        private static CombinacionPrueba[] CrearDatos()
        {
            return new[]
            {
                new CombinacionPrueba { Id = "C03", Valida = true, Motivo = "", Bloques = new[]
                    { Bloque("CE03", "Programación", "02", DayOfWeek.Wednesday, 10, 12) } },
                new CombinacionPrueba { Id = "C01", Valida = true, Motivo = "", Bloques = new[]
                    { Bloque("CE01", "Álgebra Lineal", "01", DayOfWeek.Monday, 7, 9),
                      Bloque("CE01", "Álgebra Lineal", "01", DayOfWeek.Friday, 7, 9) } },
                new CombinacionPrueba { Id = "C04", Valida = false, Motivo = "Motivo de rechazo de prueba.", Bloques = new[]
                    { Bloque("CE04", "Física", "03", DayOfWeek.Saturday, 13, 15) } },
                new CombinacionPrueba { Id = "C02", Valida = true, Motivo = "", Bloques = new[]
                    { Bloque("CE02", "Laboratorio de computadores", "01", DayOfWeek.Thursday, 18, 20) } }
            };
        }

        private static BloqueHorarioVista Bloque(string codigo, string nombre, string grupo,
            DayOfWeek dia, int inicio, int fin)
        {
            return new BloqueHorarioVista(codigo, nombre, grupo, dia,
                TimeSpan.FromHours(inicio), TimeSpan.FromHours(fin));
        }

        // Devuelve los mismos objetos en el orden solicitado.
        private static IEnumerable<CombinacionPrueba> OrdenarSimulado(
            IReadOnlyList<CombinacionPrueba> datos, string criterio)
        {
            if (criterio == "asc") return datos.OrderBy(c => c.Id, StringComparer.Ordinal).ToList();
            if (criterio == "desc") return datos.OrderByDescending(c => c.Id, StringComparer.Ordinal).ToList();
            throw new ArgumentException("Criterio de prueba desconocido.");
        }

        private static CombinacionVista MapearSimulado(CombinacionPrueba dato)
        {
            return new CombinacionVista(dato.Id, dato.Valida, dato.Motivo, dato.Bloques);
        }

        // Comprueba los controles por sus nombres sin acceder a atributos privados.
        private static T Buscar<T>(Form1 formulario, string nombre) where T : Control
        {
            T control = formulario.Controls.Find(nombre, true).OfType<T>().SingleOrDefault();
            if (control == null) throw new InvalidOperationException("Control no encontrado: " + nombre);
            return control;
        }

        private static void Verificar(bool condicion, string descripcion)
        {
            if (!condicion) throw new InvalidOperationException(descripcion);
            Debug.WriteLine("[OK] PRUEBA: " + descripcion);
        }

        private static string IdSeleccionado(ListBox lista)
        {
            var seleccion = lista.SelectedItem as CombinacionVista;
            return seleccion == null ? null : seleccion.Identificador;
        }

        // Comprueba carga, selección, ordenamiento y actualización de listas.
        private static void EjecutarComprobaciones(Form1 formulario,
            ControladorInterfaz<CombinacionPrueba> controlador, string normal, string vacio,
            Func<int> cargas, Func<int> ordenamientos)
        {
            var validas = Buscar<ListBox>(formulario, "lista_CombinacionesValidas");
            var rechazadas = Buscar<ListBox>(formulario, "lista_CombinacionesRechazadas");
            var combo = Buscar<ComboBox>(formulario, "combo_CriterioOrden");
            var pestanas = Buscar<TabControl>(formulario, "pestanas_Combinaciones");
            var motivo = Buscar<RichTextBox>(formulario, "texto_MotivoRechazo");
            var estado = Buscar<Label>(formulario, "etiqueta_EstadoCombinacion");
            var resumenHorario = Buscar<Label>(formulario, "etiqueta_ResumenHorario");

            Verificar(validas.Items.Count == 0 && rechazadas.Items.Count == 0 && !combo.Enabled,
                "Inicio sin combinaciones y selector deshabilitado");
            Verificar(combo.Items.Count == 2 && ordenamientos() == 0, "Configuración sin ordenamiento prematuro");

            controlador.CargarArchivo(normal);
            Verificar(validas.Items.Count == 3 && rechazadas.Items.Count == 1 && combo.Enabled,
                "Carga de tres válidas y una rechazada");
            Verificar(IdSeleccionado(validas) == "C01" && estado.Text == "Combinación válida",
                "Selección inicial y estado válido");
            Verificar(resumenHorario.Text.Contains("C01"), "Resumen del horario seleccionado");
            validas.SelectedIndex = 1;
            Verificar(IdSeleccionado(validas) == "C02" && resumenHorario.Text.Contains("C02"),
                "Actualización al seleccionar otra combinación");

            int cargasAntes = cargas();
            int ordenesAntes = ordenamientos();
            combo.SelectedIndex = 1;
            Verificar(((CombinacionVista)validas.Items[0]).Identificador == "C03" &&
                ((CombinacionVista)validas.Items[2]).Identificador == "C01", "Orden descendente presentado");
            Verificar(IdSeleccionado(validas) == "C02", "Selección conservada al reordenar");
            Verificar(cargas() == cargasAntes && ordenamientos() == ordenesAntes + 1,
                "Cambio de criterio sin volver a cargar el archivo");
            pestanas.SelectedIndex = 1;
            Verificar(IdSeleccionado(rechazadas) == "C04" && estado.Text == "Combinación rechazada" &&
                motivo.Text == "Motivo de rechazo de prueba." && resumenHorario.Text.Contains("C04"),
                "Selección rechazada, motivo y resumen correctos");
            combo.SelectedIndex = 0;
            Verificar(validas.Items.Count == 3 && rechazadas.Items.Count == 1 &&
                ((CombinacionVista)validas.Items[0]).Identificador == "C01", "Retorno al orden ascendente sin pérdida de datos");

            controlador.CargarArchivo(vacio);
            Verificar(validas.Items.Count == 0 && rechazadas.Items.Count == 0 && !combo.Enabled && estado.Text == "Sin selección",
                "Carga vacía limpia las listas y el detalle");
            controlador.CargarArchivo(normal);
            Verificar(validas.Items.Count == 3 && rechazadas.Items.Count == 1 && combo.Enabled,
                "Recarga sin duplicaciones");
            Debug.WriteLine("[OK] TODAS LAS COMPROBACIONES AUTOMÁTICAS APROBADAS.");
        }
    }
}
#endif
