# Sistema de Gestión Logística y Ruteo Dinámico de Envíos

Aplicación de escritorio en C# (.NET 10, Windows Forms) para administrar envíos, almacén y despacho priorizado, y para calcular la ruta mínima de distribución entre almacenes, centros de acopio y domicilios de entrega.

Proyecto desarrollado para el Proyecto Integrador de Informática III del Tecnológico Nacional de México, con las asignaturas de Estructura de Datos e Ingeniería de Software.

**Integrantes del equipo:**
- **Integrante A:** Brayan Giovanni Tovar Romo — Matrícula: `I25050387` (`BrayanRomo-bit`)
- **Integrante B:** Kenia Aide Martínez Vallesteros — Matrícula: `I25050370` (`kniaaide`)

---

## Características

- **Red logística y flota:** alta y baja de nodos (almacenes, centros de acopio y domicilios), aristas viales ponderadas por distancia, tiempo y peaje, y registro de unidades vehiculares. La red se guarda como lista de adyacencia, con una lista de aristas por vértice.
- **Mapa editable:** los vértices y las conexiones se editan con clics sobre el mapa, sin recompilar. Cada cambio se refleja en el cálculo de rutas de inmediato.
- **Ruteo óptimo:** cálculo de la ruta mínima por distancia en kilómetros con el algoritmo de Dijkstra, mapa de la red con la ruta resaltada, traza tabular iteración por iteración y detección de destinos no alcanzables.
- **Ruta del camión por vértices:** un camión enviado a ruta recorre sus vértices uno por uno, con avance manual o automático cada segundo, y muestra el rastro de los vértices ya visitados.
- **Despacho priorizado:** cola de prioridad que ordena los envíos Express, Prioritario y Estándar, y respeta el orden de llegada dentro de cada nivel.
- **Asignación de carga:** asignación de paquetes a vehículos según su capacidad de peso y volumen, con bitácora de cada asignación.
- **Auditoría:** registro de cada operación sobre los pedidos, reversión del último cambio de estado y consulta del historial completo.
- **Pedidos y transiciones:** ciclo de vida del pedido con reglas de transición válidas.
- **Control de almacén:** ubicaciones en formato zona-pasillo-nivel, consulta por número de guía, registro de salida y alerta por antigüedad.
- **Índices de búsqueda:** tabla hash con encadenamiento y árbol AVL para localizar paquetes por número de guía.
- **Benchmarks:** comparación empírica de QuickSort y de la búsqueda secuencial frente a la binaria, para 10,000, 50,000 y 100,000 registros, con gráficas y exportación a CSV.

---

## Tecnologías

- C# sobre .NET 10 (`net10.0-windows`)
- Windows Forms, con diseño visual en el diseñador de Visual Studio
- GDI+ para la visualización de la red y de las gráficas
- Estructuras de datos implementadas desde cero: la lógica de dominio no usa colecciones genéricas de caja negra como `List<T>`, `Dictionary<K,V>` o `PriorityQueue<T,P>`

---

## Requisitos

- Windows 10 u 11 (x64)
- .NET 10 SDK, o Visual Studio 2022 o superior con la carga de trabajo *Desarrollo de escritorio de .NET*

---

## Instalación

```bash
git clone https://github.com/BrayanRomo-bit/SISTEMA-DE-GESTI-N-LOG-STICA-Y-RUTEO-DIN-MICO-DE-ENV-OS.git
cd SISTEMA-DE-GESTI-N-LOG-STICA-Y-RUTEO-DIN-MICO-DE-ENV-OS
```

---

## Compilación y ejecución

Desde la línea de comandos, en la carpeta raíz del repositorio:

```powershell
dotnet build "SISTEMA DE GESTIÓN LOGÍSTICA/SISTEMA DE GESTIÓN LOGÍSTICA.csproj" -c Release
dotnet run --project "SISTEMA DE GESTIÓN LOGÍSTICA/SISTEMA DE GESTIÓN LOGÍSTICA.csproj"
```

Desde Visual Studio, abre `SISTEMA DE GESTIÓN LOGÍSTICA.slnx` y presiona **F5**.

---

## Uso de la interfaz

La aplicación tiene cuatro pestañas:

