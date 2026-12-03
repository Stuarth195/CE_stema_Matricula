#if DEBUG
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using CS.Carga;
using CS.Dominio;

namespace CEstema_Matricula_GUI
{
    // Comprueba los adaptadores y el mapeador con archivos de entrada controlados.
    internal static class PruebasCargaReal
    {
        public static void Ejecutar()
        {
            string carpeta = Path.Combine(Path.GetTempPath(), "CEmestre-Carga-" + Guid.NewGuid().ToString("N"));
            string racket = Path.Combine(carpeta, "catalogo_de_salida_racket.json");
            string prolog = Path.Combine(carpeta, "catalogo_de_salida_prolog.json");
            string catalogo = Path.Combine(carpeta, "catalogo_de_salida_C.json");

            const string jsonRacket = @"[
                {""pares"":[{""curso"":{""codigo"":""CE01"",""nombre"":""Curso uno"",""creditos"":3},
                  ""grupo"":{""numero"":2,""bloques"":[{""dia"":""LUN"",""inicio"":""07:00"",""fin"":""09:00""},
                    {""dia"":""MIE"",""inicio"":""10:30"",""fin"":""12:00""}]}}]},
                {""pares"":[{""curso"":{""codigo"":""CE02"",""nombre"":""Curso dos"",""creditos"":4},
                  ""grupo"":{""numero"":3,""bloques"":[{""dia"":""SAB"",""inicio"":""13:00"",""fin"":""15:00""}]}}]}
            ]";
            const string jsonProlog = @"{""combinaciones"": [
                {""id"":1,""cumple"":true,""razon"":""""},
                {""id"":2,""cumple"":false,""razon"":""Limite de area""}],
                ""resumen"":{""validas"":1,""rechazadas"":1,""total_evaluadas"":2}}";
            const string jsonCatalogo = @"{""cursos"":[{""codigo"":""CE01"",""nombre"":""Nombre del catalogo"",
                ""creditos"":5,""puede_matricular"":true}]}";

            try
            {
                Directory.CreateDirectory(carpeta);
                File.WriteAllText(racket, jsonRacket);
                File.WriteAllText(prolog, jsonProlog);

                // Cargar sin catálogo opcional y verificar el resultado de la fusión.
                var datos = ServicioCarga.Cargar(prolog);
                Verificar(datos.Count == 2, "Cantidad de combinaciones");
                Verificar(datos[0].Id == 1 && datos[0].Resultado.EsValida &&
                    !datos[0].Resultado.EstaPendiente, "Identificador y estado válido");
                Verificar(datos[1].Id == 2 && datos[1].Resultado is Rechazada &&
                    datos[1].Resultado.Razon == "Limite de area", "Estado rechazado y razón");

                // Comprobar los datos de presentación, incluyendo los dos formatos de tiempo.
                var vistas = datos.Select(MapeadorVista.Convertir).ToList();
                Verificar(vistas[0].Identificador == "1" && vistas[0].EsValida &&
                    vistas[0].Bloques.Count == 2, "Mapeo de combinación válida");
                var lunes = vistas[0].Bloques[0];
                Verificar(lunes.CodigoCurso == "CE01" && lunes.NombreCurso == "Curso uno" &&
                    lunes.NumeroGrupo == "2" && lunes.Dia == DayOfWeek.Monday &&
                    lunes.HoraInicio == TimeSpan.FromHours(7) && lunes.HoraFin == TimeSpan.FromHours(9),
                    "Código, nombre, grupo, lunes y horas");
                Verificar(vistas[0].Bloques[1].Dia == DayOfWeek.Wednesday &&
                    vistas[0].Bloques[1].HoraInicio == new TimeSpan(10, 30, 0), "Miércoles y minutos");
                Verificar(!vistas[1].EsValida && vistas[1].MotivoRechazo == "Limite de area" &&
                    vistas[1].Bloques.Single().Dia == DayOfWeek.Saturday, "Motivo y sábado");

                // Verificar el enriquecimiento opcional del catálogo.
                File.WriteAllText(catalogo, jsonCatalogo);
                datos = ServicioCarga.Cargar(prolog);
                Verificar(datos[0].Grupos[0].Curso.Nombre == "Nombre del catalogo" &&
                    datos[0].Grupos[0].Curso.Creditos == 5, "Enriquecimiento del catálogo");
                File.Delete(catalogo);

                // Comprobar entradas inválidas y resultados incompletos.
                File.WriteAllText(prolog, "{");
                EsperarError<FormatoInvalidoException>(() => ServicioCarga.Cargar(prolog), "JSON malformado");
                File.WriteAllText(prolog, @"{""combinaciones"":[{""id"":1,""cumple"":true}]}");
                EsperarError<FormatoInvalidoException>(() => ServicioCarga.Cargar(prolog), "Validación incompleta");
                File.WriteAllText(prolog, jsonProlog);
                File.Delete(racket);
                EsperarError<FileNotFoundException>(() => ServicioCarga.Cargar(prolog), "Racket ausente");
                Debug.WriteLine("[OK] TODAS LAS PRUEBAS DE CARGA Y MAPEO APROBADAS.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("[ERROR] PruebasCargaReal: " + ex);
                throw;
            }
            finally
            {
                try { if (Directory.Exists(carpeta)) Directory.Delete(carpeta, true); }
                catch (Exception ex) { Debug.WriteLine("[WARNING] Limpieza: " + ex); }
            }
        }

        private static void Verificar(bool condicion, string descripcion)
        {
            if (!condicion) throw new InvalidOperationException("Prueba fallida: " + descripcion);
            Debug.WriteLine("[OK] PRUEBA CARGA: " + descripcion);
        }

        private static void EsperarError<T>(Action accion, string descripcion) where T : Exception
        {
            try { accion(); }
            catch (T)
            {
                Debug.WriteLine("[OK] PRUEBA CARGA: " + descripcion);
                return;
            }
            throw new InvalidOperationException("No se obtuvo la excepción esperada: " + descripcion);
        }
    }
}
#endif
