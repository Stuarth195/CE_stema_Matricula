#ifndef FILTER_H
#define FILTER_H
#include "consultant.h"

#define MAX_MATERIAS_APROBADAS 128

typedef struct {
    char carnet[16];
    char nombre[128];
    char carrera[64];
    char materias[MAX_MATERIAS_APROBADAS][16];
    int  nmaterias;
} Estudiante;

// Prototipos de funciones
void cargar_historial_estudiante(const char *ruta_archivo_json, Estudiante *est);
int estudiante_aprobo_materia(const Estudiante *est, const char *codigo_materia);
void filtrar_por_requisitos(const Curso *catalogo_completo, int total_cursos,
                            const Estudiante *est, Curso *cursos_filtrados,
                            int *total_filtrados);
void imprimir_estudiante(const Estudiante *est);
void filtrar_por_correquisitos(const Curso *cursos_pre_filtrados, int total_pre_filtrados,
                               const Estudiante *est,
                               Curso *cursos_finales, int *total_finales);

#endif
