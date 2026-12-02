#include <ctype.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "Horario.h"
#include "constants.h"
#include "consultant.h"
#include "Filter.h"
#include "Exportar.h"

// Normaliza un texto UTF-8 (tildes/espacios) para construir un nombre de archivo seguro
static void sanitizar_para_archivo(const char *src, char *dest, size_t dest_size) {
    size_t j = 0;
    const unsigned char *p = (const unsigned char *)src;

    while (*p != '\0' && j < dest_size - 1) {
        if (*p == 0xC3 && p[1] != '\0') {
            unsigned char next = p[1];
            char rep = 0;
            if (next == 0xA1 || next == 0x81) rep = (next == 0x81) ? 'A' : 'a';
            else if (next == 0xA9 || next == 0x89) rep = (next == 0x89) ? 'E' : 'e';
            else if (next == 0xAD || next == 0x8D) rep = (next == 0x8D) ? 'I' : 'i';
            else if (next == 0xB3 || next == 0x93) rep = (next == 0x93) ? 'O' : 'o';
            else if (next == 0xBA || next == 0x9A) rep = (next == 0x9A) ? 'U' : 'u';
            else if (next == 0xB1 || next == 0x91) rep = (next == 0x91) ? 'N' : 'n';
            if (rep != 0) {
                dest[j++] = rep;
            }
            p += 2;
        } else if (isalnum(*p) || *p == '_' || *p == '-') {
            dest[j++] = (char)*p;
            p++;
        } else if (isspace(*p)) {
            if (j > 0 && dest[j - 1] != '_') {
                dest[j++] = '_';
            }
            p++;
        } else {
            p++;
        }
    }

    while (j > 0 && dest[j - 1] == '_') {
        j--;
    }
    dest[j] = '\0';
}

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

    // 2. Determinar el nombre del archivo JSON de salida basado en la carrera (o argumento 3)
    char ruta_salida[160];
    if (argc >= 4) {
        snprintf(ruta_salida, sizeof(ruta_salida), "%s", argv[3]);
    } else if (mi_estudiante.carrera[0] != '\0') {
        char carrera_limpia[64];
        sanitizar_para_archivo(mi_estudiante.carrera, carrera_limpia, sizeof(carrera_limpia));
        if (carrera_limpia[0] != '\0') {
            snprintf(ruta_salida, sizeof(ruta_salida), "catalogo_salida_%s.json", carrera_limpia);
        } else {
            snprintf(ruta_salida, sizeof(ruta_salida), "catalogo_salida.json");
        }
    } else {
        snprintf(ruta_salida, sizeof(ruta_salida), "catalogo_salida.json");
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