# CEmestre — Etapa 3: Paradigma lógico (Prolog)

## 1. Arquitectura del proyecto

La etapa 3 evalúa las combinaciones de horarios generadas por Racket mediante tres reglas de política académica: balance entre carreras, límite de cursos por área e incompatibilidad entre cursos. Para cada combinación se determina si cumple las reglas y, en caso contrario, se identifica la primera regla incumplida. No se generan nuevas combinaciones ni se recalculan las validaciones de las etapas anteriores.

```mermaid
flowchart TD
    A[Combinaciones de Racket] --> C[Importación y modelado]
    B[Hechos de política académica] --> C
    C --> D[Main.pl]
    D --> E[Evaluador.pl]
    E --> F{Balance entre carreras}
    F -->|Cumple| G{Límite por área}
    G -->|Cumple| H{Sin incompatibilidades}
    H -->|Cumple| I[true: ninguna]
    F -->|Incumple| J[false: balance_carreras]
    G -->|Incumple| K[false: limite_area]
    H -->|Incumple| L[false: incompatibilidad]
    I --> M[Resultados: pares curso-grupo, veredicto y razón]
    J --> M
    K --> M
    L --> M
    M --> N[Exportación JSON]
    N --> O[Java: etapa 4]
```

### Estructura de los módulos implementados

```text
Prolog/
├── Motor_Logico/
│   ├── balance_Carrera.pl
│   ├── Limite_Area.pl
│   ├── Incompatibilidades.pl
│   ├── Evaluador.pl
│   └── Pruebas.pl
├── Entrada_Simulada.pl
├── Main.pl
└── README.md
```

| Archivo | Función |
| --- | --- |
| `balance_Carrera.pl` | Comprueba la proporción de créditos por carrera. |
| `Limite_Area.pl` | Comprueba la cantidad de cursos por área. |
| `Incompatibilidades.pl` | Detecta pares incompatibles de forma simétrica. |
| `Evaluador.pl` | Coordina las tres reglas y determina la primera razón de rechazo. |
| `Pruebas.pl` | Contiene pruebas unitarias, de integración del motor y ejemplos de serialización JSON. |
| `Entrada_Simulada.pl` | Proporciona datos ficticios mediante la misma interfaz prevista para la entrada real. |
| `Main.pl` | Obtiene los datos, recorre las combinaciones, evalúa las reglas y construye los resultados exportables. |

## 2. Representación de datos

### 2.1. Combinaciones y cursos

Cada combinación se representa mediante un hecho `combinacion/2`, cuyo segundo argumento es una lista de términos compuestos `curso/5`:

```prolog
combinacion(Id, Cursos).
% Cada elemento de Cursos:
% curso(Codigo, Grupo, Creditos, Carrera, Area)
```

Ejemplo ficticio de `Entrada_Simulada.pl`:

```prolog
combinacion(1, [
    curso(ce_sim01, 1, 4, computadores, programacion),
    curso(ce_sim02, 2, 3, computadores, matematica),
    curso(el_sim01, 1, 3, electronica, circuitos)
]).
```

Se eligieron listas de términos compuestos porque mantienen juntos los atributos de cada curso y permiten recorrerlos mediante unificación, recursividad y backtracking, sin almacenar resultados intermedios en estado global. Los identificadores de combinación deben ser únicos; los códigos, carreras y áreas se representan mediante átomos; los grupos y créditos mediante enteros, con créditos no negativos. Los datos deben estar completamente instanciados y conservar la información procedente de las etapas anteriores.

### 2.2. Políticas académicas

Las políticas se representan mediante hechos parametrizables. Ejemplo ficticio:

```prolog
max_porcentaje(computadores, 80).
max_porcentaje(electronica, 80).
max_cursos_area(2).
incompatibles(ce_sim04, el_sim03).
incompatibles(ce_sim06, ce_sim07).
```

