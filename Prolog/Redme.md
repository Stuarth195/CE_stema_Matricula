# CEmestre — Etapa 3: Paradigma lógico (Prolog)

## 1. Arquitectura del proyecto

La etapa 3 evalúa las combinaciones de horarios generadas por Racket mediante **cuatro reglas de política académica**: balance entre carreras, límite de cursos por área, incompatibilidad entre cursos y dispersión máxima entre bloques (semestres). Para cada combinación se determina si cumple todas las reglas y, en caso contrario, se identifica la primera regla incumplida. No se generan nuevas combinaciones ni se recalculan las validaciones de las etapas anteriores (requisitos, correquisitos ni choques de horario).

```mermaid
flowchart TD
    A[outputs/catalogo_de_salida_racket.json] --> C[Entrada.pl]
    B[Politica.pl] --> C
    C --> D[Main.pl]
    D --> E[Evaluador.pl]
    E --> F{Balance entre carreras}
    F -->|Cumple| G{Límite por área}
    G -->|Cumple| H{Sin incompatibilidades}
    H -->|Cumple| K{Dispersión de bloques}
    K -->|Cumple| I[true: ninguna]
    F -->|Incumple| J[false: balance_carreras]
    G -->|Incumple| L[false: limite_area]
    H -->|Incumple| M[false: incompatibilidad]
    K -->|Incumple| N[false: dispersion_bloques]
    I --> O[Construcción de reporte y métricas]
    J --> O
    L --> O
    M --> O
    N --> O
    O --> P[Exportador_JSON.pl]
    P --> Q[outputs/catalogo_de_salida_prolog.json]
```

### Estructura de los módulos implementados

```text
Prolog/
├── Motor_Logico/
│   ├── balance_Carrera.pl
│   ├── Limite_Area.pl
│   ├── Incompatibilidades.pl
│   ├── Dispersion_Bloques.pl
│   ├── Evaluador.pl
│   └── Pruebas.pl
├── Entrada.pl
├── Politica.pl
├── Exportador_JSON.pl
├── Main.pl
└── README.md
```

| Archivo | Función |
| --- | --- |
| `balance_Carrera.pl` | Comprueba la proporción máxima de créditos permitida por carrera. |
| `Limite_Area.pl` | Comprueba la cantidad máxima de cursos permitida por área académica. |
| `Incompatibilidades.pl` | Detecta pares de cursos incompatibles de forma simétrica. |
| `Dispersion_Bloques.pl` | Verifica que la diferencia entre el bloque más alto y el más bajo de la combinación no supere el máximo permitido. |
| `Evaluador.pl` | Coordina las cuatro reglas en orden de prioridad y determina la primera razón de rechazo. |
| `Pruebas.pl` | Contiene pruebas unitarias (PLUnit), de integración del motor y ejemplos de serialización JSON. |
| `Entrada.pl` | Carga el archivo JSON generado por Racket y los hechos de `Politica.pl` hacia el formato interno del motor. |
| `Politica.pl` | Define los hechos parametrizables de política académica para CE e IC. |
| `Exportador_JSON.pl` | Serializa el reporte final (resumen y combinaciones evaluadas) en formato JSON UTF-8 legible. |
| `Main.pl` | Punto de entrada CLI: carga datos, ejecuta la evaluación, calcula métricas y exporta el resultado a `outputs/`. |

---

## 2. Representación de datos

### 2.1. Combinaciones y cursos

Cada combinación se almacena mediante el hecho dinámico `combinacion/2`, cuyo segundo argumento es una lista de términos compuestos `curso/6`:

```prolog
combinacion(Id, Cursos).
% Cada elemento de Cursos:
% curso(Codigo, Grupo, Creditos, Carrera, Area, Bloque)
```

Ejemplo real cargado desde el JSON de Racket:

```prolog
combinacion(1, [
    curso('CE1108', 1, 4, 'Ingeniería en Computadores', computacion, 6),
    curso('CE1109', 1, 4, 'Ingeniería en Computadores', electronica, 6),
    curso('CE4301', 1, 4, 'Ingeniería en Computadores', electronica, 6),
    curso('PI5516', 2, 3, 'Ingeniería en Computadores', gestion, 5)
]).
```

