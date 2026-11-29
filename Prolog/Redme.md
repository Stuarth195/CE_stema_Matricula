

## 1. Descripción general

Este módulo evalúa las combinaciones de horarios generadas en Racket mediante reglas de política académica. Para cada combinación, determina si cumple todas las reglas o identifica la primera regla incumplida.

## 2. Arquitectura y flujo de datos

```mermaid
flowchart TD
    A[INPUT: Importación y modelado] --> B[Combinaciones y hechos de política]
    B --> C{Regla 1: Balance entre carreras}
    C -->|Cumple| D{Regla 2: Límite por área}
    D -->|Cumple| E{Regla 3: Incompatibilidad entre cursos}
    E -->|Cumple| F[Combinación válida]
    C -->|Incumple| G[Rechazo: balance entre carreras]
    D -->|Incumple| H[Rechazo: límite por área]
    E -->|Incumple| I[Rechazo: incompatibilidad]
    F --> J[Veredicto y razón, si corresponde]
    G --> J
    H --> J
    I --> J
    J --> K[OUTPUT: Exportación de resultados]
```

### 2.1. INPUT — Importación y representación de datos

> **Responsable:** [Nombre del integrante]
>
> **Archivos:** [Completar]
>
> **Formato de entrada:** [Completar]
>
> **Proceso de importación desde Racket:** [Completar]
>
> **Representación de combinaciones, cursos y hechos de política:** [Completar nombres de predicados, aridad, orden de argumentos y ejemplos]
>
> **Contrato de datos entregado al motor lógico:** [Completar]

Cada curso debe incluir como mínimo código, grupo, créditos, carrera y área. La política académica debe estar representada mediante hechos parametrizables.

### 2.2. PROCESAMIENTO — Motor lógico

> **Responsable:** [Nombre del integrante]
>
> **Archivos:** [Completar]
>
> **Predicado principal de evaluación:** [Completar nombre, aridad y argumentos]

#### Regla 1 — Balance entre carreras

Verifica que los créditos correspondientes a cada carrera no superen el porcentaje máximo definido en los hechos de política.

> **Predicados utilizados:** [Completar]
>
> **Lógica de implementación:** [Completar]
>
> **Caso límite y prueba:** [Completar]

#### Regla 2 — Límite por área

Verifica que la cantidad de cursos de una misma área no supere el máximo establecido en la política.

> **Predicados utilizados:** [Completar]
>
> **Lógica de implementación:** [Completar]
>
> **Caso límite y prueba:** [Completar]

#### Regla 3 — Incompatibilidad entre cursos

Verifica que la combinación no contenga simultáneamente los dos cursos de ningún par declarado incompatible. La relación es simétrica.

> **Predicados utilizados:** [Completar]
>
> **Lógica de implementación:** [Completar]
>
> **Caso límite y prueba:** [Completar]

#### Determinación de la razón de rechazo

Se devuelve la primera regla incumplida según el orden de evaluación definido por el grupo. Si ninguna regla falla, la combinación se considera válida.

> **Uso de corte (`!`) y/o negación por falla (`\+`):** [Completar y justificar]
>
> **Orden definitivo de evaluación y justificación:** [Completar]
>
> **Contrato de salida del motor lógico:** [Completar predicado, argumentos, veredicto y representación de la razón]

### 2.3. OUTPUT — Exportación de resultados

> **Responsable:** [Nombre del integrante]
>
> **Archivos:** [Completar]
>
> **Datos recibidos del motor lógico:** [Completar]
>
> **Recorrido de combinaciones mediante backtracking:** [Completar]
>
> **Formato de exportación y justificación:** [Completar]
>
> **Estructura y ejemplo del archivo final:** [Completar]

El archivo de salida debe contener, para cada combinación, la lista de pares curso-grupo, un booleano que indique si cumple las reglas y la razón de rechazo cuando corresponda.

## 3. Decisiones de diseño

| Decisión | Descripción y justificación |
| --- | --- |
| Modelado de combinaciones | [Completar] |
| Asignación de áreas | [Completar con ejemplos de los planes de estudio] |
| Pares incompatibles | [Completar con al menos dos pares y su justificación] |
| Orden de evaluación | [Completar con un ejemplo donde cambiar el orden cambie la razón reportada] |
| Extensión a los primeros ocho semestres | [Completar cambios en C y Racket sin alterar la lógica previa] |
| Formato de exportación | [Completar] |

## 4. Predicados y modos de consulta

| Predicado / aridad | Argumentos | Propósito |
| --- | --- | --- |
| [Completar] | [Completar] | [Completar] |

> **Predicado multimodo:** [Completar]
>
> **Modo de consulta 1 y resultado esperado:** [Completar]
>
> **Modo de consulta 2 y resultado esperado:** [Completar]

## 5. Estructura del proyecto

> [Completar con el árbol real de archivos y directorios, indicando la responsabilidad de cada módulo.]

## 6. Requisitos y ejecución

### 6.1. Requisitos

- SWI-Prolog instalado y disponible desde la línea de comandos.
- Archivo de combinaciones generado por la etapa anterior.
- Archivo de política académica.
- [Completar dependencias adicionales, si existen.]

Para verificar la instalación:

```bash
swipl --version
```

### 6.2. Ejecución del programa

Desde la raíz del repositorio, ejecutar el punto de entrada del proyecto. Ejemplo de comando provisional si el archivo principal se llama `main.pl` y define `main/0`:

```bash
swipl -s main.pl -g main -t halt
```

> **Comando definitivo de ejecución:** [Completar]
>
> **Archivos de entrada, rutas y argumentos requeridos:** [Completar]
>
> **Ubicación del archivo de salida:** [Completar]

## 7. Pruebas y validación

| Caso de prueba | Resultado esperado | Resultado obtenido |
| --- | --- | --- |
| Combinación que cumple todas las reglas | Válida | [Completar] |
| Exceso del porcentaje por carrera | Rechazada: balance entre carreras | [Completar] |
| Exceso de cursos por área | Rechazada: límite por área | [Completar] |
| Par de cursos incompatibles | Rechazada: incompatibilidad | [Completar] |
| Incumplimiento de varias reglas | Primera razón según el orden definido | [Completar] |
| Caso límite real | [Completar] | [Completar] |

> **Procedimiento de ejecución de las pruebas:** [Completar]
>
> **Descripción del caso límite real y su solución:** [Completar]

## 8. Integrantes y responsabilidades

| Integrante | Responsabilidad |
| --- | --- |
| [Nombre] | Importación y modelado de datos |
| [Nombre] | Motor lógico y validación de reglas |
| [Nombre] | Recorrido y exportación de resultados |