`obtener_politicas/1` recopila los hechos en una lista mediante `findall/3`. El motor recibe esta lista como argumento, por lo que los parámetros pueden modificarse sin cambiar las reglas. El contrato requiere un porcentaje entre 0 y 100 por cada carrera presente y un único límite de área entero no negativo. Los pares incompatibles se declaran una sola vez; el motor contempla ambas direcciones.

### 2.3. Importación de los datos de Racket

El proveedor de entrada debe exponer `combinacion/2` y `obtener_politicas/1`, que son los predicados importados por `Main.pl`. El módulo de simulación puede sustituirse por el proveedor real conservando esta interfaz. La importación debe mantener código, grupo, créditos, carrera y área de cada curso.

> [Describir el formato real de entrada, los archivos utilizados y el procedimiento de carga de las combinaciones y de los hechos de política.]

## 3. Reglas y decisiones de diseño

### 3.1. Balance entre carreras

`creditos_totales/2` suma los créditos de la combinación. `carreras_presentes/2` obtiene las carreras sin duplicados mediante `findall/3` y `sort/2`. `creditos_carrera/3` enumera las carreras y suma los créditos correspondientes a cada una.

`cumple_balance/2` utiliza `forall/2` para verificar que todas las carreras presentes tengan una política y satisfagan:

```text
CreditosCarrera × 100 <= CreditosTotales × PorcentajeMaximo
```

La multiplicación cruzada evita la división y el redondeo para créditos y porcentajes enteros. El límite es inclusivo: una carrera que alcance exactamente su máximo cumple la regla. Una combinación de una sola carrera con créditos positivos representa el 100 % de los créditos y cumple únicamente si su máximo es 100 %.

### 3.2. Límite de cursos por área

`areas_presentes/2` identifica las áreas sin duplicados. `cursos_por_area/3` reúne los cursos de un área y utiliza `length/2` para contarlos. `cumple_limite_area/2` verifica con `forall/2` que ninguna cantidad supere `max_cursos_area/1`. Se cuentan cursos, no créditos, y se incluyen los cursos de todas las carreras que pertenezcan a la misma área.

### 3.3. Incompatibilidades entre cursos

`cursos_incompatibles/3` tiene dos cláusulas que consultan el par en ambos sentidos. `existe_incompatibilidad/2` recorre recursivamente la lista y compara cada curso con los cursos restantes, utilizando `member/2` y backtracking. No necesita comprobar dos veces cada par de posiciones. `cumple_incompatibilidades/2` emplea negación por falla (`\+`): la regla se cumple cuando no se puede demostrar la existencia de ningún par incompatible.

### 3.4. Primera razón de rechazo

El orden seleccionado es balance entre carreras, límite por área e incompatibilidades. Se sigue el orden del enunciado como criterio de prioridad uniforme y reproducible. Cada cláusula de `resultado/4` comprueba mediante negación por falla si una regla no se cumple; al detectar el primer incumplimiento, utiliza el corte (`!`) para impedir que el backtracking examine las cláusulas posteriores. La última cláusula representa la combinación válida.

`evaluar_combinacion/4` calcula primero el resultado con variables internas y luego lo unifica con los argumentos de salida, evitando que un veredicto o una razón previamente instanciados puedan saltarse una regla. El corte queda limitado a la evaluación de una combinación y no impide enumerar las demás.

| Veredicto | Razón |
| --- | --- |
| `true` | `ninguna` |
| `false` | `balance_carreras` |
| `false` | `limite_area` |
| `false` | `incompatibilidad` |

**Ejemplo donde cambiar el orden modifica la razón:** la combinación 5 de `Entrada_Simulada.pl` contiene 15 de sus 18 créditos en computadores (83,33 %), tres cursos de programación y el par incompatible `ce_sim04`/`el_sim03`. Con un porcentaje máximo de 80 % y un límite de dos cursos por área, incumple las tres reglas. El orden actual devuelve `false, balance_carreras`. Si se evaluara primero el área, devolvería `false, limite_area`; si se evaluara primero la incompatibilidad, devolvería `false, incompatibilidad`. El veredicto no cambia, pero sí la razón reportada.