Se eligieron listas de términos compuestos porque mantienen agrupados los atributos de cada curso y permiten recorrerlos mediante unificación, recursividad y backtracking sin estado mutable intermedio. Los códigos, carreras y áreas se representan como átomos; los grupos, créditos y bloques como enteros no negativos.

### 2.2. Políticas académicas (`Politica.pl`)

Las políticas se declaran como hechos independientes del motor lógico en `Prolog/Politica.pl`:

```prolog
max_porcentaje('Ingeniería en Computadores', 100).
max_porcentaje('Ingeniería en Computación', 100).
max_cursos_area(2).

% Incompatibilidades CE
incompatibles('CE1109', 'CE1110').
incompatibles('CE4303', 'CE1112').
incompatibles('CE1113', 'CE5301').

% Incompatibilidades IC
incompatibles('IC3002', 'IC5821').
incompatibles('IC6600', 'IC8071').
incompatibles('IC7602', 'IC7841').

% Dispersión máxima entre bloques (semestres)
max_dispersion_bloques(4).
```

`obtener_politicas/1` recopila los hechos cargados en el módulo auxiliar `politica_datos` mediante `findall/3` y los entrega como una lista a `Evaluador.pl`. Esto permite modificar cualquier umbral o par incompatible sin alterar el código de las reglas.

### 2.3. Importación de los datos de Racket (`Entrada.pl`)

`Entrada.pl` expone `cargar_datos/2`, `cargar_combinaciones/1`, `cargar_politicas/1`, `combinacion/2` y `obtener_politicas/1`:

1. **Lectura del JSON de Racket:** `cargar_combinaciones/1` lee `../outputs/catalogo_de_salida_racket.json` usando `library(http/json)` (`json_read_dict/3` con `[value_string_as(atom)]`). Cada objeto de la lista raíz contiene la clave `pares`, cuyos elementos `{curso: {...}, grupo: {...}}` se transforman mediante `maplist/3` (`library(apply)`) en términos `curso(Codigo, Grupo, Creditos, Carrera, Area, Bloque)` y se registran con un identificador secuencial (`1, 2, ...`).
2. **Carga de políticas:** `cargar_politicas/1` limpia definiciones previas en `politica_datos` con `abolish/1` y consulta el archivo de políticas indicado (`Politica.pl`), exponiendo todos los hechos mediante `obtener_politicas/1`.

---

## 3. Reglas y decisiones de diseño

### 3.1. Balance entre carreras (`balance_Carrera.pl`)

`creditos_totales/2` suma los créditos de la combinación. `carreras_presentes/2` obtiene las carreras sin duplicados mediante `findall/3` y `sort/2`. `creditos_carrera/3` enumera las carreras y suma sus créditos correspondientes.

`cumple_balance/2` utiliza `forall/2` para verificar que todas las carreras presentes tengan una política y satisfagan:

$$\text{CreditosCarrera} \times 100 \le \text{CreditosTotales} \times \text{PorcentajeMaximo}$$

La multiplicación cruzada evita la división y errores de redondeo. El límite es inclusivo. En `Politica.pl` se configura en `100` para permitir horarios de una sola carrera, pero puede reducirse (por ejemplo, a `75` u `80`) para exigir balance en escenarios interdisciplinarios.

### 3.2. Límite de cursos por área (`Limite_Area.pl`)

`areas_presentes/2` identifica las áreas sin duplicados. `cursos_por_area/3` reúne los cursos de cada área y utiliza `length/2` para contarlos. `cumple_limite_area/2` verifica con `forall/2` que ninguna cantidad supere `max_cursos_area/1` (configurado en `2`). Se cuentan cursos, no créditos.

### 3.3. Incompatibilidades entre cursos (`Incompatibilidades.pl`)

`cursos_incompatibles/3` consulta el par en ambos sentidos, por lo que basta declarar cada par una sola vez en `Politica.pl`. `existe_incompatibilidad/2` recorre recursivamente la lista de cursos `curso/6` comparando cada elemento únicamente con los restantes. `cumple_incompatibilidades/2` utiliza negación por falla (`\+`) para confirmar la ausencia de pares conflictivos.

### 3.4. Dispersión máxima entre bloques (`Dispersion_Bloques.pl`)

Como regla adicional de progresión académica flexible ($n - 4$), `cumple_dispersion_bloques/2` extrae la lista de bloques de la combinación mediante `bloques_presentes/2`, obtiene el mínimo y el máximo con `min_list/2` y `max_list/2`, y verifica:

