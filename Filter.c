#include <ctype.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include "constants.h"
#include "consultant.h"
#include "Filter.h"

// Extrae el carne desde el nombre del archivo como respaldo si el JSON no lo trae
static void extraer_carnet_de_ruta(const char *ruta, char *carnet_out, size_t tam_out) {
    const char *ultimo_slash = strrchr(ruta, '\\');
    const char *ultimo_slash2 = strrchr(ruta, '/');
    if (ultimo_slash2 != NULL && (ultimo_slash == NULL || ultimo_slash2 > ultimo_slash)) {
        ultimo_slash = ultimo_slash2;
    }

    const char *nombre_archivo = (ultimo_slash != NULL) ? ultimo_slash + 1 : ruta;

    strncpy(carnet_out, nombre_archivo, tam_out - 1);
    carnet_out[tam_out - 1] = '\0';

    char *punto = strrchr(carnet_out, '.');
    if (punto != NULL) {
        *punto = '\0';
    }
}

// Lee el contenido completo de un archivo a un buffer dinamico terminado en '\0'
static char *leer_archivo_completo(const char *ruta) {
    FILE *archivo = fopen(ruta, "rb");
    if (archivo == NULL) {
        perror("No se pudo abrir el archivo JSON del estudiante");
        return NULL;
    }

    if (fseek(archivo, 0, SEEK_END) != 0) {
        fclose(archivo);
        return NULL;
    }

    long tam = ftell(archivo);
    if (tam < 0) {
        fclose(archivo);
        return NULL;
    }
    rewind(archivo);

    char *buffer = (char *)malloc((size_t)tam + 1);
    if (buffer == NULL) {
        fprintf(stderr, "Error: memoria insuficiente al leer %s\n", ruta);
        fclose(archivo);
        return NULL;
    }

    size_t leidos = fread(buffer, 1, (size_t)tam, archivo);
    buffer[leidos] = '\0';
    fclose(archivo);
    return buffer;
}

static const char *saltar_espacios(const char *p) {
    while (*p != '\0' && isspace((unsigned char)*p)) {
        p++;
    }
    return p;
}

// Lee un string JSON que comienza en '"' y avanza el puntero despues de la comilla de cierre
static const char *leer_json_string(const char *p, char *dest, size_t dest_size) {
    if (*p != '"') {
        return NULL;
    }
    p++; // saltar comilla inicial

    size_t i = 0;
    while (*p != '\0' && *p != '"') {
        if (*p == '\\' && p[1] != '\0') {
            p++;
            char c = *p;
            if (c == 'n') c = '\n';
            else if (c == 't') c = '\t';
            else if (c == 'r') c = '\r';
            if (dest != NULL && dest_size > 0 && i < dest_size - 1) {
                dest[i++] = c;
            }
        } else {
            if (dest != NULL && dest_size > 0 && i < dest_size - 1) {
                dest[i++] = *p;
            }
        }
        p++;
    }

    if (dest != NULL && dest_size > 0) {
        dest[i] = '\0';
    }

    if (*p != '"') {
        return NULL;
    }
    return p + 1; // saltar comilla final
}

// Busca una clave en el nivel raiz (profundidad 1) de un objeto JSON y retorna un puntero al valor
static const char *buscar_valor_clave_raiz(const char *json, const char *clave_objetivo) {
    const char *p = json;
    int depth_obj = 0;
    int depth_arr = 0;

    // Saltar BOM UTF-8 si existe
    if ((unsigned char)p[0] == 0xEF &&
        (unsigned char)p[1] == 0xBB &&
        (unsigned char)p[2] == 0xBF) {
        p += 3;
    }

    while (*p != '\0') {
        p = saltar_espacios(p);
        if (*p == '\0') break;

        if (*p == '{') {
            depth_obj++;
            p++;
        } else if (*p == '}') {
            depth_obj--;
            p++;
        } else if (*p == '[') {
            depth_arr++;
            p++;
        } else if (*p == ']') {
            depth_arr--;
            p++;
        } else if (*p == '"') {
            char token[64];
            const char *despues = leer_json_string(p, token, sizeof(token));
            if (despues == NULL) {
                return NULL;
            }
            const char *sig = saltar_espacios(despues);
            if (depth_obj == 1 && depth_arr == 0 && *sig == ':') {
                if (strcmp(token, clave_objetivo) == 0) {
                    return saltar_espacios(sig + 1);
                }
            }
            p = despues;
        } else {
            p++;
        }
    }

    return NULL;
}