1. **Red Logística y Flota.** Permite agregar y eliminar nodos y aristas, y registrar vehículos. Con **Restaurar Red Base** se carga la red de ejemplo. En el mapa, un clic selecciona un vértice para editarlo; con **Conectar / Editar** y **Desconectar** se crean o eliminan conexiones, y **Editar Matriz Adyacencia** muestra la misma información en forma de matriz.
2. **Ruteo Óptimo (Dijkstra).** Se elige el origen y el destino, se presiona **Calcular Ruta Óptima** y se obtiene la ruta, el mapa resaltado y la traza tabular. Con **Agregar Nodo No Conexo** se puede probar el caso de un destino inalcanzable. Para un camión, **Enviar a Ruta** arma la ruta por vértices; **Avanzar Vertice** mueve el camión un vértice, **Auto Paso (1s)** lo hace automáticamente, y **Completar / Regresar** termina el recorrido.
3. **Asignación de Carga.** Se agregan paquetes a la cola de entrada, se carga un lote de demostración con **Cargar Lote Demo** y se procesa la cola con **Asignar Carga**. Los paquetes salen por nivel de urgencia y se asignan a los vehículos según su capacidad. El botón **Ver historial de auditoría** muestra todas las operaciones registradas.
4. **Ordenamiento y Benchmarks.** Con **Ejecutar Benchmark Completo** se miden QuickSort y la búsqueda para 10,000, 50,000 y 100,000 registros, y **Exportar CSV** guarda los resultados.

---

## Pruebas

La suite de pruebas automatizadas está en la carpeta `Pruebas/`, separada de la aplicación para no tener dos puntos de entrada en el mismo ejecutable.

```powershell
cd Pruebas
dotnet run
```

Cada prueba muestra su entrada, el resultado esperado y el resultado obtenido, y al final indica cuántas pasaron. Son **98 pruebas** en una sola suite unificada:

| Grupo | Pruebas |
| :--- | :---: |
| Cola de prioridad de despacho | 10 |
| Pila de auditoría e historial | 10 |
| Índice de paquetería (tabla hash) | 10 |
| Índice de paquetería (árbol AVL) | 7 |
| Pedidos, clientes y transiciones | 11 |
| Buffer de recepción circular | 8 |
| Control de almacén | 7 |
| Reconstructor de ruta | 6 |
| Integración entre módulos | 3 |
| Grafo, Dijkstra, asignación y QuickSort (`GRA`, `DIJ`, `ASI`, `QKS`) | 11 |
| Volumetría L×A×H y planificación multi-viaje (`VOL`) | 5 |
| Configuración JSON, DRY, estados de vehículo y filtro de ruta (`DRY`) | 6 |
| Matriz de adyacencia editable y prioridad peso/volumen (`MAT`, `PRI`) | 4 |
| **Total** | **98** |

Los casos de borde de QuickSort (arreglos vacíos, de un elemento, ordenados, en orden inverso, con claves repetidas y con 10,000 elementos aleatorios) se verifican con el mismo mecanismo.

---

## Estructura del proyecto

```text
SISTEMA-DE-GESTI-N-LOG-STICA-Y-RUTEO-DIN-MICO-DE-ENV-OS/
├── .gitignore
├── README.md
├── Pruebas/                              Suite de pruebas de consola (proyecto aparte)
│   ├── Pruebas.csproj
│   └── ProgramaPruebas.cs
└── SISTEMA DE GESTIÓN LOGÍSTICA/         Aplicación principal (WinForms)
    ├── Program.cs
    ├── Form1.cs · Form1.Designer.cs · Form1.resx
    ├── Algoritmos/                       Dijkstra, QuickSort, búsqueda binaria y secuencial, reconstructor de ruta
    ├── Estructuras/                      Estructuras de datos construidas desde cero
    │   ├── ListaDinamicaEnlazada.cs · NodoListaDinamica.cs
    │   ├── ArregloDinamico.cs
    │   ├── ColaMinimaInterna.cs          Montículo mínimo para Dijkstra
    │   ├── GrafoPonderadoLogistico.cs    Listas de adyacencia y proyección a matriz
    │   ├── ColaPrioridadDespacho.cs      Montículo binario de despacho
    │   ├── PilaAuditoria.cs              Pila de auditoría con reversión
    │   ├── BufferRecepcionCircular.cs    Buffer de capacidad fija
    │   ├── TablaHashPaquetes.cs          Índice por tabla hash
    │   ├── ArbolBinarioBusquedaPaquetes.cs   Índice por árbol AVL
    │   └── InventarioAlmacen.cs          Malla de ubicaciones del almacén
    ├── Nucleo/
    │   ├── Contratos/                    Interfaces (inversión de dependencias)
    │   └── Modelos/                      Entidades del dominio, pedidos, clientes, transiciones y ubicaciones
    ├── Servicios/                        Asignación de carga, gestión de flota, banco de pruebas y escenario inicial
    └── Visualizacion/                    Renderizadores GDI+ y ventana del historial de auditoría
```