$$\text{MaxBloque} - \text{MinBloque} \le \text{MaxDispersion}$$

Con `max_dispersion_bloques(4)` en `Politica.pl`, se permite combinar cursos con hasta cuatro semestres de diferencia (por ejemplo, llevar un curso rezagado de bloque 2 junto con cursos de bloque 6), rechazando combinaciones con rezago excesivo (como mezclar bloque 2 con bloque 7 u 8). Además, al depender únicamente de los bloques presentes en la combinación, la política se mantiene completamente independiente del historial individual de cada estudiante.

### 3.5. Primera razón de rechazo (`Evaluador.pl`)

El orden de evaluación sigue una prioridad fija y reproducible:

1. `balance_carreras`
2. `limite_area`
3. `incompatibilidad`
4. `dispersion_bloques`

Cada cláusula de `resultado/4` comprueba por negación por falla si una regla incumple y utiliza el corte (`!`) para detener el backtracking en la primera causa detectada. `evaluar_combinacion/4` calcula primero el veredicto en variables internas y luego unifica con los argumentos de salida para evitar que argumentos preinstanciados salten reglas.

| Veredicto | Razón |
| --- | --- |
| `true` | `ninguna` |
| `false` | `balance_carreras` |
| `false` | `limite_area` |
| `false` | `incompatibilidad` |
| `false` | `dispersion_bloques` |

### 3.6. Asignación de áreas y extensión a ocho semestres

Ambos planes de estudio —**Ingeniería en Computadores (CE)** e **Ingeniería en Computación (IC)**— fueron extendidos a los **8 semestres** en los archivos CSV de entrada (`Data/horarios_estudiante_CE_1_8_areas.csv` y `Data/horarios_estudiante_IC_1_8_areas.csv`), incorporando la columna `area` y propagándola desde C (`Exportar.c`) hacia Racket (`Estructuras.rkt`, `Importar.rkt`, `Output.rkt`) hasta Prolog (`Entrada.pl`).

Criterio de clasificación por área académica:
* **`computacion`**: programación, algoritmos, bases de datos, sistemas operativos, compiladores, redes y proyectos de software (ej. `CE1108`, `CE4303`, `IC3002`, `IC6600`, `IC7841`).
* **`electronica`**: circuitos, señales mixtas, arquitectura y sistemas empotrados (ej. `EL2113`, `CE1109`, `CE1110`, `CE4301`, `CE1112`, `CE1113`).
* **`matematica`**: cálculo, álgebra lineal, matemática discreta y probabilidad (ej. `MA1102`, `MA1403`, `MA2104`, `MA2404`, `MA3405`).
* **`ciencias`**: física y química general (ej. `FI1101`, `FI1102`, `QU1106`).
* **`humanidades`**: comunicación técnica, inglés, ética y estudios generales (ej. `CI1407`, `CI3203`, `CS2101`, `CI1106`, `CI1230`).
* **`gestion`**: formulación de proyectos, administración y economía (ej. `PI5516`, `AE4208`).

### 3.7. Pares incompatibles de los planes de estudio

Se seleccionaron pares reales sin dependencia directa de requisito ni correquisito, pero con alta carga práctica simultánea en el mismo semestre:

* **Ingeniería en Computadores (CE):**
  * **`CE1109` (Circuitos Analógicos) — `CE1110` (Análisis de Señales Mixtas)** *(Bloque 6)*: ambos pertenecen al núcleo de electrónica analógica/mixta con alta carga de laboratorio y resolución matemática.
  * **`CE4303` (Principios de Sistemas Operativos) — `CE1112` (Taller de Señales Mixtas)** *(Bloque 7)*: combina proyectos de programación de bajo nivel en SO con trabajo intensivo de laboratorio en taller.
  * **`CE1113` (Sistemas Empotrados) — `CE5301` (Redes de Computadores)** *(Bloque 8)*: dos cursos terminales de alta exigencia en hardware/software y prácticas de laboratorio.