// Carga el expediente del estudiante desde el archivo JSON unificado
void cargar_historial_estudiante(const char *ruta_archivo_json, Estudiante *est) {
    memset(est, 0, sizeof(*est));
    extraer_carnet_de_ruta(ruta_archivo_json, est->carnet, sizeof(est->carnet));

    char *contenido = leer_archivo_completo(ruta_archivo_json);
    if (contenido == NULL) {
        return;
    }

    // 1. Leer "carnet" si viene en el JSON
    const char *val_carnet = buscar_valor_clave_raiz(contenido, "carnet");
    if (val_carnet != NULL && *val_carnet == '"') {
        char carnet_tmp[16];
        if (leer_json_string(val_carnet, carnet_tmp, sizeof(carnet_tmp)) != NULL &&
            carnet_tmp[0] != '\0') {
            strncpy(est->carnet, carnet_tmp, sizeof(est->carnet) - 1);
            est->carnet[sizeof(est->carnet) - 1] = '\0';
        }
    }

    // 2. Leer "nombre" (opcional)
    const char *val_nombre = buscar_valor_clave_raiz(contenido, "nombre");
    if (val_nombre != NULL && *val_nombre == '"') {
        leer_json_string(val_nombre, est->nombre, sizeof(est->nombre));
    }

    // 3. Leer "carrera" que matricula el estudiante
    const char *val_carrera = buscar_valor_clave_raiz(contenido, "carrera");
    if (val_carrera != NULL && *val_carrera == '"') {
        leer_json_string(val_carrera, est->carrera, sizeof(est->carrera));
    }

    // 4. Leer arreglo "cursos_aprobados": ["CE1101", "MA1102", ...]
    const char *val_aprobados = buscar_valor_clave_raiz(contenido, "cursos_aprobados");
    if (val_aprobados != NULL && *val_aprobados == '[') {
        const char *p = val_aprobados + 1;
        while (*p != '\0') {
            p = saltar_espacios(p);
            if (*p == ']') {
                break;
            }
            if (*p == ',') {
                p++;
                continue;
            }
            if (*p == '"') {
                char codigo[16];
                const char *despues = leer_json_string(p, codigo, sizeof(codigo));
                if (despues == NULL) {
                    break;
                }
                if (codigo[0] != '\0' && est->nmaterias < MAX_MATERIAS_APROBADAS) {
                    strncpy(est->materias[est->nmaterias], codigo,
                            sizeof(est->materias[est->nmaterias]) - 1);
                    est->materias[est->nmaterias][sizeof(est->materias[est->nmaterias]) - 1] = '\0';
                    est->nmaterias++;
                }
                p = despues;
            } else {
                // Elemento inesperado dentro del arreglo: avanzar hasta ',' o ']'
                while (*p != '\0' && *p != ',' && *p != ']') {
                    p++;
                }
            }
        }
    }

    free(contenido);
}

void imprimir_estudiante(const Estudiante *est) {
    printf("Carnet: %s\n", est->carnet);
    if (est->nombre[0] != '\0') {
        printf("Nombre: %s\n", est->nombre);
    }
    if (est->carrera[0] != '\0') {
        printf("Carrera: %s\n", est->carrera);
    }
    printf("Cursos aprobados (%d):", est->nmaterias);
    for (int i = 0; i < est->nmaterias; i++) {
        printf(" %s", est->materias[i]);
    }
    printf("\n");
}

int estudiante_aprobo_materia(const Estudiante *est, const char *codigo_materia) {
    for (int i = 0; i < est->nmaterias; i++) {
        if (strcmp(est->materias[i], codigo_materia) == 0) {
            return 1;
        }
    }
    return 0;
}

void filtrar_por_requisitos(const Curso *catalogo_completo, int total_cursos,
                            const Estudiante *est, Curso *cursos_filtrados,
                            int *total_filtrados) {
    *total_filtrados = 0;

    for (int i = 0; i < total_cursos; i++) {
        if (estudiante_aprobo_materia(est, catalogo_completo[i].codigo) == 1) {
            continue;
        }

        int cumple_todos = 1;

        for (int j = 0; j < catalogo_completo[i].nrequisitos; j++) {
            if (estudiante_aprobo_materia(est, catalogo_completo[i].requisito[j]) == 0) {
                cumple_todos = 0;
                break;
            }
        }

        if (cumple_todos == 1) {
            cursos_filtrados[*total_filtrados] = catalogo_completo[i];
            (*total_filtrados)++;
        }
    }
}

void filtrar_por_correquisitos(const Curso *cursos_pre_filtrados, int total_pre_filtrados,
                               const Estudiante *est, Curso *cursos_finales,
                               int *total_finales) {
    *total_finales = 0;

    for (int i = 0; i < total_pre_filtrados; i++) {
        const char *correq = cursos_pre_filtrados[i].correquisito;

        // 1. Si la materia NO tiene correquisito, pasa automaticamente.
        if (correq[0] == '\0' || strcmp(correq, "0") == 0 || strcmp(correq, "Null") == 0) {
            cursos_finales[*total_finales] = cursos_pre_filtrados[i];
            (*total_finales)++;
            continue;
        }

        // 2. Si TIENE correquisito, verificar si ya lo aprobo o si esta en la lista filtrada
        int cumple_correq = 0;

        if (estudiante_aprobo_materia(est, correq) == 1) {
            cumple_correq = 1;
        } else {
            for (int j = 0; j < total_pre_filtrados; j++) {
                if (strcmp(cursos_pre_filtrados[j].codigo, correq) == 0) {
                    cumple_correq = 1;
                    break;
                }
            }
        }

        if (cumple_correq == 1) {
            cursos_finales[*total_finales] = cursos_pre_filtrados[i];
            (*total_finales)++;
        }
    }
}
