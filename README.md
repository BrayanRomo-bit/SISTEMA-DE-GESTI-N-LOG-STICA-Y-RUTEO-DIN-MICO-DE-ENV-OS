# Sistema de Gestión Logística y Ruteo Dinámico de Envíos

Proyecto Integrador — Tecnológico Nacional de México (Informática III Semestre)  
**Asignaturas evaluadas:** Estructura de Datos (`AED-1026`) y Fundamentos / Ingeniería de Software (`IFE-1015`)

---

## Alcance de esta contribución (Integrante A)

**Rol:** Lead de Arquitectura, Algoritmos de Ruteo & Gestión.

Este repositorio contiene la arquitectura base orientada a objetos (SOLID), los contratos abstractos de integración para el equipo, las estructuras de datos dinámicas implementadas desde cero sin colecciones de caja negra, el modelado del grafo ponderado de distribución, el algoritmo de Dijkstra con traza paso a paso, el integrador de asignación de carga vehicular, el motor de ordenamiento QuickSort y el banco de pruebas empírico de rendimiento (10,000, 50,000 y 100,000 registros).

---

## Arquitectura del Software (Paquetes y Capas)

```text
SISTEMA DE GESTIÓN LOGÍSTICA/
├── Program.cs                           # Punto de entrada WinForms
├── Form1.Designer.cs                    # Diseño visual generado para Form [Design]
├── Form1.cs                             # Controlador de eventos y enlace de datos
├── Nucleo/
│   ├── Contratos/                       # Interfaces abstractas (SOLID - DIP / ISP)
│   │   ├── IGrafoPonderado.cs           # Contrato del grafo logístico ponderado
│   │   ├── IAlgoritmoRuteo.cs           # Contrato del motor de cálculo de rutas
│   │   ├── IOrdenadorPaquetes.cs        # Contrato de ordenamiento interno
│   │   ├── IAsignadorCarga.cs           # Contrato de asignación de carga vehicular
│   │   ├── IColaPrioridadDespacho.cs    # Punto de integración (Cola de Prioridad - Integrante B)
│   │   ├── IPilaAuditoria.cs            # Punto de integración (Pila de Auditoría - Integrante B)
│   │   ├── IIndiceBusquedaPaquetes.cs   # Punto de integración (ABB / Tabla Hash - Integrante B)
│   │   └── IReconstructorRuta.cs        # Punto de integración (Reconstrucción Recursiva - Integrante B)
│   └── Modelos/                         # Entidades y TDAs del dominio logístico
│       ├── NodoDistribucion.cs
│       ├── AristaVial.cs
│       ├── VehiculoFlota.cs
│       ├── PaqueteEnvio.cs
│       ├── PasoTrazaDijkstra.cs
│       ├── ResultadoDijkstra.cs
│       ├── ResultadoAsignacion.cs
│       ├── ResultadoBenchmarkOrdenamiento.cs
│       ├── ResultadoBenchmarkBusqueda.cs
│       ├── TipoNodoLogistico.cs
│       ├── NivelUrgencia.cs
│       └── CriterioOrdenamiento.cs
├── Estructuras/                         # Estructuras dinámicas desde cero (sin cajas negras)
│   ├── NodoListaDinamica.cs
│   ├── ListaDinamicaEnlazada.cs         # Lista enlazada con liberación explícita (IDisposable)
│   ├── ArregloDinamico.cs               # Arreglo redimensionable con limpieza de referencias
│   ├── ColaMinimaInterna.cs             # Montículo binario mínimo auxiliar para Dijkstra
│   └── GrafoPonderadoLogistico.cs       # Listas de adyacencia y proyección a matriz de adyacencia
├── Algoritmos/                          # Algoritmos núcleo del Integrante A
│   ├── MotorDijkstra.cs                 # Dijkstra O((V + E) log V) con traza tabular
│   ├── OrdenadorQuickSort.cs            # QuickSort (Hoare + mediana de tres + eliminación de recursión de cola)
│   └── BuscadorSecuencialYBinario.cs    # Búsqueda secuencial O(n) y binaria ordenada O(log n)
├── Servicios/                           # Lógica de aplicación e integración
│   ├── GestorFlotaVehicular.cs
│   ├── AsignadorCargaVehicular.cs
│   ├── AdaptadorColaEntrada.cs          # Adaptador temporal de prueba para IColaPrioridadDespacho
│   ├── BancoPruebasRendimiento.cs       # Generador y cronómetro de 10k, 50k y 100k registros
│   └── ProveedorEscenarioLogistico.cs   # Escenario inicial reproducible
└── Visualizacion/                       # Renderizadores GDI+ con liberación de recursos
    ├── RenderizadorGrafo.cs
    └── RenderizadorGraficaBenchmark.cs
```

