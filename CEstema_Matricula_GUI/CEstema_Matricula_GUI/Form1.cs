using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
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

        // Bloquean los eventos durante actualizaciones programáticas.
        private bool actualizandoCombinaciones = true;
        private bool actualizandoCriterios = true;

        // Notifica la ruta del archivo seleccionado.
        public event Action<string> ArchivoSeleccionado;

        // Notifica el criterio de ordenamiento seleccionado.
        public event Action<CriterioOrdenVista> CriterioSeleccionado;

        public Form1()
        {
            InitializeComponent();
            ConstruirInterfaz();
            actualizandoCombinaciones = false;
            actualizandoCriterios = false;
            Load -= Form1_Load;
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Debug.WriteLine("[INFO] Formulario iniciado.");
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
            // Asociar el evento de selección de archivo.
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
            // El selector empieza vacío e inactivo hasta recibir datos reales.
            combo_CriterioOrden.Enabled = false;
            combo_CriterioOrden.DrawItem += Combo_CriterioOrden_DrawItem;
            // Asociar el evento de cambio de criterio.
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
            pestanas_Combinaciones.SelectedIndexChanged += Pestanas_Combinaciones_SelectedIndexChanged;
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
            // Estado visual inicial: sin bloques de cursos.
            control_HorarioSemanal.MostrarHorario(null, "No hay una combinación seleccionada.");
            tabla_Horario.Controls.Add(etiqueta_TituloHorario, 0, 0);
            tabla_Horario.Controls.Add(etiqueta_ResumenHorario, 0, 1);
            tabla_Horario.Controls.Add(control_HorarioSemanal, 0, 2);
            tabla_Contenido.Controls.Add(tabla_Horario, 1, 0);
        }

        // ================================================================
        // ================================================================

        // Actualiza las listas respetando el orden recibido y conserva la selección.
        // Debe ejecutarse en el hilo de interfaz.
        public void MostrarCombinaciones(IEnumerable<CombinacionVista> nuevasCombinaciones)
        {
            try
            {
                // Materializar la colección antes de modificar los controles.
                var entrada = new List<CombinacionVista>();
                if (nuevasCombinaciones != null)
                {
                    foreach (CombinacionVista combinacion in nuevasCombinaciones)
                    {
                        if (combinacion != null)
                            entrada.Add(combinacion);
                    }
                }

                CombinacionVista anterior = ObtenerCombinacionSeleccionada();
                int pestanaAnterior = pestanas_Combinaciones.SelectedIndex;
                bool estadoAnterior = actualizandoCombinaciones;
                actualizandoCombinaciones = true;
                try
                {
                    lista_CombinacionesValidas.BeginUpdate();
                    try
                    {
                        lista_CombinacionesRechazadas.BeginUpdate();
                        try
                        {
                            // Reemplazar los elementos anteriores sin recalcular su estado.
                            lista_CombinacionesValidas.Items.Clear();
                            lista_CombinacionesRechazadas.Items.Clear();
                            foreach (CombinacionVista combinacion in entrada)
                            {
                                ListBox destino = combinacion.EsValida
                                    ? lista_CombinacionesValidas : lista_CombinacionesRechazadas;
                                destino.Items.Add(combinacion);
                            }

                            int validas = lista_CombinacionesValidas.Items.Count;
                            int rechazadas = lista_CombinacionesRechazadas.Items.Count;
                            etiqueta_ResumenCombinaciones.Text =
                                validas + " válidas / " + rechazadas + " rechazadas";
                            ayuda_Controles.SetToolTip(etiqueta_ResumenCombinaciones,
                                etiqueta_ResumenCombinaciones.Text);
                            ActualizarAnchoLista(lista_CombinacionesValidas);
                            ActualizarAnchoLista(lista_CombinacionesRechazadas);
                            ActualizarDisponibilidadOrden();

                            // Buscar la selección anterior por identificador.
                            if (anterior != null)
                            {
                                ListBox destino = anterior.EsValida
                                    ? lista_CombinacionesValidas : lista_CombinacionesRechazadas;
                                for (int i = 0; i < destino.Items.Count; i++)
                                {
                                    CombinacionVista actual = destino.Items[i] as CombinacionVista;
                                    if (actual != null && actual.Identificador == anterior.Identificador)
                                    {
                                        pestanas_Combinaciones.SelectedIndex = anterior.EsValida ? 0 : 1;
                                        destino.SelectedIndex = i;
                                        break;
                                    }
                                }
                            }

                            // Seleccionar la primera combinación disponible si es necesario.
                            if (ObtenerCombinacionSeleccionada() == null)
                            {
                                if (pestanaAnterior == 1 && rechazadas > 0)
                                    pestanas_Combinaciones.SelectedIndex = 1;
                                else if (validas > 0)
                                    pestanas_Combinaciones.SelectedIndex = 0;
                                else if (rechazadas > 0)
                                    pestanas_Combinaciones.SelectedIndex = 1;
                                else
                                    pestanas_Combinaciones.SelectedIndex = 0;

                                SeleccionarPrimeraCombinacionDisponible();
                            }

                            Debug.WriteLine("[INFO] Válidas: " + validas);
                            Debug.WriteLine("[INFO] Rechazadas: " + rechazadas);
                        }
                        finally
                        {
                            lista_CombinacionesRechazadas.EndUpdate();
                        }
                    }
                    finally
                    {
                        lista_CombinacionesValidas.EndUpdate();
                    }
                }
                finally
                {
                    actualizandoCombinaciones = estadoAnterior;
                }

                // Actualizar el detalle después de finalizar los cambios de selección.
                MostrarSeleccionActual();
                MostrarEstado(entrada.Count + " combinaciones disponibles.");
                Debug.WriteLine("[OK] Combinaciones presentadas: " + entrada.Count);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] MostrarCombinaciones: " + ex);
                throw;
            }
        }

        // Carga los criterios sin emitir eventos de cambio de selección.
        public void ConfigurarCriterios(IEnumerable<CriterioOrdenVista> criterios)
        {
            bool estadoAnterior = actualizandoCriterios;
            try
            {
                var entrada = new List<CriterioOrdenVista>();
                if (criterios != null)
                {
                    foreach (CriterioOrdenVista criterio in criterios)
                    {
                        if (criterio != null)
                            entrada.Add(criterio);
                    }
                }

                actualizandoCriterios = true;
                combo_CriterioOrden.BeginUpdate();
                try
                {
                    combo_CriterioOrden.Items.Clear();
                    foreach (CriterioOrdenVista criterio in entrada)
                        combo_CriterioOrden.Items.Add(criterio);

                    combo_CriterioOrden.SelectedIndex = entrada.Count > 0 ? 0 : -1;
                    ActualizarDisponibilidadOrden();
                }
                finally
                {
                    combo_CriterioOrden.EndUpdate();
                }
                Debug.WriteLine("[OK] Criterios cargados: " + entrada.Count);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] ConfigurarCriterios: " + ex);
                throw;
            }
            finally
            {
                actualizandoCriterios = estadoAnterior;
            }
        }

        // Habilita el selector únicamente cuando existen criterios y combinaciones.
        private void ActualizarDisponibilidadOrden()
        {
            combo_CriterioOrden.Enabled = combo_CriterioOrden.Items.Count > 0 &&
                (lista_CombinacionesValidas.Items.Count > 0 || lista_CombinacionesRechazadas.Items.Count > 0);
            Debug.WriteLine("[INFO] Selector habilitado: " + combo_CriterioOrden.Enabled);
        }

        // Selecciona un criterio por identificador sin emitir eventos.
        public void SeleccionarCriterio(string identificador)
        {
            bool estadoAnterior = actualizandoCriterios;
            try
            {
                actualizandoCriterios = true;
                for (int i = 0; i < combo_CriterioOrden.Items.Count; i++)
                {
                    CriterioOrdenVista criterio = combo_CriterioOrden.Items[i] as CriterioOrdenVista;
                    if (criterio != null && criterio.Identificador == identificador)
                    {
                        combo_CriterioOrden.SelectedIndex = i;
                        Debug.WriteLine("[OK] Criterio establecido: " + identificador);
                        return;
                    }
                }
                Debug.WriteLine("[WARNING] Criterio no encontrado: " + identificador);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] SeleccionarCriterio: " + ex);
                throw;
            }
            finally
            {
                actualizandoCriterios = estadoAnterior;
            }
        }

        // Reemplaza los bloques del horario semanal.
        public void MostrarHorario(IEnumerable<BloqueHorarioVista> bloques)
        {
            try
            {
                control_HorarioSemanal.MostrarHorario(bloques);
                Debug.WriteLine("[OK] Horario actualizado.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] MostrarHorario: " + ex);
                throw;
            }
        }

        // Actualiza el texto y el color del estado de la combinación.
        public void MostrarEstadoCombinacion(bool esValida)
        {
            etiqueta_EstadoCombinacion.Text = esValida
                ? "Combinación válida" : "Combinación rechazada";
            etiqueta_EstadoCombinacion.ForeColor = esValida
                ? PaletaVisual.Valida : PaletaVisual.Rechazada;
            Debug.WriteLine("[OK] Estado de combinación: " + esValida);
        }

        // Muestra el motivo de rechazo o la información recibida.
        public void MostrarMotivoRechazo(string motivo)
        {
            texto_MotivoRechazo.Text = motivo ?? "";
            Debug.WriteLine("[OK] Información de combinación actualizada.");
        }

        // Actualiza la barra de estado y su texto de ayuda.
        public void MostrarEstado(string mensaje)
        {
            etiqueta_EstadoAplicacion.Text = mensaje ?? "";
            ayuda_Controles.SetToolTip(etiqueta_EstadoAplicacion, etiqueta_EstadoAplicacion.Text);
            Debug.WriteLine("[INFO] " + mensaje);
        }

        // Presenta un error en la barra de estado y en un cuadro de diálogo.
        public void MostrarError(string mensaje)
        {
            MostrarEstado(mensaje);
            Debug.WriteLine("[ERROR] " + mensaje);
            MessageBox.Show(this, mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Restablece los campos de detalle y elimina los bloques anteriores.
        private void LimpiarDetalleCombinacion()
        {
            etiqueta_EstadoCombinacion.Text = "Sin selección";
            etiqueta_EstadoCombinacion.ForeColor = PaletaVisual.TextoSecundario;
            texto_MotivoRechazo.Text = "No hay una combinación seleccionada.";
            etiqueta_ResumenHorario.Text = "Seleccioná una combinación";
            ayuda_Controles.SetToolTip(etiqueta_ResumenHorario, "");
            control_HorarioSemanal.MostrarHorario(null, "No hay una combinación seleccionada.");
        }

        // Restablece las listas, los criterios y los campos de presentación.
        public void LimpiarInterfaz()
        {
            try
            {
                MostrarCombinaciones(null);
                ConfigurarCriterios(null);
                etiqueta_ResumenCombinaciones.Text = "0 combinaciones";
                ayuda_Controles.SetToolTip(etiqueta_ResumenCombinaciones, etiqueta_ResumenCombinaciones.Text);
                MostrarEstado("Listo para cargar datos.");
                Debug.WriteLine("[OK] Interfaz restablecida.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] LimpiarInterfaz: " + ex);
                throw;
            }
        }

        // Obtiene la lista correspondiente a la pestaña activa.
        private ListBox ObtenerListaActiva()
        {
            return pestanas_Combinaciones.SelectedTab == pestana_CombinacionesRechazadas
                ? lista_CombinacionesRechazadas : lista_CombinacionesValidas;
        }

        // Obtiene el objeto seleccionado de la lista activa.
        private CombinacionVista ObtenerCombinacionSeleccionada()
        {
            return ObtenerListaActiva().SelectedItem as CombinacionVista;
        }

        // Selecciona el primer elemento si no existe una selección.
        private void SeleccionarPrimeraCombinacionDisponible()
        {
            ListBox lista = ObtenerListaActiva();
            if (lista.SelectedIndex < 0 && lista.Items.Count > 0)
                lista.SelectedIndex = 0;
        }

        // Actualiza el estado, el motivo y el horario de la selección actual.
        private void MostrarSeleccionActual()
        {
            try
            {
                CombinacionVista combinacion = ObtenerCombinacionSeleccionada();
                if (combinacion == null)
                {
                    LimpiarDetalleCombinacion();
                    Debug.WriteLine("[INFO] Sin combinación seleccionada.");
                    return;
                }

                MostrarEstadoCombinacion(combinacion.EsValida);
                MostrarMotivoRechazo(combinacion.EsValida
                    ? "No se reportaron reglas incumplidas."
                    : string.IsNullOrWhiteSpace(combinacion.MotivoRechazo)
                        ? "No se recibió un motivo de rechazo." : combinacion.MotivoRechazo);

                etiqueta_ResumenHorario.Text = combinacion.ToString();
                ayuda_Controles.SetToolTip(etiqueta_ResumenHorario, etiqueta_ResumenHorario.Text);
                MostrarHorario(combinacion.Bloques);
                Debug.WriteLine("[OK] Combinación seleccionada: " + combinacion.Identificador);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] MostrarSeleccionActual: " + ex);
                throw;
            }
        }

        // ================================================================
        // EVENTOS DEL USUARIO
        // ================================================================

        // Obtiene la ruta seleccionada y notifica el evento correspondiente.
        private void Boton_CargarArchivo_Click(object sender, EventArgs e)
        {
            try
            {
                if (dialogo_SeleccionArchivo.ShowDialog(this) != DialogResult.OK)
                {
                    Debug.WriteLine("[INFO] Selección de archivo cancelada.");
                    return;
                }

                string rutaArchivo = dialogo_SeleccionArchivo.FileName;
                Debug.WriteLine("[OK] Ruta obtenida: " + rutaArchivo);

                Action<string> receptor = ArchivoSeleccionado;
                if (receptor != null)
                {
                    Debug.WriteLine("[INFO] Enviando ruta al controlador.");
                    receptor.Invoke(rutaArchivo);
                    Debug.WriteLine("[OK] Evento de archivo notificado.");
                }
                else
                {
                    Debug.WriteLine("[WARNING] Controlador no conectado.");
                    MostrarEstado("Controlador no conectado.");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] Boton_CargarArchivo_Click: " + ex);
                MostrarError("Error al seleccionar el archivo: " + ex.Message);
            }
        }

        // Obtiene el criterio seleccionado y notifica su cambio.
        private void Combo_CriterioOrden_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (actualizandoCriterios)
                return;

            try
            {
                CriterioOrdenVista criterio = combo_CriterioOrden.SelectedItem as CriterioOrdenVista;
                if (criterio == null)
                {
                    Debug.WriteLine("[INFO] Ningún criterio seleccionado.");
                    return;
                }

                Debug.WriteLine("[OK] Criterio seleccionado: " + criterio.Nombre);
                Debug.WriteLine("[INFO] Identificador: " + criterio.Identificador);
                Action<CriterioOrdenVista> receptor = CriterioSeleccionado;
                if (receptor != null)
                {
                    receptor.Invoke(criterio);
                    Debug.WriteLine("[OK] Evento de criterio notificado.");
                }
                else
                {
                    Debug.WriteLine("[WARNING] Controlador no conectado.");
                    MostrarEstado("Controlador no conectado.");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] Combo_CriterioOrden_SelectedIndexChanged: " + ex);
                MostrarError("Error al cambiar de criterio: " + ex.Message);
            }
        }

        // Actualiza la selección al cambiar de pestaña.
        private void Pestanas_Combinaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (actualizandoCombinaciones)
                return;

            try
            {
                actualizandoCombinaciones = true;
                SeleccionarPrimeraCombinacionDisponible();
                MostrarSeleccionActual();
                Debug.WriteLine("[OK] Pestaña seleccionada: " + pestanas_Combinaciones.SelectedTab?.Text);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] Pestanas_Combinaciones_SelectedIndexChanged: " + ex);
                MostrarError("Error al cambiar de pestaña: " + ex.Message);
            }
            finally
            {
                actualizandoCombinaciones = false;
            }
        }

        // Actualiza el detalle cuando cambia la selección de la lista activa.
        private void Lista_Combinaciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (actualizandoCombinaciones)
                return;

            try
            {
                if (ReferenceEquals(sender, ObtenerListaActiva()))
                    MostrarSeleccionActual();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] Lista_Combinaciones_SelectedIndexChanged: " + ex);
                MostrarError("Error al seleccionar la combinación: " + ex.Message);
            }
        }

        // ================================================================
        // ================================================================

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
        // Ajusta el ancho del desplazamiento horizontal al contenido.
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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            dialogo_SeleccionArchivo.Dispose();
            ayuda_Controles.Dispose();
            base.OnFormClosed(e);
        }
    }
}
