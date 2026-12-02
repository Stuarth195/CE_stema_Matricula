using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CEstema_Matricula_GUI
{
    public partial class Form1 : Form
    {
        // Controles con nombres explícitos. Se crean por código, no en el diseñador.
        private TableLayoutPanel tabla_DistribucionPrincipal;
        private TableLayoutPanel tabla_Encabezado;
        private TableLayoutPanel tabla_Herramientas;
        private TableLayoutPanel tabla_Contenido;
        private TableLayoutPanel tabla_ExploradorCombinaciones;
        private TableLayoutPanel tabla_DetalleCombinacion;
        private TableLayoutPanel tabla_Horario;
        private Label etiqueta_TituloAplicacion;
        private Label etiqueta_SubtituloAplicacion;
        private Button boton_CargarArchivo;
        private Label etiqueta_CriterioOrden;
        private ComboBox combo_CriterioOrden;
        private Label etiqueta_TituloCombinaciones;
        private Label etiqueta_ResumenCombinaciones;
        private TabControl pestanas_Combinaciones;
        private TabPage pestana_CombinacionesValidas;
        private TabPage pestana_CombinacionesRechazadas;
        private ListBox lista_CombinacionesValidas;
        private ListBox lista_CombinacionesRechazadas;
        private Label etiqueta_EstadoCombinacion;
        private Label etiqueta_TituloMotivo;
        private RichTextBox texto_MotivoRechazo;
        private Label etiqueta_TituloHorario;
        private Label etiqueta_ResumenHorario;
        private HorarioControl control_HorarioSemanal;
        private Label etiqueta_EstadoAplicacion;
        private OpenFileDialog dialogo_SeleccionArchivo;
        private ToolTip ayuda_Controles;

        // INTEGRACION: esta coleccion es una copia para presentar datos en la interfaz.
        // El controlador externo debe conservar el modelo real de David y solicitar el ordenamiento a Claudio.
        // No usar esta lista para validar reglas academicas ni generar combinaciones nuevas.
        private readonly List<CombinacionVista> combinaciones = new List<CombinacionVista>();
        private bool actualizandoCombinaciones;
        private bool actualizandoCriterios;
        private bool datosPresentados;

        // Puntos de conexión para el Adapter de David y las Strategy de Claudio.
        // TODO [01 - CARGA EXTERNA]: en ControladorInterfaz.cs suscribir:
        // interfaz.ArchivoSeleccionado += CargarArchivo;
        // CargarArchivo(ruta) debe llamar al Adapter de David, adaptar los resultados al modelo de vista
        // y devolverlos a la interfaz mediante interfaz.MostrarCombinaciones(resultadosVista).
        // El Form solo comunica la ruta; no lee ni deserializa el archivo.
        public event Action<string> ArchivoSeleccionado;
        // TODO [02 - ORDENAMIENTO EXTERNO]: en ControladorInterfaz.cs suscribir:
        // interfaz.CriterioSeleccionado += OrdenarCombinaciones;
        // OrdenarCombinaciones(criterio) debe elegir la Strategy de Claudio por criterio.Identificador,
        // ordenar el modelo real y llamar a interfaz.MostrarCombinaciones(resultadosOrdenadosVista).
        public event Action<CriterioOrdenVista> CriterioSeleccionado;

        public Form1()
        {
            InitializeComponent();
            // CONSERVAR: construccion visual solamente. Crear el controlador fuera de Form1 (Program.cs).
            // Ejemplo futuro en Program.cs: crear Form1, conectar ControladorInterfaz y ejecutar Application.Run(formulario).
            ConstruirInterfaz();
            Load -= Form1_Load;
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!datosPresentados)
            {
                // TODO [03 - INICIO REAL / CAMBIAR AQUI]: retirar esta llamada y el mensaje de demostracion
                // cuando la carga real este conectada. Si se desea carga automatica, solicitarla al controlador externo.
                // Si la carga es manual, iniciar con la lista vacia y esperar el boton Cargar archivo.
                CargarDatosDemostracion(); // Eliminar esta llamada cuando esté conectado el modelo real.
                MostrarEstado("Modo demostración · Los datos son simulados.");
            }
        }

        private void ConstruirInterfaz()
        {
            SuspendLayout();
            // Se parte del Form1 vacío del proyecto WinForms.
            Controls.Clear();
            Text = "CEmestre | Matrícula";
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1280, 760);
            MinimumSize = new Size(820, 560);
            BackColor = PaletaVisual.Fondo;
            ForeColor = PaletaVisual.Texto;
            Font = new Font("Segoe UI", 10f);

            dialogo_SeleccionArchivo = new OpenFileDialog
            {
                Title = "Seleccionar resultados del proyecto",
                Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };
            ayuda_Controles = new ToolTip { AutoPopDelay = 10000, InitialDelay = 400 };

            tabla_DistribucionPrincipal = CrearTabla("tabla_DistribucionPrincipal", PaletaVisual.Fondo, 1, 4);
            tabla_DistribucionPrincipal.Padding = new Padding(20, 14, 20, 10);
            tabla_DistribucionPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tabla_DistribucionPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            tabla_DistribucionPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            tabla_DistribucionPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            tabla_DistribucionPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

            ConstruirEncabezado();
            ConstruirHerramientas();
            ConstruirContenido();

            etiqueta_EstadoAplicacion = CrearEtiqueta("etiqueta_EstadoAplicacion", "Listo para cargar datos.", 9f, false, PaletaVisual.TextoSecundario);
            etiqueta_EstadoAplicacion.AutoEllipsis = true;
            etiqueta_EstadoAplicacion.Margin = new Padding(2, 4, 2, 0);
            tabla_DistribucionPrincipal.Controls.Add(etiqueta_EstadoAplicacion, 0, 3);
            Controls.Add(tabla_DistribucionPrincipal);
            ResumeLayout(true);

            // TODO [04 - CRITERIOS REALES / CAMBIAR AQUI]: estos criterios son provisionales.
            // Cuando Claudio confirme los criterios, quitar este bloque de prueba y hacer que el controlador
            // invoque interfaz.ConfigurarCriterios(criteriosDisponibles) con los identificadores reales.
            // ConfigurarCriterios no ejecuta el ordenamiento inicial; el controlador puede aplicarlo al cargar datos.
            ConfigurarCriterios(new[]
            {
                new CriterioOrdenVista("dias", "Menos días en el TEC"),
                new CriterioOrdenVista("huecos", "Menos huecos entre clases")
            });
        }

        private void ConstruirEncabezado()
        {
            tabla_Encabezado = CrearTabla("tabla_Encabezado", PaletaVisual.Fondo, 1, 2);
            tabla_Encabezado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tabla_Encabezado.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            tabla_Encabezado.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            etiqueta_TituloAplicacion = CrearEtiqueta("etiqueta_TituloAplicacion", "CEmestre  /  Constructor de horarios", 20f, true, PaletaVisual.Acento);
            etiqueta_SubtituloAplicacion = CrearEtiqueta("etiqueta_SubtituloAplicacion", "MATRÍCULA  ·  Explorador de combinaciones y horario semanal", 10f, false, PaletaVisual.TextoSecundario);
            tabla_Encabezado.Controls.Add(etiqueta_TituloAplicacion, 0, 0);
            tabla_Encabezado.Controls.Add(etiqueta_SubtituloAplicacion, 0, 1);
            tabla_DistribucionPrincipal.Controls.Add(tabla_Encabezado, 0, 0);
        }

        private void ConstruirHerramientas()
        {
            tabla_Herramientas = CrearTabla("tabla_Herramientas", PaletaVisual.Superficie, 3, 1);
            tabla_Herramientas.Padding = new Padding(10, 8, 10, 8);
            tabla_Herramientas.Margin = new Padding(0, 0, 0, 10);
            tabla_Herramientas.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 178));
            tabla_Herramientas.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
            tabla_Herramientas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tabla_Herramientas.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            boton_CargarArchivo = new Button
            {
                Name = "boton_CargarArchivo",
                Text = "Cargar archivo",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = PaletaVisual.Acento,
                ForeColor = PaletaVisual.TextoSobreAcento,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Margin = new Padding(0),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            boton_CargarArchivo.FlatAppearance.BorderSize = 0;
            boton_CargarArchivo.FlatAppearance.MouseOverBackColor = PaletaVisual.AcentoHover;
            boton_CargarArchivo.FlatAppearance.MouseDownBackColor = PaletaVisual.Acento;
            // CONEXION DEL BOTON: este evento llama al metodo visual de seleccion de archivo (TODO 01/05).
            // Conservar aunque el boton cambie de posicion; la lectura real va fuera de Form1.
            boton_CargarArchivo.Click += Boton_CargarArchivo_Click;
            ayuda_Controles.SetToolTip(boton_CargarArchivo, "Seleccionar el archivo de resultados de las etapas anteriores.");

            etiqueta_CriterioOrden = CrearEtiqueta("etiqueta_CriterioOrden", "Ordenar por", 10f, false, PaletaVisual.TextoSecundario);
            etiqueta_CriterioOrden.TextAlign = ContentAlignment.MiddleRight;
            etiqueta_CriterioOrden.Margin = new Padding(6, 0, 10, 0);
            combo_CriterioOrden = new ComboBox
            {
                Name = "combo_CriterioOrden",
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 28,
                FlatStyle = FlatStyle.Flat,
                BackColor = PaletaVisual.SuperficieElevada,
                ForeColor = PaletaVisual.Texto,
                IntegralHeight = false,
                MaxDropDownItems = 10,
                Margin = new Padding(0, 3, 0, 0)
            };
            combo_CriterioOrden.DrawItem += Combo_CriterioOrden_DrawItem;
            // CONEXION DEL SELECTOR: notifica el criterio elegido a la logica externa (TODO 02/06).
            combo_CriterioOrden.SelectedIndexChanged += Combo_CriterioOrden_SelectedIndexChanged;
            tabla_Herramientas.Controls.Add(boton_CargarArchivo, 0, 0);
            tabla_Herramientas.Controls.Add(etiqueta_CriterioOrden, 1, 0);
            tabla_Herramientas.Controls.Add(combo_CriterioOrden, 2, 0);
            tabla_DistribucionPrincipal.Controls.Add(tabla_Herramientas, 0, 1);
        }

        private void ConstruirContenido()
        {
            tabla_Contenido = CrearTabla("tabla_Contenido", PaletaVisual.Fondo, 2, 1);
            tabla_Contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));
            tabla_Contenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68f));
            tabla_Contenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            ConstruirExplorador();
            ConstruirHorario();
            tabla_DistribucionPrincipal.Controls.Add(tabla_Contenido, 0, 2);
        }

        private void ConstruirExplorador()
        {
            tabla_ExploradorCombinaciones = CrearTabla("tabla_ExploradorCombinaciones", PaletaVisual.Superficie, 1, 4);
            tabla_ExploradorCombinaciones.Padding = new Padding(12);
            tabla_ExploradorCombinaciones.Margin = new Padding(0, 0, 8, 0);
            tabla_ExploradorCombinaciones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tabla_ExploradorCombinaciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 29));
            tabla_ExploradorCombinaciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            tabla_ExploradorCombinaciones.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            tabla_ExploradorCombinaciones.RowStyles.Add(new RowStyle(SizeType.Absolute, 138));
            etiqueta_TituloCombinaciones = CrearEtiqueta("etiqueta_TituloCombinaciones", "Combinaciones", 14f, true, PaletaVisual.Texto);
            etiqueta_ResumenCombinaciones = CrearEtiqueta("etiqueta_ResumenCombinaciones", "0 combinaciones", 9f, false, PaletaVisual.TextoSecundario);
            etiqueta_ResumenCombinaciones.AutoEllipsis = true;

            pestanas_Combinaciones = new TabControl
            {
                Name = "pestanas_Combinaciones",
                Dock = DockStyle.Fill,
                DrawMode = TabDrawMode.OwnerDrawFixed,
                SizeMode = TabSizeMode.Normal,
                Padding = new Point(9, 6),
                Margin = new Padding(0, 4, 0, 10)
            };
            pestanas_Combinaciones.DrawItem += Pestanas_Combinaciones_DrawItem;
            pestana_CombinacionesValidas = new TabPage("Válidas") { Name = "pestana_CombinacionesValidas", BackColor = PaletaVisual.Superficie, Padding = new Padding(3) };
            pestana_CombinacionesRechazadas = new TabPage("Rechazadas") { Name = "pestana_CombinacionesRechazadas", BackColor = PaletaVisual.Superficie, Padding = new Padding(3) };
            lista_CombinacionesValidas = CrearLista("lista_CombinacionesValidas");
            lista_CombinacionesRechazadas = CrearLista("lista_CombinacionesRechazadas");
            pestana_CombinacionesValidas.Controls.Add(lista_CombinacionesValidas);
            pestana_CombinacionesRechazadas.Controls.Add(lista_CombinacionesRechazadas);
            pestanas_Combinaciones.TabPages.Add(pestana_CombinacionesValidas);
            pestanas_Combinaciones.TabPages.Add(pestana_CombinacionesRechazadas);
            // CONEXION DEL FILTRO VISUAL: cambiar de pestana muestra las combinaciones ya clasificadas.
            // No se recalculan las reglas de Prolog. Si luego se necesita un filtro funcional adicional,
            // crear un evento propio para que el controlador aplique ese filtro fuera del Form.
            pestanas_Combinaciones.SelectedIndexChanged += Pestanas_Combinaciones_SelectedIndexChanged;
            // CONEXION DE LAS LISTAS: seleccionar una combinacion actualiza su detalle y horario.
            lista_CombinacionesValidas.SelectedIndexChanged += Lista_Combinaciones_SelectedIndexChanged;
            lista_CombinacionesRechazadas.SelectedIndexChanged += Lista_Combinaciones_SelectedIndexChanged;

            tabla_DetalleCombinacion = CrearTabla("tabla_DetalleCombinacion", PaletaVisual.SuperficieElevada, 1, 3);
            tabla_DetalleCombinacion.Padding = new Padding(8);
            tabla_DetalleCombinacion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tabla_DetalleCombinacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            tabla_DetalleCombinacion.RowStyles.Add(new RowStyle(SizeType.Absolute, 21));
            tabla_DetalleCombinacion.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            etiqueta_EstadoCombinacion = CrearEtiqueta("etiqueta_EstadoCombinacion", "Sin selección", 11f, true, PaletaVisual.TextoSecundario);
            etiqueta_TituloMotivo = CrearEtiqueta("etiqueta_TituloMotivo", "Motivo / información", 9f, false, PaletaVisual.TextoSecundario);
            texto_MotivoRechazo = new RichTextBox
            {
                Name = "texto_MotivoRechazo",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                WordWrap = true,
                ScrollBars = RichTextBoxScrollBars.Vertical,
                BorderStyle = BorderStyle.None,
                BackColor = PaletaVisual.SuperficieElevada,
                ForeColor = PaletaVisual.Texto,
                Font = new Font("Segoe UI", 9.5f),
                DetectUrls = false,
                Margin = new Padding(0, 2, 0, 0),
                Text = "Seleccioná una combinación para consultar su estado."
            };
            tabla_DetalleCombinacion.Controls.Add(etiqueta_EstadoCombinacion, 0, 0);
            tabla_DetalleCombinacion.Controls.Add(etiqueta_TituloMotivo, 0, 1);
            tabla_DetalleCombinacion.Controls.Add(texto_MotivoRechazo, 0, 2);
            tabla_ExploradorCombinaciones.Controls.Add(etiqueta_TituloCombinaciones, 0, 0);
            tabla_ExploradorCombinaciones.Controls.Add(etiqueta_ResumenCombinaciones, 0, 1);
            tabla_ExploradorCombinaciones.Controls.Add(pestanas_Combinaciones, 0, 2);
            tabla_ExploradorCombinaciones.Controls.Add(tabla_DetalleCombinacion, 0, 3);
            tabla_Contenido.Controls.Add(tabla_ExploradorCombinaciones, 0, 0);
        }

        private void ConstruirHorario()
        {
            tabla_Horario = CrearTabla("tabla_Horario", PaletaVisual.Superficie, 1, 3);
            tabla_Horario.Padding = new Padding(12);
            tabla_Horario.Margin = new Padding(8, 0, 0, 0);
            tabla_Horario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            tabla_Horario.RowStyles.Add(new RowStyle(SizeType.Absolute, 29));
            tabla_Horario.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            tabla_Horario.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            etiqueta_TituloHorario = CrearEtiqueta("etiqueta_TituloHorario", "Horario semanal", 14f, true, PaletaVisual.Texto);
            etiqueta_ResumenHorario = CrearEtiqueta("etiqueta_ResumenHorario", "Seleccioná una combinación", 9f, false, PaletaVisual.TextoSecundario);
            etiqueta_ResumenHorario.AutoEllipsis = true;
            control_HorarioSemanal = new HorarioControl { Margin = new Padding(0, 4, 0, 0) };
            tabla_Horario.Controls.Add(etiqueta_TituloHorario, 0, 0);
            tabla_Horario.Controls.Add(etiqueta_ResumenHorario, 0, 1);
            tabla_Horario.Controls.Add(control_HorarioSemanal, 0, 2);
            tabla_Contenido.Controls.Add(tabla_Horario, 1, 0);
        }

        // API pública de presentación: admite cualquier cantidad de combinaciones.
        // Invocar en el hilo de interfaz de WinForms.
        // TODO [07 - RECIBIR RESULTADOS]: el controlador llamara a este metodo despues de cargar,
        // ordenar o aplicar un filtro externo. No cambiarlo por un lector de archivos ni un algoritmo de ordenamiento.
        // Ejemplo: interfaz.MostrarCombinaciones(resultadosVista);
        // Adaptar el modelo real de David a CombinacionVista fuera del formulario.
        public void MostrarCombinaciones(IEnumerable<CombinacionVista> nuevasCombinaciones)
        {
            List<CombinacionVista> entrada = (nuevasCombinaciones ?? Enumerable.Empty<CombinacionVista>())
                .Where(combinacion => combinacion != null).ToList();
            CombinacionVista anterior = ObtenerCombinacionSeleccionada();
            int pestanaAnterior = pestanas_Combinaciones.SelectedIndex;
            datosPresentados = true;
            actualizandoCombinaciones = true;
            lista_CombinacionesValidas.BeginUpdate();
            lista_CombinacionesRechazadas.BeginUpdate();
            try
            {
                combinaciones.Clear();
                combinaciones.AddRange(entrada);
                lista_CombinacionesValidas.Items.Clear();
                lista_CombinacionesRechazadas.Items.Clear();
                foreach (CombinacionVista combinacion in combinaciones)
                {
                    // CONSERVAR: distribucion visual segun el estado que ya fue calculado por Prolog.
                    // No es una validacion academica ni un algoritmo de filtrado del dominio.
                    ListBox destino = combinacion.EsValida ? lista_CombinacionesValidas : lista_CombinacionesRechazadas;
                    destino.Items.Add(combinacion);
                }
                ActualizarAnchoLista(lista_CombinacionesValidas);
                ActualizarAnchoLista(lista_CombinacionesRechazadas);
                int validas = lista_CombinacionesValidas.Items.Count;
                int rechazadas = lista_CombinacionesRechazadas.Items.Count;
                etiqueta_ResumenCombinaciones.Text = validas + " válidas  /  " + rechazadas + " rechazadas";
                ayuda_Controles.SetToolTip(etiqueta_ResumenCombinaciones, etiqueta_ResumenCombinaciones.Text);
                if (anterior != null)
                {
                    ListBox listaAnterior = anterior.EsValida ? lista_CombinacionesValidas : lista_CombinacionesRechazadas;
                    int indice = -1;
                    for (int i = 0; i < listaAnterior.Items.Count; i++)
                    {
                        if (((CombinacionVista)listaAnterior.Items[i]).Identificador == anterior.Identificador) { indice = i; break; }
                    }
                    if (indice >= 0)
                    {
                        pestanas_Combinaciones.SelectedIndex = anterior.EsValida ? 0 : 1;
                        listaAnterior.SelectedIndex = indice;
                    }
                }
                if (ObtenerCombinacionSeleccionada() == null)
                {
                    pestanas_Combinaciones.SelectedIndex = pestanaAnterior == 1 && rechazadas > 0 ? 1 : validas > 0 ? 0 : rechazadas > 0 ? 1 : 0;
                    SeleccionarPrimeraCombinacionDisponible();
                }
            }
            finally
            {
                lista_CombinacionesValidas.EndUpdate();
                lista_CombinacionesRechazadas.EndUpdate();
                actualizandoCombinaciones = false;
            }
            MostrarSeleccionActual();
            MostrarEstado(combinaciones.Count + " combinaciones disponibles.");
        }

        // ENTRADA DESDE EL CONTROLADOR: recibe las opciones disponibles de ordenamiento (TODO 04).
        // Este metodo solo llena el ComboBox; no ejecuta ninguna Strategy.
        public void ConfigurarCriterios(IEnumerable<CriterioOrdenVista> criterios)
        {
            actualizandoCriterios = true;
            combo_CriterioOrden.BeginUpdate();
            try
            {
                combo_CriterioOrden.Items.Clear();
                foreach (CriterioOrdenVista criterio in criterios ?? Enumerable.Empty<CriterioOrdenVista>())
                    if (criterio != null) combo_CriterioOrden.Items.Add(criterio);
                combo_CriterioOrden.SelectedIndex = combo_CriterioOrden.Items.Count > 0 ? 0 : -1;
                combo_CriterioOrden.Enabled = combo_CriterioOrden.Items.Count > 0;
            }
            finally { combo_CriterioOrden.EndUpdate(); actualizandoCriterios = false; }
        }

        // ENTRADA DESDE EL CONTROLADOR: mostrar mensajes de carga, errores o resultados de operaciones.
        // Ejemplo: interfaz.MostrarEstado("Archivo cargado correctamente");
        public void MostrarEstado(string mensaje)
        {
            etiqueta_EstadoAplicacion.Text = mensaje ?? "";
            ayuda_Controles.SetToolTip(etiqueta_EstadoAplicacion, etiqueta_EstadoAplicacion.Text);
        }

        private ListBox ObtenerListaActiva()
        {
            return pestanas_Combinaciones.SelectedTab == pestana_CombinacionesRechazadas
                ? lista_CombinacionesRechazadas : lista_CombinacionesValidas;
        }
        private CombinacionVista ObtenerCombinacionSeleccionada()
        {
            return ObtenerListaActiva().SelectedItem as CombinacionVista;
        }
        private void SeleccionarPrimeraCombinacionDisponible()
        {
            ListBox lista = ObtenerListaActiva();
            if (lista.SelectedIndex < 0 && lista.Items.Count > 0) lista.SelectedIndex = 0;
        }
        private void MostrarSeleccionActual()
        {
            CombinacionVista combinacion = ObtenerCombinacionSeleccionada();
            if (combinacion == null)
            {
                etiqueta_EstadoCombinacion.Text = "Sin selección";
                etiqueta_EstadoCombinacion.ForeColor = PaletaVisual.TextoSecundario;
                texto_MotivoRechazo.Text = "No hay combinaciones en esta pestaña.";
                etiqueta_ResumenHorario.Text = "Seleccioná una combinación";
                control_HorarioSemanal.MostrarHorario(null, "No hay una combinación seleccionada.");
                return;
            }
            // CONSERVAR: mostrar el estado y el motivo que llegaron desde el modelo de datos.
            // Si David cambia su modelo, adaptar los datos antes de llamar a MostrarCombinaciones.
            etiqueta_EstadoCombinacion.Text = combinacion.EsValida ? "Combinación válida" : "Combinación rechazada";
            etiqueta_EstadoCombinacion.ForeColor = combinacion.EsValida ? PaletaVisual.Valida : PaletaVisual.Rechazada;
            texto_MotivoRechazo.Text = combinacion.EsValida ? "No se reportaron reglas incumplidas."
                : string.IsNullOrWhiteSpace(combinacion.MotivoRechazo) ? "No se recibió un motivo de rechazo." : combinacion.MotivoRechazo;
            etiqueta_ResumenHorario.Text = combinacion.ToString();
            ayuda_Controles.SetToolTip(etiqueta_ResumenHorario, etiqueta_ResumenHorario.Text);
            // CONSERVAR: el componente dibuja los bloques ya recibidos, no calcula choques.
            control_HorarioSemanal.MostrarHorario(combinacion.Bloques);
        }

        // TODO [05 - BOTON CARGAR ARCHIVO]: punto de salida de la ruta hacia el controlador externo.
        // No introducir aqui la lectura del JSON, el Adapter ni la ejecucion de otras etapas.
        private void Boton_CargarArchivo_Click(object sender, EventArgs e)
        {
            if (dialogo_SeleccionArchivo.ShowDialog(this) != DialogResult.OK) return;
            Action<string> receptor = ArchivoSeleccionado;
            // TODO [05 - CAMBIAR AQUI SOLO SI ES NECESARIO]: este mensaje es un aviso provisional.
            // Al suscribir CargarArchivo al evento ArchivoSeleccionado, se ejecuta el else automaticamente.
            // El controlador recibe FileName, procesa el archivo y retorna los resultados mediante MostrarCombinaciones.
            if (receptor == null)
                MostrarEstado("Archivo seleccionado: " + dialogo_SeleccionArchivo.FileName + " · Adapter pendiente de conexión.");
            else receptor(dialogo_SeleccionArchivo.FileName);
        }
        // TODO [06 - CAMBIO DE CRITERIO]: punto de salida del criterio hacia el controlador externo.
        // No escribir aqui los algoritmos de ordenamiento ni instanciar las Strategy.
        private void Combo_CriterioOrden_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (actualizandoCriterios) return;
            CriterioOrdenVista criterio = combo_CriterioOrden.SelectedItem as CriterioOrdenVista;
            if (criterio == null) return;
            Action<CriterioOrdenVista> receptor = CriterioSeleccionado;
            // TODO [06 - CAMBIAR AQUI SOLO SI ES NECESARIO]: aviso provisional mientras no exista controlador.
            // Al suscribir OrdenarCombinaciones al evento CriterioSeleccionado, se ejecuta el else automaticamente.
            // El controlador llama a Claudio y devuelve los resultados por MostrarCombinaciones.
            if (receptor == null) MostrarEstado("Criterio elegido: " + criterio.Nombre + " · Strategy pendiente de conexión.");
            else receptor(criterio);
        }
        // CONSERVAR: cambiar entre validas/rechazadas es solo una operacion de presentacion.
        // Si se incorpora otro filtro funcional, notificarlo mediante un evento al controlador externo.
        private void Pestanas_Combinaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (actualizandoCombinaciones) return;
            actualizandoCombinaciones = true;
            try { SeleccionarPrimeraCombinacionDisponible(); }
            finally { actualizandoCombinaciones = false; }
            MostrarSeleccionActual();
        }
        // CONSERVAR: seleccion visual. Ya tenemos la combinacion y sus bloques; no hace falta consultar Prolog.
        private void Lista_Combinaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!actualizandoCombinaciones && ReferenceEquals(sender, ObtenerListaActiva())) MostrarSeleccionActual();
        }

        private static TableLayoutPanel CrearTabla(string nombre, Color fondo, int columnas, int filas)
        {
            return new TableLayoutPanel
            {
                Name = nombre,
                Dock = DockStyle.Fill,
                ColumnCount = columnas,
                RowCount = filas,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                BackColor = fondo,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
        }
        private static Label CrearEtiqueta(string nombre, string texto, float tamano, bool negrita, Color color)
        {
            return new Label
            {
                Name = nombre,
                Text = texto,
                Dock = DockStyle.Fill,
                AutoSize = false,
                Font = new Font("Segoe UI", tamano, negrita ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = color,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(0)
            };
        }
        private ListBox CrearLista(string nombre)
        {
            ListBox lista = new ListBox
            {
                Name = nombre,
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = PaletaVisual.Fondo,
                ForeColor = PaletaVisual.Texto,
                Font = new Font("Segoe UI", 10f),
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 37,
                IntegralHeight = false,
                HorizontalScrollbar = true,
                SelectionMode = SelectionMode.One
            };
            lista.DrawItem += Lista_Combinaciones_DrawItem;
            return lista;
        }
        private static void ActualizarAnchoLista(ListBox lista)
        {
            int ancho = 0;
            foreach (object item in lista.Items)
                ancho = Math.Max(ancho, TextRenderer.MeasureText(item.ToString(), lista.Font).Width + 24);
            lista.HorizontalExtent = ancho;
        }
        private void Lista_Combinaciones_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            ListBox lista = (ListBox)sender;
            bool seleccionada = (e.State & DrawItemState.Selected) != 0;
            using (SolidBrush fondo = new SolidBrush(seleccionada ? PaletaVisual.Seleccion : PaletaVisual.Fondo))
                e.Graphics.FillRectangle(fondo, e.Bounds);
            Rectangle area = new Rectangle(e.Bounds.X + 9, e.Bounds.Y,
                Math.Max(e.Bounds.Width - 9, lista.HorizontalExtent), e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, lista.Items[e.Index].ToString(), e.Font, area, PaletaVisual.Texto,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            if ((e.State & DrawItemState.Focus) != 0) e.DrawFocusRectangle();
        }
        private void Pestanas_Combinaciones_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl pestanas = (TabControl)sender;
            bool seleccionada = pestanas.SelectedIndex == e.Index;
            using (SolidBrush fondo = new SolidBrush(seleccionada ? PaletaVisual.Seleccion : PaletaVisual.SuperficieElevada))
                e.Graphics.FillRectangle(fondo, e.Bounds);
            TextRenderer.DrawText(e.Graphics, pestanas.TabPages[e.Index].Text, pestanas.Font, e.Bounds,
                seleccionada ? PaletaVisual.Texto : PaletaVisual.TextoSecundario,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
        private void Combo_CriterioOrden_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool seleccionado = (e.State & DrawItemState.Selected) != 0;
            using (SolidBrush fondo = new SolidBrush(seleccionado ? PaletaVisual.Seleccion : PaletaVisual.SuperficieElevada))
                e.Graphics.FillRectangle(fondo, e.Bounds);
            Rectangle area = new Rectangle(e.Bounds.X + 5, e.Bounds.Y, Math.Max(1, e.Bounds.Width - 10), e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, combo_CriterioOrden.Items[e.Index].ToString(), e.Font, area, PaletaVisual.Texto,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            if ((e.State & DrawItemState.Focus) != 0) e.DrawFocusRectangle();
        }

        // Datos exclusivamente visuales. No generan combinaciones ni validan reglas.
        // TODO [08 - RETIRAR DEMOSTRACION]: cuando se conecten los datos reales, dejar de llamar a este metodo
        // (ver Form1_Load, TODO 03). Se puede eliminar por completo una vez probada la integracion.
        private void CargarDatosDemostracion()
        {
            BloqueHorarioVista[] horarioA =
            {
                new BloqueHorarioVista("CE1106", "Paradigmas de Programación", "01", DayOfWeek.Monday, new TimeSpan(7, 0, 0), new TimeSpan(9, 0, 0)),
                new BloqueHorarioVista("CE1106", "Paradigmas de Programación", "01", DayOfWeek.Wednesday, new TimeSpan(7, 0, 0), new TimeSpan(9, 0, 0)),
                new BloqueHorarioVista("DEMO02", "Álgebra Lineal", "02", DayOfWeek.Tuesday, new TimeSpan(9, 30, 0), new TimeSpan(11, 0, 0)),
                new BloqueHorarioVista("DEMO02", "Álgebra Lineal", "02", DayOfWeek.Thursday, new TimeSpan(9, 30, 0), new TimeSpan(11, 0, 0)),
                new BloqueHorarioVista("DEMO03", "Física General", "03", DayOfWeek.Friday, new TimeSpan(13, 0, 0), new TimeSpan(15, 0, 0)),
                new BloqueHorarioVista("DEMO04", "Laboratorio de Computadores", "01", DayOfWeek.Monday, new TimeSpan(17, 0, 0), new TimeSpan(18, 30, 0))
            };
            BloqueHorarioVista[] horarioB =
            {
                new BloqueHorarioVista("CE1106", "Paradigmas de Programación", "02", DayOfWeek.Tuesday, new TimeSpan(7, 0, 0), new TimeSpan(9, 0, 0)),
                new BloqueHorarioVista("CE1106", "Paradigmas de Programación", "02", DayOfWeek.Thursday, new TimeSpan(7, 0, 0), new TimeSpan(9, 0, 0)),
                new BloqueHorarioVista("DEMO02", "Álgebra Lineal", "04", DayOfWeek.Friday, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0)),
                new BloqueHorarioVista("DEMO03", "Física General", "02", DayOfWeek.Friday, new TimeSpan(13, 0, 0), new TimeSpan(15, 0, 0))
            };
            MostrarCombinaciones(new[]
            {
                new CombinacionVista("Combinación 001", true, "", horarioA),
                new CombinacionVista("Combinación 002", true, "", horarioB),
                new CombinacionVista("Combinación 003", false, "Ejemplo simulado: se supera el límite permitido de cursos de un área académica.", horarioA),
                new CombinacionVista("Combinación 004", false, "Ejemplo simulado: incompatibilidad entre dos cursos.", horarioB)
            });
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            dialogo_SeleccionArchivo.Dispose();
            ayuda_Controles.Dispose();
            base.OnFormClosed(e);
        }
    }
}