---

## Complejidad de los algoritmos principales

| Operación | Complejidad temporal |
| :--- | :---: |
| Grafo ponderado (construcción y recorrido de adyacentes) | $O(V + E)$ |
| Dijkstra con montículo mínimo | $O((V + E)\log V)$ |
| QuickSort (promedio) | $O(n \log n)$ |
| Cola de prioridad: encolar y desencolar | $O(\log n)$ |
| Cola de prioridad: consultar el frente | $O(1)$ |
| Pila de auditoría: registrar y deshacer | $O(1)$ |
| Tabla hash: búsqueda por guía | $O(1)$ promedio |
| Árbol AVL: búsqueda por guía | $O(\log n)$ |
| Búsqueda binaria en arreglo ordenado | $O(\log n)$ |
| Búsqueda secuencial | $O(n)$ |

---

## Resultados empíricos

Mediciones con compilación Release en .NET 10:

- **QuickSort con 100,000 registros por peso:** 64.38 ms. La razón entre comparaciones y $n \log_2 n$ se mantiene entre 1.32 y 1.55 en los tres criterios.
- **Búsqueda con 500 consultas sobre 100,000 guías:** 236.20 ms con búsqueda secuencial, frente a 0.71 ms con búsqueda binaria. Es una aceleración de 331.7 veces.
- **Ruta ALM-01 → DOM-02 de la red base:** ALM-01 → ACO-03 → DOM-02, con 560.0 km y 480 minutos estimados.

Los tiempos pueden variar entre equipos, porque el banco de pruebas genera datos aleatorios en cada ejecución.

---

## Limitaciones

- La red de rutas es estática: las distancias y tiempos se cargan manualmente y no se actualizan con tráfico en tiempo real.
- El algoritmo calcula la ruta mínima entre dos puntos. Cuando un camión tiene varios destinos, las paradas se visitan en el orden en que se registraron; no hay optimización de la secuencia de entregas.
- Dijkstra minimiza la distancia en kilómetros. El tiempo estimado se calcula y se muestra, pero no determina la ruta.
- Al completar la ruta, el camión descarga la carga y queda disponible, pero el pedido no cambia a estado Entregado desde la interfaz, aunque la regla de transición ya existe.
- Los datos viven en memoria durante la sesión. No hay persistencia en base de datos.

---

## Pendientes

- Mostrar el inventario de almacén en la interfaz gráfica.
- Usar el índice de árbol AVL en la interfaz, además de la tabla hash, para comparar ambos en vivo.
- Cambiar a Entregado el estado del pedido desde la interfaz al completar la ruta.
- Optimizar el orden de las paradas de un camión con una heurística como 2-opt.
- Incorporar factores de tráfico en los pesos de las aristas.
- Guardar los datos en una base de datos, en lugar de mantenerlos solo en memoria.

---

## Documentación técnica y diagramas

La documentación completa en formato Markdown y los diagramas vectoriales (`.svg`) se encuentran en la carpeta [`documentacion/`](documentacion/):

- [Documento Técnico Final Completo](documentacion/Documento_Tecnico_Final_Completo.md)
- [Fase 1 — Plan de Dirección del Proyecto](documentacion/Seccion_1_Plan_Direccion_Proyecto_Fase_1.md)
- [Fase 2 — Arquitectura y Modelado de TDAs](documentacion/Seccion_2_Arquitectura_y_Modelado_TDA_Fase_2.md)
- [Diagramas UML, Gantt, Dijkstra y Benchmarks (`documentacion/diagramas/`)](documentacion/diagramas/)

---

## Licencia

Proyecto académico. Su uso está limitado al contexto educativo en el que fue desarrollado.
