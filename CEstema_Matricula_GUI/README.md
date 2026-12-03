# CEmestre — Etapa 4: Constructor de horarios

**Instituto Tecnológico de Costa Rica (TEC)**  
Escuela de Ingeniería en Computadores · Paradigmas de Programación (CE1106)

![C#](https://img.shields.io/badge/C%23-12-512BD4) ![.NET](https://img.shields.io/badge/.NET-8.0-512BD4) ![Windows Forms](https://img.shields.io/badge/Interfaz-Windows%20Forms-0078D4) ![Plataforma](https://img.shields.io/badge/Plataforma-Windows-0078D4)

## Índice

1. [Descripción y alcance](#1-descripción-y-alcance)
2. [Requisitos y dependencias](#2-requisitos-y-dependencias)
3. [Estructura del código](#3-estructura-del-código)
4. [Arquitectura y patrones de diseño](#4-arquitectura-y-patrones-de-diseño)
5. [Flujos de funcionamiento](#5-flujos-de-funcionamiento)
6. [Criterios de ordenamiento](#6-criterios-de-ordenamiento)
7. [Compilación y ejecución durante el desarrollo](#7-compilación-y-ejecución-durante-el-desarrollo)
8. [Publicación del ejecutable](#8-publicación-del-ejecutable)
9. [Manual de uso](#9-manual-de-uso)
10. [Pruebas y diagnóstico](#10-pruebas-y-diagnóstico)

## 1. Descripción y alcance

La etapa 4 de CEmestre es una aplicación de escritorio desarrollada en C# mediante el paradigma orientado a objetos. Su propósito es integrar los resultados de las etapas anteriores en un modelo de objetos y proporcionar una interfaz gráfica que permita explorar las combinaciones de matrícula, ordenarlas y visualizar sus horarios semanales.

La aplicación permite:

- Cargar los resultados de validación mediante un selector de archivos JSON.
- Consultar las combinaciones válidas y rechazadas en listas independientes.
- Mostrar el estado y la razón de rechazo de la combinación seleccionada.
- Cambiar dinámicamente entre cinco criterios de ordenamiento.
- Visualizar los cursos de cada combinación en un horario semanal, incluyendo código, nombre, grupo, día y franja horaria.

Esta etapa se limita a la integración, el ordenamiento y la presentación de resultados existentes. No genera nuevas combinaciones, no vuelve a validar reglas académicas ni recalcula choques de horario. Los resultados de validación se conservan tal como los proporciona el módulo correspondiente.

## 2. Requisitos y dependencias

### 2.1. Entorno de desarrollo

| Requisito | Descripción |
| --- | --- |
| Sistema operativo | Windows, preferiblemente Windows 10 u 11 de 64 bits. |
| SDK | .NET SDK 8.0. |
| Lenguaje | C#; versión predeterminada de .NET 8 (C# 12). |
| IDE (opcional) | Visual Studio 2022 con la carga de trabajo **Desarrollo de escritorio de .NET** y soporte para .NET 8. |
| Control de versiones | Git, si se obtiene el código desde el repositorio. |
| Formato de datos | JSON. |

La compilación y publicación también se pueden realizar desde PowerShell sin abrir Visual Studio. Puede comprobarse el SDK instalado mediante `dotnet --list-sdks`.

### 2.2. Proyectos y dependencias de software

| Proyecto | Framework | Responsabilidad |
| --- | --- | --- |
| `CS/CS.csproj` | `net8.0` | Dominio, adaptación de datos y estrategias de ordenamiento. |
| `CEstema_Matricula_GUI/CEstema_Matricula_GUI/CEstema_Matricula_GUI.csproj` | `net8.0-windows` | Aplicación gráfica Windows Forms. |
| `CS.Tests/CS.Tests.csproj` | `net8.0` | Pruebas automatizadas del dominio, adaptadores y ordenamiento con xUnit. |

La GUI depende directamente de `CS.csproj` a través de una referencia de proyecto. MSBuild compila y publica las dependencias necesarias al procesar el proyecto gráfico. No es necesario ejecutar previamente el `Program.cs` de consola de `CS` para abrir la interfaz.

La aplicación utiliza Windows Forms para los controles gráficos, `System.Drawing` para la representación del horario, `System.Text.Json` para la lectura de archivos y LINQ para las operaciones sobre colecciones. El proyecto de pruebas tiene dependencias NuGet propias, pero no forma parte del ejecutable gráfico.

### 2.3. Datos de entrada

El único archivo que el usuario debe **seleccionar manualmente** en la interfaz es:

```text
catalogo_de_salida_prolog.json
```

Los archivos asociados a esos resultados deben permanecer en la misma carpeta, con sus nombres originales y corresponder a la misma ejecución y estudiante. El módulo de carga localiza automáticamente `catalogo_de_salida_racket.json` (requerido por la implementación) y, cuando está presente, `catalogo_de_salida_C.json` (opcional). No se solicitan selecciones adicionales.

El ejecutable no genera estos archivos ni requiere que los intérpretes o compiladores de las etapas anteriores estén activos durante su uso. Los resultados deben existir antes de cargarlos.

## 3. Estructura del código

La siguiente estructura muestra los componentes principales de la etapa 4 dentro del repositorio; se omiten archivos generados y otros módulos.

```text
Repositorio/
├── CS/
│   ├── CS.csproj
│   ├── Program.cs
│   ├── Carga/
│   │   ├── CatalogoAdapter.cs
│   │   ├── RacketAdapter.cs
│   │   ├── PrologAdapter.cs
│   │   ├── ICombinacionSource.cs
│   │   └── FormatoInvalidoException.cs
│   ├── Dominio/
│   │   ├── Curso.cs
│   │   ├── Grupo.cs
│   │   ├── BloqueHorario.cs
│   │   ├── DiaSemana.cs
│   │   ├── Combinacion.cs
│   │   ├── CatalogoCursos.cs
│   │   └── ResultadoValidacion.cs
│   ├── Modelo/
│   │   └── CatalogoCombinaciones.cs
│   └── Ordenamiento/
│       ├── ICriterioOrdenamiento.cs
│       ├── CriterioOrdenamientoBase.cs
│       ├── OrdenadorCombinaciones.cs
│       ├── CriterioMenosDias.cs
│       ├── CriterioMenosHuecos.cs
│       ├── CriterioHoraPromedioInicio.cs
│       ├── CriterioMayorCreditos.cs
│       └── CriterioMenorDispersion.cs
├── CEstema_Matricula_GUI/
│   └── CEstema_Matricula_GUI/
│       ├── CEstema_Matricula_GUI.csproj
│       ├── Program.cs
│       ├── ControladorInterfaz.cs
│       ├── ServicioCarga.cs
│       ├── MapeadorVista.cs
│       ├── ModelosVista.cs
│       ├── Form1.cs
│       ├── Form1.Designer.cs
│       ├── HorarioControl.cs
│       ├── PaletaVisual.cs
│       ├── PruebasCargaReal.cs
│       └── PruebasInterfaz.cs
└── CS.Tests/
    ├── CS.Tests.csproj
    ├── CargaYDominioTests.cs
    └── OrdenamientoTests.cs
```

## 4. Arquitectura y patrones de diseño

La etapa 4 separa la adaptación de datos, el modelo de dominio, las estrategias de ordenamiento, la coordinación de operaciones y la presentación gráfica. Esta separación evita que el formulario dependa directamente del formato JSON o de un algoritmo específico de ordenamiento.

```mermaid
flowchart TD
    U[Usuario] --> V[Form1]
    V -->|Eventos de carga y criterio| K[ControladorInterfaz]
    K -->|Solicitud de carga| L[ServicioCarga]
    L --> A[Adaptadores]
    J[Archivos JSON] --> A
    A --> D[Objetos del dominio]
    D -->|Colección unificada| L
    L --> K
    K -->|Colección y criterio| S[OrdenadorCombinaciones]
    S --> E[ICriterioOrdenamiento]
    E -->|Comparación polimórfica| S
    S -->|Colección ordenada| K
    K --> M[MapeadorVista]
    M -->|Modelos de presentación| K
    K -->|Actualizar listas| V
    V --> H[HorarioControl]
    H -->|Horario semanal| U
    P[Program.cs] -.->|Configura dependencias| K
```

### 4.1. Responsabilidades de los componentes

| Componente | Responsabilidad |
| --- | --- |
| `Program.cs` (GUI) | Punto de entrada. Obtiene las estrategias disponibles, configura sus identificadores, conecta las funciones de carga, ordenamiento y mapeo e inicia el formulario. |
| `ControladorInterfaz<TCombinacion>` | Coordina eventos de carga y cambio de criterio. Conserva las combinaciones en memoria y solicita el ordenamiento y la actualización visual. |
| `ServicioCarga` | Localiza los archivos asociados, invoca los adaptadores y devuelve una colección de combinaciones unificadas. Detecta resultados pendientes de validación. |
| `CS.Carga` | Convierte datos externos al modelo de dominio. Gestiona los formatos JSON y la asociación de resultados de validación. |
| `CS.Dominio` | Representa cursos, grupos, bloques horarios, combinaciones, resultados y métricas de ordenamiento. |
| `CS.Modelo` | Proporciona `CatalogoCombinaciones`, utilizado por el punto de entrada de consola para gestionar y consultar combinaciones. La GUI mantiene su propia colección mediante el controlador. |
| `CS.Ordenamiento` | Encapsula las estrategias intercambiables y compara las combinaciones con el criterio activo. |
| `MapeadorVista` | Convierte objetos del dominio a modelos de presentación, preservando identificadores, estados, motivos y bloques. |
| `ModelosVista` | Define `CombinacionVista`, `BloqueHorarioVista` y `CriterioOrdenVista`, contratos utilizados por el formulario. |
| `Form1` | Captura acciones del usuario y presenta listas, selector, estado, motivo y detalle de la combinación. |
| `HorarioControl` | Dibuja el horario semanal y ajusta la superficie gráfica, los colores y el desplazamiento. |
| `PaletaVisual` | Centraliza los colores utilizados por los componentes gráficos. |

### 4.2. Patrón Adapter

Los adaptadores de `CS.Carga` aíslan el formato de los archivos externos respecto del modelo orientado a objetos. `RacketAdapter` implementa `ICombinacionSource`; `CatalogoAdapter` proporciona el catálogo complementario y `PrologAdapter` asocia los resultados de validación con las combinaciones existentes mediante sus identificadores.

`ServicioCarga.Cargar()` coordina estas operaciones y entrega objetos `Combinacion` al controlador, sin que la interfaz gráfica necesite interpretar directamente los JSON.

### 4.3. Patrón Strategy

El ordenamiento se implementa mediante `ICriterioOrdenamiento`, interfaz que extiende `IComparer<Combinacion>`. La clase abstracta `CriterioOrdenamientoBase` centraliza la comparación y el desempate final por identificador; cada criterio concreto define su métrica, dirección de ordenamiento y desempate específico.

```mermaid
classDiagram
    class ICriterioOrdenamiento {
        <<interface>>
        +Nombre
        +Descripcion
        +CalcularMetrica(combinacion) double
        +FormatearMetrica(combinacion) string
        +Compare(x, y) int
    }
    class CriterioOrdenamientoBase {
        <<abstract>>
        +Compare(x, y) int
        +CalcularMetrica(combinacion) double
        +FormatearMetrica(combinacion) string
        #Desempatar(x, y) int
    }
    class OrdenadorCombinaciones {
        +EstablecerCriterio(nuevoCriterio)
        +Ordenar(combinaciones)
        +ObtenerCriteriosDisponibles()
    }
    ICriterioOrdenamiento <|.. CriterioOrdenamientoBase
    CriterioOrdenamientoBase <|-- CriterioMenosDias
    CriterioOrdenamientoBase <|-- CriterioMenosHuecos
    CriterioOrdenamientoBase <|-- CriterioHoraPromedioInicio
    CriterioOrdenamientoBase <|-- CriterioMayorCreditos
    CriterioOrdenamientoBase <|-- CriterioMenorDispersion
    OrdenadorCombinaciones --> ICriterioOrdenamiento : estrategia activa
```

`OrdenadorCombinaciones` actúa como contexto del patrón. El cambio de estrategia se realiza con `EstablecerCriterio()` y el ordenamiento con `Ordenar()`, que devuelve una nueva lista sin modificar el orden de la colección de entrada.

La GUI obtiene las opciones mediante `ObtenerCriteriosDisponibles()`. Para cada estrategia, `Program.cs` crea una opción de presentación asociada al nombre de su tipo. Al cambiar el selector, el controlador invoca la función configurada en `Program.cs`, que recupera y activa la estrategia correspondiente.

### 4.4. Encapsulamiento, herencia y polimorfismo

El dominio representa una combinación mediante grupos, cada uno asociado a un curso y sus bloques horarios. Las propiedades de los objetos se exponen principalmente mediante accesores de lectura, y las colecciones del dominio se materializan como listas de solo lectura cuando corresponde.

La jerarquía `ResultadoValidacion` representa los estados mediante `Valida`, `Rechazada` y `PendienteValidacion`. La GUI consume sus propiedades comunes (`EsValida`, `EstaPendiente` y `Razon`) sin implementar nuevamente las reglas académicas.

La jerarquía de criterios aplica herencia y polimorfismo: cada estrategia concreta implementa su comportamiento especializado y el ordenador opera mediante la interfaz común, sin depender de la clase concreta elegida.

## 5. Flujos de funcionamiento

### 5.1. Inicio y carga de resultados

```mermaid
sequenceDiagram
    actor U as Usuario
    participant V as Form1
    participant K as ControladorInterfaz
    participant L as ServicioCarga
    participant A as Adaptadores
    participant S as OrdenadorCombinaciones
    participant M as MapeadorVista
    U->>V: Seleccionar archivo de Prolog
    V->>K: ArchivoSeleccionado(ruta)
    K->>L: Cargar(ruta)
    L->>A: Cargar y unificar datos
    A-->>L: Combinaciones del dominio
    L-->>K: Colección unificada
    K->>M: Convertir colección original
    M-->>K: Datos originales de vista
    K->>S: Aplicar estrategia activa
    S-->>K: Colección ordenada
    K->>M: Convertir colección ordenada
    M-->>K: Datos de vista ordenados
    Note over K: Comprueba cantidad, identificadores y datos visibles
    K->>V: MostrarCombinaciones
    Note over K: Conserva la colección para futuros cambios
    V-->>U: Listas, estado y horario
```

Al iniciar la aplicación, `Program.cs` configura la carga, las estrategias y el mapeador. El selector de ordenamiento permanece deshabilitado mientras no existan combinaciones cargadas. El criterio inicial es **Menos días en el TEC**.

Una vez seleccionado el JSON de Prolog, el servicio de carga obtiene los datos relacionados y el controlador solicita el ordenamiento inicial. Antes de presentar los resultados, comprueba que el ordenamiento conserve la cantidad, los identificadores, el estado, el motivo y los bloques visibles de las combinaciones.

### 5.2. Cambio del criterio de ordenamiento

```mermaid
sequenceDiagram
    actor U as Usuario
    participant V as Form1
    participant K as ControladorInterfaz
    participant S as OrdenadorCombinaciones
    participant M as MapeadorVista
    U->>V: Elegir otro criterio
    V->>K: CriterioSeleccionado(criterio)
    K->>S: Ordenar colección almacenada con el criterio elegido
    S-->>K: Nueva lista ordenada
    K->>M: Convertir a modelos de presentación
    M-->>K: Colección de vista
    K->>V: MostrarCombinaciones
    V-->>U: Listas actualizadas y selección conservada si existe
```

Cambiar de criterio no vuelve a leer los archivos. El controlador utiliza la colección almacenada y la Strategy solo cambia el orden. La vista distribuye las combinaciones en sus respectivas listas según el estado original y conserva la selección anterior por identificador cuando es posible.

### 5.3. Selección y visualización de un horario

Al seleccionar una combinación en cualquiera de las listas, `Form1` actualiza su estado, la razón de rechazo o información y el detalle del horario. `HorarioControl` representa cada bloque con su código, nombre de curso y número de grupo, utilizando el día y las horas de inicio y finalización para posicionarlo. La superficie permite desplazamiento cuando el horario supera el área visible.

Esta operación utiliza modelos de presentación ya disponibles; no realiza una nueva carga, ordenamiento ni validación académica.

## 6. Criterios de ordenamiento

| Criterio | Métrica | Dirección | Primer desempate |
| --- | --- | --- | --- |
| Menos días en el TEC | Número de días distintos con clases. | Ascendente | Menos huecos. |
| Menos huecos | Suma de los intervalos positivos entre bloques consecutivos del mismo día, en minutos. | Ascendente | Menos días. |
| Hora promedio de inicio | Promedio de las horas de inicio de todos los bloques, expresadas en minutos desde medianoche. | Ascendente | Menos huecos. |
| Mayor carga académica (créditos) | Total de créditos de los grupos de la combinación. | Descendente | Menos huecos. |
| Menor dispersión de bloques | Dispersión recibida de Prolog; si no existe, diferencia entre el bloque académico máximo y mínimo conocido. | Ascendente | Mayor cantidad de créditos. |

Si persiste un empate, la clase base compara los identificadores en orden ascendente. Estas métricas se utilizan para ordenar; no determinan nuevamente si una combinación es válida o rechazada.

## 7. Compilación y ejecución durante el desarrollo

Los comandos de compilación, ejecución y publicación de la GUI se ejecutan en **PowerShell, desde la carpeta que contiene la subcarpeta `CEstema_Matricula_GUI` con el archivo `.csproj`**. Según la estructura de la sección 3, esta carpeta corresponde a `Repositorio/CEstema_Matricula_GUI/`.

Verificar la ruta relativa del proyecto gráfico desde la terminal:

```powershell
Test-Path .\CEstema_Matricula_GUI\CEstema_Matricula_GUI.csproj
```

El último comando debe devolver `True`. Se debe utilizar el `.csproj` gráfico, no el de consola ni el de pruebas.

### 7.1. Restaurar y compilar

```powershell
dotnet restore .\CEstema_Matricula_GUI\CEstema_Matricula_GUI.csproj
dotnet build .\CEstema_Matricula_GUI\CEstema_Matricula_GUI.csproj -c Debug
```

La referencia a `CS.csproj` permite compilar automáticamente el dominio, los adaptadores y la Strategy junto con la aplicación. La compilación Debug incluye los componentes de prueba internos y los mensajes de depuración.

### 7.2. Ejecutar desde terminal

```powershell
dotnet run --project .\CEstema_Matricula_GUI\CEstema_Matricula_GUI.csproj -c Debug
```

### 7.3. Ejecutar desde Visual Studio

1. Abrir la solución que contiene el proyecto gráfico, o abrir directamente su archivo `.csproj`.
2. En el Explorador de soluciones, establecer `CEstema_Matricula_GUI` como proyecto de inicio.
3. Seleccionar la configuración `Debug` y ejecutar con `F5` o el botón de inicio.

La ventana **Salida → Depuración** permite consultar los mensajes `[INFO]`, `[OK]`, `[WARNING]` y `[ERROR]` durante una sesión de depuración.

### 7.4. Compilar en Release

```powershell
dotnet build .\CEstema_Matricula_GUI\CEstema_Matricula_GUI.csproj -c Release
```

La configuración Release utiliza los mismos adaptadores y estrategias definitivos, pero excluye las pruebas internas condicionadas mediante `#if DEBUG`. Debe comprobarse que la aplicación abre y permite cargar resultados antes de distribuirla.

## 8. Publicación del ejecutable

### 8.1. Publicación recomendada: ejecutable autocontenido

Esta opción genera una publicación Release para Windows de 64 bits que incluye el entorno de ejecución de .NET. Permite utilizar la GUI sin instalar Visual Studio ni el SDK de .NET en el equipo de destino.

Desde la misma carpeta indicada en la sección 7:

```powershell
dotnet publish .\CEstema_Matricula_GUI\CEstema_Matricula_GUI.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishTrimmed=false -p:DebugType=None -p:DebugSymbols=false -o .\Ejecutable
```

| Opción | Propósito |
| --- | --- |
| `-c Release` | Compila la versión destinada a distribución. |
| `-r win-x64` | Selecciona Windows de 64 bits (x64). |
| `--self-contained true` | Incluye el runtime necesario de .NET. |
| `PublishSingleFile=true` | Agrupa el código y las dependencias compatibles en un ejecutable. |
| `IncludeNativeLibrariesForSelfExtract=true` | Incluye bibliotecas nativas en el paquete para su extracción al ejecutar, cuando sea necesario. |
| `PublishTrimmed=false` | Evita recortar ensamblados en una aplicación Windows Forms. |
| `DebugType=None` y `DebugSymbols=false` | Evita incluir símbolos de depuración innecesarios en esta publicación. |
| `-o` | Define la carpeta de salida. |

La primera publicación puede necesitar conexión a Internet para restaurar los componentes de runtime. El tamaño del ejecutable autocontenido será mayor que el de una publicación dependiente del framework.

### 8.2. Localizar y ejecutar el archivo publicado

```powershell
explorer .\Ejecutable
```

Ubicación esperada del ejecutable:

```text
Ejecutable/CEstema_Matricula_GUI.exe
```

Para abrir la aplicación, basta con hacer doble clic sobre `CEstema_Matricula_GUI.exe` desde el Explorador de archivos. Alternativamente:

```powershell
& '.\Ejecutable\CEstema_Matricula_GUI.exe'
```

La publicación está diseñada para concentrar las dependencias en el ejecutable. Si se generan archivos adicionales necesarios para la ejecución, deben conservarse junto al `.exe`. Antes de distribuir, probar la publicación desde una carpeta independiente del código fuente.

Los JSON de entrada se mantienen como archivos externos; no deben incorporarse al ejecutable porque corresponden a los resultados que el usuario desea consultar.

### 8.3. Alternativa: publicación dependiente de .NET

Si el equipo de destino ya tiene instalado **.NET Desktop Runtime 8.0 para Windows x64**, puede utilizarse una publicación más pequeña:

```powershell
dotnet publish .\CEstema_Matricula_GUI\CEstema_Matricula_GUI.csproj -c Release -r win-x64 --self-contained false -o .\artifacts\CEmestre-framework
```

En esta modalidad se distribuye la carpeta publicada completa, no solamente el `.exe`, ya que contiene dependencias requeridas para su ejecución.

## 9. Manual de uso

1. Abrir `CEstema_Matricula_GUI.exe`.
2. Presionar **Cargar archivo**.
3. Seleccionar únicamente `catalogo_de_salida_prolog.json` de la ejecución que se desea consultar. Mantener los resultados asociados en su carpeta original.
4. Consultar las pestañas de combinaciones **válidas** y **rechazadas**. El resumen indica la cantidad de elementos de cada lista.
5. Seleccionar una combinación para consultar su estado, motivo o información y horario semanal.
6. Utilizar el selector **Ordenar por** para cambiar el criterio y explorar nuevamente las listas.
7. Para consultar otra ejecución, presionar nuevamente **Cargar archivo** y seleccionar su salida de Prolog.

El ordenamiento se aplica a los resultados cargados y no modifica los archivos originales ni los veredictos de validación. El motivo mostrado para una combinación rechazada corresponde al resultado recibido, por ejemplo, `incompatibilidad`.

## 10. Pruebas y diagnóstico

### 10.1. Pruebas automatizadas del dominio y la integración

Desde la raíz del repositorio:

```powershell
dotnet test .\CS.Tests\CS.Tests.csproj -c Debug
```

El proyecto xUnit contiene pruebas de invariantes del dominio, métricas, lectura de archivos, entradas inválidas, criterios de ordenamiento, desempates, intercambio de estrategias y adaptación seguida de ordenamiento.

### 10.2. Pruebas internas de la GUI

Desde la carpeta indicada en la sección 7:

```powershell
# Controlador e interfaz con escenarios simulados
dotnet run --project .\CEstema_Matricula_GUI\CEstema_Matricula_GUI.csproj -c Debug -- --pruebas

# Adaptadores reales y mapeador con archivos de prueba controlados
dotnet run --project .\CEstema_Matricula_GUI\CEstema_Matricula_GUI.csproj -c Debug -- --pruebas-carga
```

`--pruebas` utiliza datos simulados para comprobar la carga, selección, reordenamiento, conservación de la selección y limpieza de listas. `--pruebas-carga` verifica el servicio de carga y el mapeo con JSON temporales, incluyendo entradas inválidas; si finaliza correctamente, continúa hacia la aplicación normal.

Para consultar los mensajes `Debug.WriteLine`, configurar el argumento correspondiente en el perfil de ejecución Debug de Visual Studio, ejecutar con `F5` y revisar la ventana Salida. Las excepciones esperadas de los casos negativos no equivalen necesariamente a un fallo de prueba.

### 10.3. Verificación manual de la publicación

- [ ] La compilación Release y `dotnet publish` finalizan sin errores.
- [ ] El ejecutable publicado abre la interfaz mediante doble clic.
- [ ] Se carga el JSON de Prolog sin solicitar otros archivos manualmente.
- [ ] Las cantidades de válidas y rechazadas coinciden con los resultados de entrada.
- [ ] Los cinco criterios ordenan las listas sin perder combinaciones ni cambiar su estado.
- [ ] El horario muestra los códigos, nombres, grupos, días y horas correspondientes.
- [ ] Las combinaciones rechazadas presentan su motivo original.
- [ ] Se puede cargar una nueva ejecución y consultar sus resultados.

Las pruebas automatizadas complementan, pero no sustituyen, la ejecución de la aplicación publicada con archivos reales.

### 10.4. Problemas frecuentes

| Problema | Acción recomendada |
| --- | --- |
| `dotnet` no se reconoce. | Instalar .NET SDK 8.0 para compilar o publicar. |
| No se encuentra el proyecto. | Ejecutar los comandos desde la carpeta indicada en la sección 7 y verificar la ruta relativa con `Test-Path`. |
| No se encuentra un archivo asociado. | Conservar juntos los JSON de la misma ejecución, con sus nombres originales. |
| JSON inválido o resultados pendientes. | Revisar los archivos de entrada y utilizar un conjunto completo de resultados de la misma ejecución. |
| Se muestran advertencias de nulabilidad (`CS86xx`). | Revisar las advertencias del compilador; no impiden por sí solas la compilación, pero pueden señalar riesgos durante la ejecución. |
| Se solicita instalar .NET al abrir el `.exe`. | Utilizar la publicación autocontenida o instalar .NET Desktop Runtime 8.0 para la publicación dependiente del framework. |
| El `.exe` no abre al copiarlo desde `bin`. | Utilizar la salida de `dotnet publish`; conservar las dependencias de la modalidad elegida. |

Los directorios generados (`bin/`, `obj/`, `.vs/` y las carpetas locales `Ejecutable/` y `artifacts/`) no forman parte del código fuente. Se recomienda excluirlos del control de versiones y distribuir la publicación por separado cuando corresponda.
