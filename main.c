#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "Horario.h"
#include "constants.h"
#include "consultant.h"
#include "Filter.h"
#include "Exportar.h"

#ifdef _WIN32
#include <direct.h>
#define CREAR_DIR(d) _mkdir(d)
#else
#include <sys/stat.h>
#define CREAR_DIR(d) mkdir(d, 0755)
#endif

int main(int argc, char *argv[]) {
    if (argc < 3) {
        fprintf(stderr, "Uso: %s <archivo_cursos.csv> <archivo_estudiante.json> [salida.json]\n", argv[0]);
        return 1;
    }

    // 1. Cargar el estudiante desde JSON (incluye carnet, carrera y cursos_aprobados)
    Estudiante mi_estudiante;
    cargar_historial_estudiante(argv[2], &mi_estudiante);
    printf("Historial cargado para el estudiante: %s | Carrera: %s (%d cursos aprobados)\n",
           mi_estudiante.carnet,
           (mi_estudiante.carrera[0] != '\0') ? mi_estudiante.carrera : "(respaldo desde CSV)",
           mi_estudiante.nmaterias);

    // 2. Determinar el nombre del archivo JSON de salida
    char ruta_salida[160];
    if (argc >= 4) {
        snprintf(ruta_salida, sizeof(ruta_salida), "%s", argv[3]);
    } else {
        CREAR_DIR("outputs");
        snprintf(ruta_salida, sizeof(ruta_salida), "outputs/catalogo_de_salida_C.json");
    }

    // Reservar los arreglos en el heap para evitar Stack Overflow en Windows (~3.5 MB)
    Curso *catalogo             = (Curso *)calloc(MAX_CURSOS, sizeof(Curso));
    Curso *cursos_pre_filtrados = (Curso *)calloc(MAX_CURSOS, sizeof(Curso));
    Curso *cursos_finales       = (Curso *)calloc(MAX_CURSOS, sizeof(Curso));
    if (catalogo == NULL || cursos_pre_filtrados == NULL || cursos_finales == NULL) {
        fprintf(stderr, "Error: memoria insuficiente para cargar el catalogo.\n");
        free(catalogo);
        free(cursos_pre_filtrados);
        free(cursos_finales);
        return 1;
    }

    // 3. Cargar el catalogo completo de cursos asignando la carrera del estudiante
    size_t count = 0;
    load_courses_from_csv(argv[1], catalogo, &count, mi_estudiante.carrera);
    detectar_choques_horario(catalogo, (int)count);

    // 4. PASO 1: Filtrar por Requisitos Directos
    int total_pre_filtrados = 0;
    filtrar_por_requisitos(catalogo, (int)count, &mi_estudiante, cursos_pre_filtrados, &total_pre_filtrados);

    // 5. PASO 2: Filtrar la lista resultante por Correquisitos
    int total_finales = 0;
    filtrar_por_correquisitos(cursos_pre_filtrados, total_pre_filtrados, &mi_estudiante, cursos_finales, &total_finales);
    marcar_matriculables(catalogo, (int)count, cursos_finales, total_finales);
    exportar_catalogo_json(ruta_salida, catalogo, (int)count);
    printf("Catalogo exportado a %s (%d cursos, %d matriculables)\n",
           ruta_salida, (int)count, total_finales);

    free(catalogo);
    free(cursos_pre_filtrados);
    free(cursos_finales);

    return 0;
}