---

## Principios SOLID y Gestión de Memoria

- **Responsabilidad Única (SRP):** Separación estricta entre estructuras de datos (`Estructuras/`), algoritmos (`Algoritmos/`), servicios de aplicación (`Servicios/`), renderizado gráfico (`Visualizacion/`) y capa de presentación (`Form1.cs` + `Form1.Designer.cs`).
- **Abierto/Cerrado (OCP) e Inversión de Dependencias (DIP):** `AsignadorCargaVehicular`, `MotorDijkstra` y `BancoPruebasRendimiento` consumen interfaces (`IColaPrioridadDespacho`, `IPilaAuditoria`, `IReconstructorRuta`, `IIndiceBusquedaPaquetes`) para permitir la integración directa de los módulos del Integrante B sin modificar el código existente.
- **Sin fugas de memoria:** Todas las estructuras dinámicas implementan `IDisposable`, desvinculan explícitamente los punteros/referencias de cada nodo al limpiar (`Siguiente = null; Dato = default!;`), limpian buffers mediante `Array.Clear`, y todos los recursos GDI+ (`Pen`, `Brush`, `Font`) se liberan determinísticamente con bloques `using`.

---

## Complejidad Algorítmica

| Componente | Complejidad Temporal | Complejidad Espacial |
| :--- | :---: | :---: |
| Inserción al final en `ListaDinamicaEnlazada<T>` | $O(1)$ | $O(n)$ |
| Inserción amortizada en `ArregloDinamico<T>` | $O(1)$ amortizado | $O(n)$ |
| Grafo Ponderado (Listas de Adyacencia) | $O(V + E)$ almacenamiento | $O(V + E)$ |
| Algoritmo de Dijkstra (`ColaMinimaInterna`) | $O((V + E)\log V)$ | $O(V + E)$ |
| QuickSort (Hoare + Mediana de Tres) | $O(n \log n)$ promedio | $O(\log n)$ pila |
| Búsqueda Secuencial vs. Binaria Ordenada | $O(n)$ vs. $O(\log n)$ | $O(1)$ auxiliar |

---

## Requisitos e Instrucciones de Compilación y Ejecución

### Requisitos
- **Sistema Operativo:** Windows 10 / Windows 11 (x64)
- **SDK:** .NET 10 SDK (o Visual Studio 2022/2026 con carga de trabajo *Desarrollo de escritorio de .NET*)

### Compilación y ejecución desde CLI
```powershell
cd "SISTEMA DE GESTIÓN LOGÍSTICA"
dotnet build -c Release
dotnet run --project "SISTEMA DE GESTIÓN LOGÍSTICA/SISTEMA DE GESTIÓN LOGÍSTICA.csproj"
```

### Apertura en Visual Studio
1. Abrir `SISTEMA DE GESTIÓN LOGÍSTICA.slnx`.
2. Hacer doble clic sobre `Form1.cs` para visualizar y editar la interfaz directamente en el diseñador **Form [Design]**.
3. Presionar **F5** para compilar y ejecutar.

---

## Módulos disponibles en la interfaz gráfica

1. **Red Logística y Flota:** Alta y baja dinámica de nodos (almacenes centrales, centros de acopio, domicilios), aristas viales ponderadas (distancia, tiempo, peaje) y unidades de flota vehicular.
2. **Ruteo Óptimo (Dijkstra):** Selección de origen y destino, cálculo de ruta mínima, mapa gráfico resaltado, traza tabular iteración por iteración y prueba de nodo no conexo.
3. **Asignación de Carga:** Consumo de paquetes desde `IColaPrioridadDespacho` con asignación óptima por capacidad de peso y volumen disponible en vehículos.
4. **Ordenamiento y Benchmarks:** Ejecución automatizada de QuickSort y contraste de búsqueda secuencial vs. indexada/binaria para **10,000**, **50,000** y **100,000** registros aleatorios, con tabla de tiempos de CPU, gráficas comparativas y exportación a CSV.
