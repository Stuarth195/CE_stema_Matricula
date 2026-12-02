using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace CEstema_Matricula_GUI
{
    // Superficie de dibujo con desplazamiento nativo en los dos ejes.
    public sealed class HorarioControl : ScrollableControl
    {
        private const int Margen = 12;
        private const int AnchoHoras = 58;
        private const int AltoEncabezado = 42;
        private const int AnchoMinimoDia = 148;
        private const float AltoMinimoHora = 76f;
        private readonly Font fuente_Encabezado = new Font("Segoe UI", 10f, FontStyle.Bold);
        private readonly Font fuente_Horas = new Font("Segoe UI", 9f);
        private readonly Font fuente_Curso = new Font("Segoe UI", 9f);
        private IReadOnlyList<BloqueHorarioVista> bloques = new List<BloqueHorarioVista>().AsReadOnly();
        private readonly List<DayOfWeek> dias = new List<DayOfWeek>();
        private readonly Dictionary<string, Color> coloresCursos = new Dictionary<string, Color>();
        private readonly ToolTip ayuda_Bloques = new ToolTip();
        private int minutoInicio = 420;
        private int minutoFin = 1080;
        private float anchoDia = AnchoMinimoDia;
        private float altoMinuto = AltoMinimoHora / 60f;
        private bool recalculando;
        private BloqueHorarioVista bloqueConAyuda;
        private string mensajeVacio = "Seleccioná una combinación para visualizar su horario.";

        public HorarioControl()
        {
            Name = "control_HorarioSemanal";
            Dock = DockStyle.Fill;
            BackColor = PaletaVisual.Fondo;
            ForeColor = PaletaVisual.Texto;
            AutoScroll = true;
            TabStop = true;
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw, true);
            ayuda_Bloques.AutoPopDelay = 12000;
            ayuda_Bloques.InitialDelay = 350;
            ayuda_Bloques.ReshowDelay = 100;
            ActualizarDiasYHoras();
        }

        public void MostrarHorario(IEnumerable<BloqueHorarioVista> nuevosBloques, string textoVacio = null)
        {
            bloques = (nuevosBloques ?? Enumerable.Empty<BloqueHorarioVista>())
                .Where(bloque => bloque != null).ToList().AsReadOnly();
            mensajeVacio = textoVacio ?? "Esta combinación no contiene bloques horarios.";
            coloresCursos.Clear();
            foreach (string codigo in bloques.Select(bloque => bloque.CodigoCurso).Distinct().OrderBy(codigo => codigo))
                coloresCursos[codigo] = PaletaVisual.Cursos[coloresCursos.Count % PaletaVisual.Cursos.Length];
            ayuda_Bloques.Hide(this);
            bloqueConAyuda = null;
            AutoScrollPosition = Point.Empty;
            ActualizarDiasYHoras();
            RecalcularSuperficie();
        }

        private void ActualizarDiasYHoras()
        {
            dias.Clear();
            dias.AddRange(new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                DayOfWeek.Thursday, DayOfWeek.Friday });
            if (bloques.Any(bloque => bloque.Dia == DayOfWeek.Saturday)) dias.Add(DayOfWeek.Saturday);
            if (bloques.Any(bloque => bloque.Dia == DayOfWeek.Sunday)) dias.Add(DayOfWeek.Sunday);
            minutoInicio = 420;
            minutoFin = 1080;
            foreach (BloqueHorarioVista bloque in bloques)
            {
                minutoInicio = Math.Min(minutoInicio, (int)Math.Floor(bloque.HoraInicio.TotalHours) * 60);
                minutoFin = Math.Max(minutoFin, (int)Math.Ceiling(bloque.HoraFin.TotalHours) * 60);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RecalcularSuperficie();
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            RecalcularSuperficie();
        }

        private void RecalcularSuperficie()
        {
            if (recalculando || !IsHandleCreated || dias.Count == 0 || ClientSize.Width <= 0) return;
            recalculando = true;
            try
            {
                int anchoBase = Math.Max(ClientSize.Width, 1) + (VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0);
                int altoBase = Math.Max(ClientSize.Height, 1) + (HorizontalScroll.Visible ? SystemInformation.HorizontalScrollBarHeight : 0);
                if (bloques.Count == 0)
                {
                    AutoScrollMinSize = Size.Empty;
                    Invalidate();
                    return;
                }
                bool necesitaVertical = false;
                bool necesitaHorizontal = false;
                Size superficie = Size.Empty;
                using (Graphics grafico = CreateGraphics())
                using (StringFormat formato = new StringFormat())
                {
                    // Resolver el espacio consumido por las barras sin provocar un bucle de resize.
                    for (int intento = 0; intento < 4; intento++)
                    {
                        int anchoVisible = anchoBase - (necesitaVertical ? SystemInformation.VerticalScrollBarWidth : 0);
                        int altoVisible = altoBase - (necesitaHorizontal ? SystemInformation.HorizontalScrollBarHeight : 0);
                        anchoDia = Math.Max(AnchoMinimoDia, (float)(anchoVisible - 2 * Margen - AnchoHoras - 1) / dias.Count);
                        altoMinuto = Math.Max(AltoMinimoHora / 60f,
                            (float)(altoVisible - 2 * Margen - AltoEncabezado - 1) / (minutoFin - minutoInicio));
                        // Garantiza espacio para código, nombre y grupo, incluso en bloques cortos.
                        foreach (BloqueHorarioVista bloque in bloques)
                        {
                            float duracion = (float)(bloque.HoraFin - bloque.HoraInicio).TotalMinutes;
                            SizeF texto = grafico.MeasureString(TextoBloque(bloque), fuente_Curso,
                                Math.Max(1, (int)anchoDia - 18), formato);
                            altoMinuto = Math.Max(altoMinuto, (texto.Height + 17f) / duracion);
                        }
                        superficie = new Size((int)Math.Ceiling(2 * Margen + AnchoHoras + anchoDia * dias.Count),
                            (int)Math.Ceiling(2 * Margen + AltoEncabezado + altoMinuto * (minutoFin - minutoInicio)));
                        bool nuevaVertical = superficie.Height > altoVisible;
                        bool nuevaHorizontal = superficie.Width > anchoVisible;
                        if (nuevaVertical == necesitaVertical && nuevaHorizontal == necesitaHorizontal) break;
                        necesitaVertical = nuevaVertical;
                        necesitaHorizontal = nuevaHorizontal;
                    }
                }
                AutoScrollMinSize = superficie;
                Invalidate();
            }
            finally { recalculando = false; }
        }

        private static string TextoBloque(BloqueHorarioVista bloque)
        {
            return bloque.CodigoCurso + "\n" + bloque.NombreCurso + "\nGrupo " + bloque.NumeroGrupo;
        }
        private static string TextoHora(double minutos)
        {
            int valor = (int)minutos;
            return (valor / 60).ToString("00") + ":" + (valor % 60).ToString("00");
        }
        private static string NombreDia(DayOfWeek dia)
        {
            switch (dia)
            {
                case DayOfWeek.Monday: return "Lunes";
                case DayOfWeek.Tuesday: return "Martes";
                case DayOfWeek.Wednesday: return "Miércoles";
                case DayOfWeek.Thursday: return "Jueves";
                case DayOfWeek.Friday: return "Viernes";
                case DayOfWeek.Saturday: return "Sábado";
                default: return "Domingo";
            }
        }
        private RectangleF RectanguloBloque(BloqueHorarioVista bloque)
        {
            return new RectangleF(Margen + AnchoHoras + dias.IndexOf(bloque.Dia) * anchoDia + 4,
                Margen + AltoEncabezado + (float)(bloque.HoraInicio.TotalMinutes - minutoInicio) * altoMinuto + 3,
                anchoDia - 8, Math.Max(1f, (float)(bloque.HoraFin - bloque.HoraInicio).TotalMinutes * altoMinuto - 6));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics grafico = e.Graphics;
            grafico.SmoothingMode = SmoothingMode.AntiAlias;
            grafico.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using (SolidBrush pincelTexto = new SolidBrush(PaletaVisual.Texto))
            using (SolidBrush pincelSecundario = new SolidBrush(PaletaVisual.TextoSecundario))
            using (SolidBrush pincelSuperficie = new SolidBrush(PaletaVisual.Superficie))
            using (SolidBrush pincelElevado = new SolidBrush(PaletaVisual.SuperficieElevada))
            using (Pen lapizBorde = new Pen(PaletaVisual.Borde))
            using (StringFormat centrado = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                if (bloques.Count == 0)
                {
                    grafico.DrawString(mensajeVacio, fuente_Encabezado, pincelSecundario,
                        new RectangleF(Margen, Margen, Math.Max(1, ClientSize.Width - Margen * 2),
                            Math.Max(1, ClientSize.Height - Margen * 2)), centrado);
                    return;
                }
                grafico.TranslateTransform(AutoScrollPosition.X, AutoScrollPosition.Y);
                float izquierda = Margen + AnchoHoras;
                float arriba = Margen + AltoEncabezado;
                float derecha = izquierda + dias.Count * anchoDia;
                float abajo = arriba + (minutoFin - minutoInicio) * altoMinuto;
                grafico.FillRectangle(pincelSuperficie, Margen, Margen, derecha - Margen, abajo - Margen);
                grafico.FillRectangle(pincelElevado, Margen, Margen, derecha - Margen, AltoEncabezado);
                grafico.DrawString("Hora", fuente_Encabezado, pincelTexto,
                    new RectangleF(Margen, Margen, AnchoHoras, AltoEncabezado), centrado);
                for (int indice = 0; indice < dias.Count; indice++)
                {
                    float x = izquierda + indice * anchoDia;
                    grafico.DrawString(NombreDia(dias[indice]), fuente_Encabezado, pincelTexto,
                        new RectangleF(x, Margen, anchoDia, AltoEncabezado), centrado);
                    grafico.DrawLine(lapizBorde, x, Margen, x, abajo);
                }
                grafico.DrawLine(lapizBorde, derecha, Margen, derecha, abajo);
                for (int minuto = minutoInicio; minuto <= minutoFin; minuto += 60)
                {
                    float y = arriba + (minuto - minutoInicio) * altoMinuto;
                    grafico.DrawLine(lapizBorde, Margen, y, derecha, y);
                    // Última marca dentro de la superficie, no debajo del scroll.
                    float yEtiqueta = minuto == minutoFin ? y - 18 : y + 4;
                    grafico.DrawString(TextoHora(minuto), fuente_Horas, pincelSecundario, Margen + 6, yEtiqueta);
                }
                foreach (BloqueHorarioVista bloque in bloques)
                {
                    RectangleF rectangulo = RectanguloBloque(bloque);
                    using (SolidBrush pincelCurso = new SolidBrush(coloresCursos[bloque.CodigoCurso]))
                    using (SolidBrush pincelCursoTexto = new SolidBrush(PaletaVisual.TextoSobreAcento))
                    using (GraphicsPath forma = CrearRectanguloRedondeado(rectangulo, 7))
                    {
                        grafico.FillPath(pincelCurso, forma);
                        grafico.DrawString(TextoBloque(bloque), fuente_Curso, pincelCursoTexto,
                            new RectangleF(rectangulo.X + 5, rectangulo.Y + 5,
                                Math.Max(1, rectangulo.Width - 10), Math.Max(1, rectangulo.Height - 10)));
                    }
                }
            }
        }

        private static GraphicsPath CrearRectanguloRedondeado(RectangleF rectangulo, float radio)
        {
            GraphicsPath forma = new GraphicsPath();
            float diametro = Math.Min(radio * 2, Math.Min(rectangulo.Width, rectangulo.Height));
            forma.AddArc(rectangulo.X, rectangulo.Y, diametro, diametro, 180, 90);
            forma.AddArc(rectangulo.Right - diametro, rectangulo.Y, diametro, diametro, 270, 90);
            forma.AddArc(rectangulo.Right - diametro, rectangulo.Bottom - diametro, diametro, diametro, 0, 90);
            forma.AddArc(rectangulo.X, rectangulo.Bottom - diametro, diametro, diametro, 90, 90);
            forma.CloseFigure();
            return forma;
        }
        protected override void OnScroll(ScrollEventArgs e)
        {
            base.OnScroll(e);
            ayuda_Bloques.Hide(this);
            bloqueConAyuda = null;
            Invalidate();
        }
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Invalidate();
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus();
            base.OnMouseDown(e);
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            PointF posicion = new PointF(e.X - AutoScrollPosition.X, e.Y - AutoScrollPosition.Y);
            BloqueHorarioVista bloque = bloques.LastOrDefault(item => RectanguloBloque(item).Contains(posicion));
            if (ReferenceEquals(bloque, bloqueConAyuda)) return;
            bloqueConAyuda = bloque;
            ayuda_Bloques.Hide(this);
            if (bloque != null)
                ayuda_Bloques.SetToolTip(this, TextoBloque(bloque) + "\n" + NombreDia(bloque.Dia) + " · " +
                    TextoHora(bloque.HoraInicio.TotalMinutes) + " – " + TextoHora(bloque.HoraFin.TotalMinutes));
            else ayuda_Bloques.SetToolTip(this, null);
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            bloqueConAyuda = null;
            ayuda_Bloques.Hide(this);
            ayuda_Bloques.SetToolTip(this, null);
            base.OnMouseLeave(e);
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                fuente_Encabezado.Dispose(); fuente_Horas.Dispose(); fuente_Curso.Dispose(); ayuda_Bloques.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