### 3.5. Asignación de áreas y extensión de los planes de estudio

El área se incorpora en la etapa de C y se propaga por Racket hasta el término `curso/5` en Prolog. El enunciado requiere extender ambos planes a los primeros ocho semestres sin modificar la lógica previa.

> [Documentar el criterio de asignación de áreas con ejemplos concretos de ambos planes de estudio, así como la extensión a ocho semestres y los ajustes de datos realizados en C y Racket.]

### 3.6. Pares incompatibles de los planes de estudio

> [Identificar y justificar al menos dos pares reales de cursos de los dos planes elegidos. Los pares ficticios de la simulación no sustituyen esta justificación.]

## 4. Integración y formato de salida

`Main.pl` recopila las combinaciones y políticas. `procesar_combinaciones/3` utiliza `member/2` para enumerar las combinaciones por backtracking y `findall/3` para reunir todos los resultados. `resultado_combinacion/3` conserva el identificador y los pares código-grupo y agrega el veredicto y la razón. El procesamiento utiliza argumentos y unificación, sin `assert/retract` ni variables globales para almacenar resultados intermedios.

`resultados/1` entrega una lista de diccionarios Prolog con esta estructura:

```prolog
resultado{id:Id, cursos:Pares, cumple:Cumple, razon:Razon}
% Cada elemento de Pares: par{codigo:Codigo, grupo:Grupo}
```

Se eligió JSON como formato de exportación porque admite objetos, listas y booleanos de forma directa, facilita la lectura desde Java y evita diseñar un analizador de texto propio. El identificador adicional permite referenciar una combinación sin alterar los pares curso-grupo. Se conservan todas las combinaciones, válidas y rechazadas. Ejemplo del contrato JSON con datos ficticios:

```json
[
  {
    "id": 1,
    "cursos": [
      {"codigo": "ce_sim01", "grupo": 1},
      {"codigo": "ce_sim02", "grupo": 2},
      {"codigo": "el_sim01", "grupo": 1}
    ],
    "cumple": true,
    "razon": "ninguna"
  }
]
```

Los valores de `cumple` deben serializarse como booleanos JSON, no como cadenas. `Pruebas.pl` contiene un ejemplo de serialización con `json_write_dict/3` de `library(http/json)`. El Main de demostración imprime los diccionarios Prolog; no escribe todavía el archivo JSON definitivo.

> [Documentar el módulo de exportación definitivo, el predicado de escritura y la ruta del archivo JSON generado.]

## 5. Predicados principales y modos de consulta

| Predicado | Función |
| --- | --- |
| `combinacion/2` | Relaciona un identificador con su lista de cursos. |
| `obtener_politicas/1` | Recopila las políticas académicas. |
| `creditos_carrera/3` | Relaciona cursos, carrera y total de créditos. |
| `cumple_balance/2` | Comprueba la regla de balance. |
| `cumple_limite_area/2` | Comprueba la regla de área. |
| `cursos_incompatibles/3` | Comprueba la relación simétrica de incompatibilidad. |
| `cumple_incompatibilidades/2` | Comprueba la ausencia de pares incompatibles. |
| `evaluar_combinacion/4` | Recibe cursos y políticas; produce veredicto y razón. |
| `evaluar_combinacion/3` | Consulta o enumera combinaciones por ID desde Main. |
| `procesar_combinaciones/3` | Recibe combinaciones y políticas; reúne los resultados. |
| `resultado_exportable/2` | Relaciona el ID con su diccionario exportable. |
| `resultados/1` | Obtiene la lista completa de resultados. |
| `main/0` | Ejecuta la demostración de entrada, evaluación y salida. |

### Predicado multimodo: `creditos_carrera/3`

Los modos `+` y `-` identifican argumentos de entrada y salida, respectivamente. Para probar ambos modos, desde `Prolog/` ejecutar `swipl -q -s Motor_Logico/balance_Carrera.pl`.

**Modo 1 — `creditos_carrera(+Cursos, +Carrera, -Total)`:** calcula los créditos de una carrera conocida.