* **Ingeniería en Computación (IC):**
  * **`IC3002` (Análisis de Algoritmos) — `IC5821` (Requerimientos de Software)** *(Bloque 3)*: dos cursos de 4 créditos / 12 horas semanales que combinan alta carga algorítmica con levantamiento y documentación de software.
  * **`IC6600` (Principios de Sistemas Operativos) — `IC8071` (Seguridad del Software)** *(Bloque 6)*: alta exigencia técnica y práctica simultánea en sistemas de bajo nivel y auditoría/seguridad.
  * **`IC7602` (Redes) — `IC7841` (Proyecto de Ingeniería de Software)** *(Bloque 7)*: ambos son requisitos independientes de la Práctica Profesional y suman 21 horas semanales de proyectos y laboratorio.

---

## 4. Integración y formato de salida

`Main.pl` centraliza las salidas en la carpeta `outputs/` (creándola automáticamente con `library(filesex)`). `Exportador_JSON.pl` escribe el archivo definitivo en `../outputs/catalogo_de_salida_prolog.json` utilizando `json_write_dict/2` con codificación UTF-8 e indentación legible.

Para facilitar el análisis y consumo en etapas posteriores, el JSON final incluye un objeto `resumen` con las estadísticas globales y el arreglo `combinaciones` con el veredicto, la razón, las métricas calculadas (`creditos_totales`, `bloque_min`, `bloque_max`, `dispersion_bloques`) y el detalle completo de cada curso:

```json
{
  "combinaciones": [
    {
      "bloque_max": 6,
      "bloque_min": 5,
      "creditos_totales": 17,
      "cumple": true,
      "cursos": [
        {
          "area": "computacion",
          "bloque": 6,
          "carrera": "Ingeniería en Computadores",
          "codigo": "CE1108",
          "creditos": 4,
          "grupo": 1
        },
        {
          "area": "electronica",
          "bloque": 6,
          "carrera": "Ingeniería en Computadores",
          "codigo": "CE1109",
          "creditos": 4,
          "grupo": 1
        }
      ],
      "dispersion_bloques": 1,
      "id": 10,
      "razon": "ninguna"
    }
  ],
  "resumen": {
    "rechazadas": 20,
    "total_evaluadas": 73,
    "validas": 53
  }
}
```

Los valores de `cumple` se serializan como booleanos JSON (`true`/`false`). Se conservan tanto las combinaciones válidas como las rechazadas.

---

## 5. Predicados principales y modos de consulta

| Predicado | Función |
| --- | --- |
| `cargar_datos/2` | Carga el archivo JSON de combinaciones y el archivo de políticas académicas. |
| `combinacion/2` | Relaciona un identificador con su lista de cursos `curso/6`. |
| `obtener_politicas/1` | Recopila las políticas académicas vigentes en una lista. |
| `creditos_carrera/3` | Relaciona cursos, carrera y total de créditos (multimodo). |
| `cumple_balance/2` | Comprueba la regla de balance entre carreras. |
| `cumple_limite_area/2` | Comprueba la regla de máximo de cursos por área. |
| `cursos_incompatibles/3` | Comprueba la relación simétrica de incompatibilidad. |
| `cumple_incompatibilidades/2` | Comprueba la ausencia de pares incompatibles. |
| `cumple_dispersion_bloques/2` | Comprueba que `MaxBloque - MinBloque =< MaxDispersion`. |
| `evaluar_combinacion/4` | Recibe cursos y políticas; produce veredicto y primera razón de rechazo. |
| `evaluar_combinacion/3` | Consulta o enumera combinaciones por ID desde `Main.pl`. |
| `procesar_combinaciones/3` | Recibe combinaciones y políticas; reúne los resultados enriquecidos. |
| `construir_reporte/2` | Genera el diccionario final con `resumen` y `combinaciones`. |
| `exportar_archivo/2` | Serializa el reporte en JSON UTF-8 en la ruta indicada. |
| `main/0` | Ejecuta el flujo CLI completo con rutas por defecto o argumentos personalizados. |

### Predicado multimodo: `creditos_carrera/3`

Para probar ambos modos desde `Prolog/`, ejecutar `swipl -q -s Motor_Logico/balance_Carrera.pl`:

**Modo 1 — `creditos_carrera(+Cursos, +Carrera, -Total)`:** calcula los créditos de una carrera conocida.

```prolog
?- creditos_carrera([
       curso(a, 1, 4, computadores, computacion, 6),
       curso(b, 1, 3, computadores, matematica, 5),
       curso(c, 1, 3, electronica, electronica, 6)
   ], computadores, Total).
Total = 7.
```

