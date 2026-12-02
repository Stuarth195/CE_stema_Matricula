# CEmestre — Etapa 4: Paradigma orientado a objetos

Módulo de C# con Windows Forms encargado de presentar las combinaciones de matrícula evaluadas en la etapa 3, ordenarlas mediante criterios intercambiables y visualizar el horario semanal seleccionado.

## Entrada y salida

- Entrada: archivo de resultados de Prolog. El catálogo de cursos de C es opcional si se necesita completar información.
- Salida: listas de combinaciones válidas y rechazadas con sus motivos, y horario semanal con código, nombre y número de grupo de cada curso, ubicado según su día y hora.

Esta etapa no genera combinaciones nuevas, valida reglas académicas ni recalcula choques.

## Flujo de la etapa 4

```mermaid
flowchart TD
    F[Form1] -->|Ruta seleccionada| K[ControladorInterfaz]
    K -->|Solicitar carga| A[Adapter]
    P[Salida de Prolog] --> A
    A -->|Colección del dominio| K
    F -->|Criterio elegido| K
    K -->|Colección y criterio| S[Strategy]
    S -->|Colección ordenada| K
    K -->|Convertir a objetos de presentación| M[Mapeo de vista]
    M --> K
    K -->|MostrarCombinaciones| F
    F -->|Bloques seleccionados| H[HorarioControl]
```

El controlador conserva los objetos originales en memoria. Al cambiar el criterio, vuelve a ordenar sin leer el archivo. Seleccionar una combinación solo actualiza su detalle y horario.

## Componentes

| Componente | Responsabilidad |
| --- | --- |
| Modelo de dominio | Representar cursos, grupos y combinaciones mediante clases encapsuladas. |
| Adapter | Cargar y adaptar los datos externos al dominio. |
| Strategy | Aplicar al menos dos criterios intercambiables mediante una interfaz común y polimorfismo. |
| `ControladorInterfaz.cs` | Coordinar carga, ordenamiento y actualización de la interfaz. |
| Mapeo de vista | Convertir los objetos del dominio a los objetos de presentación. |
| `Form1.cs` | Capturar eventos y presentar las combinaciones, motivos y criterios. |
| `HorarioControl.cs` | Dibujar el horario semanal. |
| `ModelosVista.cs` | Definir los objetos que recibe la interfaz. |
| `PaletaVisual.cs` | Centralizar los colores. |
| `Program.cs` | Inicializar y conectar los módulos. |

Se prevén los patrones **Adapter** y **Strategy**. El selector recibe los criterios implementados por Strategy; no contiene algoritmos de ordenamiento propios. El código se organiza mediante namespaces.

## Compilación y ejecución

Requisitos: Windows y SDK de .NET compatible con el `TargetFramework` del `.csproj`, o Visual Studio con la carga de trabajo Desarrollo de escritorio de .NET.

Para .NET moderno, abrir PowerShell en la carpeta del proyecto que contiene el `.csproj`:

```powershell
dotnet restore
dotnet build -c Release
dotnet run -c Release --no-build
```

Para generar el ejecutable de Windows x64 con sus dependencias:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -o ./publish
```

Ejecutar el `.exe` generado en `publish` y mantener juntos los archivos publicados. Si el proyecto usa .NET Framework clásico, compilar en Visual Studio en configuración Release y ejecutar con Ctrl + F5.

## Uso

Una vez conectados los módulos:

1. Obtener el archivo de resultados siguiendo el README de la etapa 3.
2. Ejecutar la aplicación y seleccionar **Cargar archivo**.
3. Elegir un criterio de ordenamiento.
4. Seleccionar una combinación válida o rechazada para consultar su horario y estado.

## Estado actual

La vista inicia sin datos simulados y el controlador dispone de puntos de conexión para los módulos de carga, ordenamiento y mapeo. Falta conectar las implementaciones reales desde `Program.cs`, verificar los formatos de entrada y compilar en Windows. La versión concreta de .NET depende del `.csproj` del proyecto.