```prolog
?- creditos_carrera([
       curso(a, 1, 4, computadores, programacion),
       curso(b, 1, 3, computadores, matematica),
       curso(c, 1, 3, electronica, circuitos)
   ], computadores, Total).
Total = 7.
```

**Modo 2 — `creditos_carrera(+Cursos, -Carrera, -Total)`:** enumera las carreras presentes y sus créditos mediante backtracking (pulsar `;` para la siguiente solución).

```prolog
?- creditos_carrera([
       curso(a, 1, 4, computadores, programacion),
       curso(b, 1, 3, computadores, matematica),
       curso(c, 1, 3, electronica, circuitos)
   ], Carrera, Total).
Carrera = computadores,
Total = 7 ;
Carrera = electronica,
Total = 3.
```

Ambos modos utilizan la misma definición del predicado. `member/2` permite seleccionar una carrera conocida o enumerar las carreras presentes sin duplicados. Una carrera ausente no produce una solución.

## 6. Casos límite y pruebas

| Caso límite | Tratamiento implementado |
| --- | --- |
| 8 de 10 créditos en una carrera con máximo de 80 % | Cumple: se utiliza comparación inclusiva sin división. |
| Una sola carrera con créditos positivos | Cumple con máximo de 100 %; no cumple con un máximo inferior. |
| Dos cursos de la misma área con límite de dos | Cumple; un tercer curso provoca el rechazo. |
| Par incompatible en orden inverso | Se detecta por la relación simétrica. |
| Combinación vacía con política de área válida | Cumple las tres reglas por ausencia de incumplimientos. |
| Total de créditos igual a cero | El balance cumple si existen las políticas requeridas, pues la comparación se reduce a `0 =< 0`. No se calcula un porcentaje indefinido. |

Los casos anteriores se prueban con datos ficticios. El tratamiento de combinaciones vacías y de cero créditos describe el comportamiento del motor, no una política oficial del TEC.

**Caso límite real:**

> [Identificar una combinación o situación real de los planes utilizados, explicar el caso límite, los parámetros aplicables y cómo se resolvió, incluyendo el resultado de la evaluación.]

`Pruebas.pl` define 44 pruebas PLUnit distribuidas en balance (10), área (6), incompatibilidades (7), evaluador (15) e integración (6). Incluye pruebas de cambios de política, prioridad de reglas, consultas multimodo y serialización de booleanos JSON.

La ejecución directa del Main de demostración y su ejecutable de Windows se verificaron con seis combinaciones ficticias:

| ID | Cumple | Razón obtenida |
| --- | --- | --- |
| 1 | `true` | `ninguna` |
| 2 | `false` | `balance_carreras` |
| 3 | `false` | `limite_area` |
| 4 | `false` | `incompatibilidad` |
| 5 | `false` | `balance_carreras` |
| 6 | `false` | `limite_area` |

## 7. Ejecución y compilación

Requisito: SWI-Prolog disponible desde la línea de comandos. En Windows, verificar con `swipl --version`. Ejecutar los siguientes comandos desde el directorio `Prolog/`.

**Ejecutar las pruebas automatizadas:**

```powershell
swipl -q -s Motor_Logico/Pruebas.pl -g run_tests -t halt
```

Resultado esperado: 44 pruebas exitosas.

**Ejecutar el Main directamente:**

```powershell
swipl -q -s Main.pl -g main -t halt
```

Con `Entrada_Simulada.pl`, imprime las políticas y las seis combinaciones recibidas, seguidas de los seis diccionarios de salida. La integración definitiva debe utilizar la entrada real y escribir el archivo JSON.

**Compilar y empaquetar como ejecutable de Windows (opcional):**

```powershell
swipl --goal=main --stand_alone=true -o Main.exe -c Main.pl
.\Main.exe
```

El ejecutable incorpora los módulos importados y debe recompilarse cuando cambien los archivos fuente. La ejecución con SWI-Prolog sigue siendo el procedimiento exigido por el enunciado.
