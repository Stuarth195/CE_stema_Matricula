using System;
using System.Collections.Generic;
using System.Linq;

namespace CEstema_Matricula_GUI
{
    // Contratos temporales de presentación. No reemplazan el modelo de David.
    public sealed class BloqueHorarioVista
    {
        public string CodigoCurso { get; private set; }
        public string NombreCurso { get; private set; }
        public string NumeroGrupo { get; private set; }
        public DayOfWeek Dia { get; private set; }
        public TimeSpan HoraInicio { get; private set; }
        public TimeSpan HoraFin { get; private set; }

        public BloqueHorarioVista(string codigoCurso, string nombreCurso, string numeroGrupo,
            DayOfWeek dia, TimeSpan horaInicio, TimeSpan horaFin)
        {
            // Solo se comprueba que el dato pueda dibujarse, no reglas académicas.
            if (!Enum.IsDefined(typeof(DayOfWeek), dia))
                throw new ArgumentOutOfRangeException("dia");
            if (horaInicio < TimeSpan.Zero || horaFin > TimeSpan.FromDays(1) || horaFin <= horaInicio)
                throw new ArgumentException("El intervalo del bloque no es representable.");
            CodigoCurso = codigoCurso ?? "";
            NombreCurso = nombreCurso ?? "";
            NumeroGrupo = numeroGrupo ?? "";
            Dia = dia;
            HoraInicio = horaInicio;
            HoraFin = horaFin;
        }
    }

    public sealed class CombinacionVista
    {
        public string Identificador { get; private set; }
        public bool EsValida { get; private set; }
        public string MotivoRechazo { get; private set; }
        public IReadOnlyList<BloqueHorarioVista> Bloques { get; private set; }
        public int CantidadCursos
        {
            get { return Bloques.Select(bloque => bloque.CodigoCurso).Distinct().Count(); }
        }

        public CombinacionVista(string identificador, bool esValida, string motivoRechazo,
            IEnumerable<BloqueHorarioVista> bloques)
        {
            if (string.IsNullOrWhiteSpace(identificador))
                throw new ArgumentException("Se requiere un identificador.", "identificador");
            Identificador = identificador;
            EsValida = esValida;
            MotivoRechazo = motivoRechazo ?? "";
            Bloques = (bloques ?? Enumerable.Empty<BloqueHorarioVista>())
                .Where(bloque => bloque != null).ToList().AsReadOnly();
        }

        public override string ToString()
        {
            return Identificador + "  ·  " + CantidadCursos + (CantidadCursos == 1 ? " curso" : " cursos");
        }
    }

    public sealed class CriterioOrdenVista
    {
        public string Identificador { get; private set; }
        public string Nombre { get; private set; }
        public CriterioOrdenVista(string identificador, string nombre)
        {
            Identificador = identificador;
            Nombre = nombre;
        }
        public override string ToString() { return Nombre; }
    }
}
