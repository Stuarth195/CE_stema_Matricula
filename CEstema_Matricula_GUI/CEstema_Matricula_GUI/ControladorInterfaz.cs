using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace CEstema_Matricula_GUI
{
    // Coordina las dependencias de carga, ordenamiento y presentación.
    // Todos los métodos se ejecutan en el hilo de interfaz gráfica.
    public sealed class ControladorInterfaz<TCombinacion> : IDisposable
    {
        private readonly Form1 interfaz;
        private readonly Func<string, IEnumerable<TCombinacion>> cargarDesdeAdapter;
        private readonly Func<IReadOnlyList<TCombinacion>, string, IEnumerable<TCombinacion>> ordenarConStrategy;
        private readonly Func<TCombinacion, CombinacionVista> mapearVista;
        private readonly IReadOnlyList<CriterioOrdenVista> criterios;
        private IReadOnlyList<TCombinacion> combinaciones = new List<TCombinacion>().AsReadOnly();
        private IReadOnlyList<CombinacionVista> vistaOriginal = new List<CombinacionVista>().AsReadOnly();
        private string criterioActivo;
        private bool ocupado;
        private bool dispuesto;

        // Recibe las funciones externas y suscribe los eventos de la interfaz.
        public ControladorInterfaz(Form1 interfaz,
            Func<string, IEnumerable<TCombinacion>> cargarDesdeAdapter,
            Func<IReadOnlyList<TCombinacion>, string, IEnumerable<TCombinacion>> ordenarConStrategy,
            Func<TCombinacion, CombinacionVista> mapearVista,
            IEnumerable<CriterioOrdenVista> criteriosDisponibles)
        {
            try
            {
                this.interfaz = interfaz ?? throw new ArgumentNullException(nameof(interfaz));
                this.cargarDesdeAdapter = cargarDesdeAdapter ?? throw new ArgumentNullException(nameof(cargarDesdeAdapter));
                this.ordenarConStrategy = ordenarConStrategy ?? throw new ArgumentNullException(nameof(ordenarConStrategy));
                this.mapearVista = mapearVista ?? throw new ArgumentNullException(nameof(mapearVista));
                if (criteriosDisponibles == null)
                    throw new ArgumentNullException(nameof(criteriosDisponibles));

                var opciones = criteriosDisponibles.ToList();
                if (opciones.Count < 2 || opciones.Any(c => c == null ||
                    string.IsNullOrWhiteSpace(c.Identificador) || string.IsNullOrWhiteSpace(c.Nombre)) ||
                    opciones.Select(c => c.Identificador).Distinct(StringComparer.Ordinal).Count() != opciones.Count)
                    throw new ArgumentException("Se requieren al menos dos criterios con identificadores únicos y nombres.");

                criterios = opciones.AsReadOnly();
                criterioActivo = criterios[0].Identificador;
                interfaz.ConfigurarCriterios(criterios);
                interfaz.MostrarEstado("Listo para cargar el archivo de resultados.");
                interfaz.ArchivoSeleccionado += CargarArchivo;
                interfaz.CriterioSeleccionado += OrdenarCombinaciones;
                Debug.WriteLine("[OK] Controlador conectado. Criterio inicial: " + criterioActivo);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] Inicialización del controlador: " + ex);
                throw;
            }
        }

        // Carga una colección, aplica el criterio activo y actualiza la vista.
        // Conserva la colección anterior hasta que finalice la presentación.
        public void CargarArchivo(string ruta)
        {
            if (ocupado || dispuesto)
            {
                Debug.WriteLine("[WARNING] Solicitud de carga ignorada.");
                return;
            }
            ocupado = true;
            try
            {
                if (string.IsNullOrWhiteSpace(ruta))
                    throw new ArgumentException("La ruta está vacía.");
                interfaz.MostrarEstado("Cargando resultados...");
                Debug.WriteLine("[INFO] Cargando: " + ruta);
                var entrada = Materializar(cargarDesdeAdapter(ruta));
                var original = ConvertirParaVista(entrada);
                var salida = AplicarCriterio(entrada, original, criterioActivo);
                interfaz.MostrarCombinaciones(salida);
                combinaciones = entrada;
                vistaOriginal = original;
                interfaz.MostrarEstado(entrada.Count + " combinaciones cargadas.");
                Debug.WriteLine("[OK] Colección almacenada: " + entrada.Count);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] CargarArchivo: " + ex);
                interfaz.MostrarError("No se pudo cargar el archivo: " + ex.Message);
            }
            finally { ocupado = false; }
        }

        // Reordena los objetos almacenados sin volver a solicitar el archivo.
        public void OrdenarCombinaciones(CriterioOrdenVista criterio)
        {
            if (ocupado || dispuesto || criterio == null || combinaciones.Count == 0)
            {
                Debug.WriteLine("[INFO] Solicitud de ordenamiento ignorada.");
                return;
            }
            ocupado = true;
            try
            {
                Debug.WriteLine("[INFO] Aplicando criterio: " + criterio.Identificador);
                var salida = AplicarCriterio(combinaciones, vistaOriginal, criterio.Identificador);
                interfaz.MostrarCombinaciones(salida);
                criterioActivo = criterio.Identificador;
                interfaz.MostrarEstado("Ordenado por: " + criterio.Nombre);
                Debug.WriteLine("[OK] Ordenamiento presentado: " + salida.Count);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] OrdenarCombinaciones: " + ex);
                interfaz.SeleccionarCriterio(criterioActivo);
                interfaz.MostrarError("No se pudo ordenar: " + ex.Message);
            }
            finally { ocupado = false; }
        }

        // Solicita el ordenamiento y comprueba la conservación de los datos visibles.
        private IReadOnlyList<CombinacionVista> AplicarCriterio(
            IReadOnlyList<TCombinacion> entrada, IReadOnlyList<CombinacionVista> original, string identificador)
        {
            if (!criterios.Any(c => c.Identificador == identificador))
                throw new ArgumentException("Criterio desconocido: " + identificador);
            if (entrada.Count == 0) return original;

            var ordenadas = Materializar(ordenarConStrategy(entrada.ToList().AsReadOnly(), identificador));
            var salida = ConvertirParaVista(ordenadas);
            if (salida.Count != original.Count)
                throw new InvalidOperationException("El ordenamiento cambió la cantidad de combinaciones.");

            var porId = original.ToDictionary(c => c.Identificador, StringComparer.Ordinal);
            foreach (var actual in salida)
            {
                CombinacionVista anterior;
                if (!porId.TryGetValue(actual.Identificador, out anterior) || !MismosDatos(anterior, actual))
                    throw new InvalidOperationException("El ordenamiento modificó los datos de una combinación.");
            }
            Debug.WriteLine("[OK] Integridad de la colección de vista verificada.");
            return salida;
        }

        // Compara los datos de presentación sin recalcular reglas ni métricas.
        private static bool MismosDatos(CombinacionVista a, CombinacionVista b)
        {
            if (a.EsValida != b.EsValida || a.MotivoRechazo != b.MotivoRechazo || a.Bloques.Count != b.Bloques.Count)
                return false;
            for (int i = 0; i < a.Bloques.Count; i++)
            {
                var x = a.Bloques[i];
                var y = b.Bloques[i];
                if (x.CodigoCurso != y.CodigoCurso || x.NombreCurso != y.NombreCurso ||
                    x.NumeroGrupo != y.NumeroGrupo || x.Dia != y.Dia ||
                    x.HoraInicio != y.HoraInicio || x.HoraFin != y.HoraFin)
                    return false;
            }
            return true;
        }

        // Materializa la entrada una sola vez y rechaza elementos nulos.
        private static IReadOnlyList<TCombinacion> Materializar(IEnumerable<TCombinacion> datos)
        {
            if (datos == null) throw new InvalidOperationException("No se recibió una colección.");
            var lista = datos.ToList();
            if (lista.Any(c => ReferenceEquals(c, null)))
                throw new InvalidOperationException("La colección contiene elementos nulos.");
            return lista.AsReadOnly();
        }

        // Convierte los objetos a contratos de presentación con identificadores únicos.
        private IReadOnlyList<CombinacionVista> ConvertirParaVista(IEnumerable<TCombinacion> datos)
        {
            var salida = datos.Select(mapearVista).ToList();
            if (salida.Any(c => c == null))
                throw new InvalidOperationException("El mapeador devolvió una combinación nula.");
            if (salida.Select(c => c.Identificador).Distinct(StringComparer.Ordinal).Count() != salida.Count)
                throw new InvalidOperationException("Hay identificadores duplicados.");
            return salida.AsReadOnly();
        }

        // Desuscribe los eventos al finalizar la ejecución.
        public void Dispose()
        {
            if (dispuesto) return;
            dispuesto = true;
            interfaz.ArchivoSeleccionado -= CargarArchivo;
            interfaz.CriterioSeleccionado -= OrdenarCombinaciones;
            Debug.WriteLine("[OK] Controlador desconectado.");
        }
    }
}
