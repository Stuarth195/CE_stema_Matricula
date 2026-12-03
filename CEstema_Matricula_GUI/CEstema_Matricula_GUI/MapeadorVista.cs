using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using CS.Dominio;

namespace CEstema_Matricula_GUI
{
    // Convierte objetos del dominio en contratos de presentación.
    public static class MapeadorVista
    {
        // Conserva el identificador, el estado, el motivo y todos los bloques.
        public static CombinacionVista Convertir(Combinacion combinacion)
        {
            try
            {
                if (combinacion == null)
                    throw new ArgumentNullException(nameof(combinacion));
                if (combinacion.Resultado.EstaPendiente)
                    throw new InvalidOperationException("No se puede presentar una combinación pendiente: " + combinacion.Id);

                var bloquesVista = new List<BloqueHorarioVista>();

                // Recorrer todos los grupos y sus bloques horarios.
                foreach (Grupo grupo in combinacion.Grupos)
                {
                    foreach (BloqueHorario bloque in grupo.Bloques)
                    {
                        bloquesVista.Add(new BloqueHorarioVista(
                            grupo.Curso.Codigo,
                            grupo.Curso.Nombre,
                            grupo.Numero.ToString(CultureInfo.InvariantCulture),
                            ConvertirDia(bloque.Dia),
                            bloque.HoraInicio.ToTimeSpan(),
                            bloque.HoraFin.ToTimeSpan()));
                    }
                }

                // Construir el objeto de presentación sin alterar el original.
                var vista = new CombinacionVista(
                    combinacion.Id.ToString(CultureInfo.InvariantCulture),
                    combinacion.Resultado.EsValida,
                    combinacion.Resultado.Razon,
                    bloquesVista);

                // La depuración por combinación se omite para evitar saturar la salida.
                return vista;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] MapeadorVista.Convertir: " + ex);
                throw;
            }
        }

        // Convierte las enumeraciones por significado y no por valor numérico.
        private static DayOfWeek ConvertirDia(DiaSemana dia)
        {
            switch (dia)
            {
                case DiaSemana.Lunes: return DayOfWeek.Monday;
                case DiaSemana.Martes: return DayOfWeek.Tuesday;
                case DiaSemana.Miercoles: return DayOfWeek.Wednesday;
                case DiaSemana.Jueves: return DayOfWeek.Thursday;
                case DiaSemana.Viernes: return DayOfWeek.Friday;
                case DiaSemana.Sabado: return DayOfWeek.Saturday;
                default: throw new ArgumentOutOfRangeException(nameof(dia), dia, "Día no reconocido.");
            }
        }
    }
}