**Modo 2 — `creditos_carrera(+Cursos, -Carrera, -Total)`:** enumera las carreras presentes y sus créditos mediante backtracking.

```prolog
?- creditos_carrera([
       curso(a, 1, 4, computadores, computacion, 6),
       curso(b, 1, 3, computadores, matematica, 5),
       curso(c, 1, 3, electronica, electronica, 6)
   ], Carrera, Total).
Carrera = computadores,
Total = 7 ;
Carrera = electronica,
Total = 3.
```

---

## 6. Casos límite y pruebas

| Caso límite | Tratamiento implementado |
| --- | --- |
| 8 de 10 créditos en una carrera con máximo de 80 % | Cumple: comparación inclusiva mediante multiplicación cruzada. |
| Una sola carrera con créditos positivos | Cumple con máximo de 100 %; falla con un máximo inferior. |
| Dos cursos de la misma área con límite de 2 | Cumple; un tercer curso provoca el rechazo `limite_area`. |
| Par incompatible en orden inverso | Se detecta mediante las dos cláusulas simétricas de `cursos_incompatibles/3`. |
| Diferencia de bloques exactamente igual a 4 | Cumple (`MaxBloque - MinBloque =< 4`); una diferencia de 5 o más provoca `dispersion_bloques`. |
| Combinación vacía con políticas válidas | Cumple las cuatro reglas por vacuidad. |
| Total de créditos igual a cero | El balance cumple si existen las políticas requeridas (`0 =< 0`), evitando división por cero. |

### Casos reales verificados en el pipeline completo

* **Caso real 1 (`Estudiante_CE_2.json`, Bloque 6):** Racket genera **73** combinaciones válidas en horario y créditos (12–18 créditos). Al evaluarlas en Prolog con `Politica.pl`, se obtienen **53 combinaciones válidas** (`ninguna`) y **20 rechazadas** por `incompatibilidad` (debido a la presencia simultánea de `CE1109` y `CE1110`, donde además en las combinaciones que incluyen `CE4301` se evidencia la interacción con el área `electronica`).
* **Caso real 2 (`Estudiante_CE_3.json`, Bloque 7–8 con rezago en Bloque 2):** incluye `CI1407` (Bloque 2) junto con cursos de Bloque 7 y 8 (`CE4303`, `CE1112`, `CE4302`, `CE1111`, `CE1116`, `AE4208`). Cuando la combinación contiene `CI1407` junto con cursos de Bloque 7 u 8, la dispersión alcanza `5` o `6`, superando `max_dispersion_bloques(4)` y generando el rechazo `dispersion_bloques`, mientras que las combinaciones con `CE4303` y `CE1112` se rechazan primero por `incompatibilidad` debido al orden de prioridad de `Evaluador.pl`.

---

## 7. Ejecución del pipeline completo y pruebas

Requisito: `gcc`, `racket` y `swipl` (SWI-Prolog) disponibles en el `PATH`.

### Pipeline completo (C → Racket → Prolog)

Desde la raíz del proyecto (`CE_stema_Matricula/`), todas las salidas se centralizan en `outputs/`:

```powershell
# 1. Compilar y ejecutar C -> outputs/catalogo_de_salida_C.json
gcc -Wall -Wextra -o main.exe main.c consultant.c Filter.c Horario.c Exportar.c
.\main.exe "Data/horarios_estudiante_CE_1_8_areas.csv" "Data/Estudiantes/Estudiante_CE_2.json"

# 2. Ejecutar Racket -> outputs/catalogo_de_salida_racket.json
cd Racket
racket main.rkt "../Data/Estudiantes/Estudiante_CE_2.json" "../outputs/catalogo_de_salida_C.json"

# 3. Ejecutar Prolog -> outputs/catalogo_de_salida_prolog.json
cd ..\Prolog
swipl -q -s Main.pl -g main -t halt
```

También se pueden pasar rutas personalizadas a `Main.pl` mediante argumentos CLI:

```powershell
swipl -q -s Main.pl -g main -t halt -- "../outputs/catalogo_de_salida_racket.json" "Politica.pl" "../outputs/catalogo_de_salida_prolog.json"
```

### Ejecutar las pruebas unitarias (PLUnit)

Desde `Prolog/`:

```powershell
swipl -q -s Motor_Logico/Pruebas.pl -g run_tests -t halt
```