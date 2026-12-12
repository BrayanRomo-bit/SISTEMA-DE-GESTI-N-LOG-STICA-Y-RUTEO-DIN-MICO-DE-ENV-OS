# Sistema de Gestión Logística y Ruteo Dinámico de Envíos

Aplicación de escritorio en **C# / .NET 10 (Windows Forms x64)** para administrar redes de distribución, flota vehicular estándar (3t, 5t y 20t), recepción y despacho priorizado con volumetría (`L×A×H/5000`), cálculo de rutas mínimas con Dijkstra, seguimiento de camiones vértice a vértice en tiempo real, auditoría LIFO y banco empírico de rendimiento hasta **100,000 registros**.

Proyecto Integrador de Ingeniería en Informática (III Semestre) — **Tecnológico Nacional de México**, evaluando **Estructura de Datos (`AED-1026`)** e **Ingeniería de Software (`IFE-1015`)**.

| Integrante | Rol Principal | Matrícula | GitHub |
| :--- | :--- | :---: | :--- |
| **Brayan Giovanni Tovar Romo** *(Int. A)* | Arquitectura SOLID/DRY, Gestión, Estructuras Dinámicas, Dijkstra, Flota, Recorridos y Benchmarks | `I25050387` | `@BrayanRomo-bit` |
| **Kenia Aide Martínez Vallesteros** *(Int. B)* | Catálogo IEEE 830, Casos de Uso, Cola de Prioridad (Heap), Pila Auditoría, Hash/AVL, Buffer, Almacén y Suite Base QA | `I25050370` | `@kniaaide` |

**Estado verificado (11 de diciembre de 2026):** `0 errores`, `0 advertencias` (.NET 10 Release x64) · **101 / 101 pruebas aprobadas** · **5 pestañas integradas** · **11 diagramas vectoriales en [`docs/diagramas/`](docs/diagramas/)**.

---

## Características Principales

- **Red logística y flota estándar (`Pestaña 1`):** alta y baja de nodos (`AlmacenCentral`, `CentroAcopio`, `DomicilioEntrega`), aristas ponderadas bidireccionales/dirigidas (distancia, tiempo y peaje), validación de origen exclusivo en almacén o centro de acopio, y flota configurada por JSON (3t, 5t y Tráiler 20t con 85% de volumen útil).
- **Mapa interactivo y matriz editable (`Pestaña 2`):** edición directa de vértices y conexiones haciendo clic sobre el mapa GDI+ (clic izquierdo selecciona vértice, clic derecho o `Shift + clic` elige destino para conectar/desconectar) y modal **`FormMatrizAdyacencia`** para modificar pesos o desconectar aristas con `-`/`∞` recalculando Dijkstra al instante.
- **Ruteo óptimo Dijkstra y control de grafo no conexo (`Pestaña 2`):** cálculo en $O((V+E)\log V)$ con `ColaMinimaInterna` y `ReconstructorRutaRecursiva`, traza tabular paso a paso, botón **Limpiar Ruta** y detección visual de nodos inalcanzables (**Agregar Nodo No Conexo `DOM-ISL`** con banner rojo y fila `FIN` de distancia `∞`).
- **Despacho priorizado, volumetría y JSON DRY (`Pestaña 3`):** captura de cajas `L×A×H` cm (máx. 240 cm y 1,000 kg) con vista previa de volumen y peso volumétrico (`L×A×H/5000`), importación/exportación JSON genérica con deduplicación parcial por Tabla Hash, 4 criterios de reparto (`UrgenciaFifo`, `UrgenciaYMayorPeso`, `UrgenciaYMayorVolumen`, `PesoYVolumenCombinado`), filtro opcional *Solo paquetes de ruta Dijkstra* y asignación Best-Fit combinada (kg + m³).
- **Transportes y recorridos en tiempo real (`Pestaña 4`):** vista unificada con mapa en vivo, construcción de rutas multidestino sin retroceso inmediato ni paradas redundantes (`PlanificadorViajesDespacho.ConstruirRutaVertices`), estados `Disponible` / `EnRuta` / `EnReparacion`, avance manual (**Avanzar Vértice**) o automático (**Auto 1s**), descarga automática de paquetes al llegar a su destino, rastro verde por vértice, limpieza de rastro al retornar a base e **Historiales en Tiempo Real** embebidos (*Auditoría y Recorridos* con filtro por vehículo y *Bitácora de Asignación*).
- **Ordenamiento y Benchmarks 10k–100k (`Pestaña 5`):** QuickSort in-place (Hoare + mediana de tres + eliminación de recursión de cola) por `PesoKg`, `CodigoPostal` o `Urgencia`, y contraste en vivo de **4 métodos de búsqueda** (`Secuencial O(n)`, `Búsqueda Binaria O(log n)`, `Árbol AVL O(log n)` y `Tabla Hash FNV-1a O(1)`), con barra de progreso asíncrona, gráfica GDI+ con **escala `log10` automática** y exportación a **CSV** y **PNG**.
- **Módulos de recepción, pedidos y almacén 3D (Núcleo + Suite QA):** `BufferRecepcionCircular` de memoria fija $O(1)$, malla `InventarioAlmacen` (`Zona-Pasillo-Nivel`) con salida auditada y alerta por antigüedad, y ciclo de vida `Pedido` / `Cliente` / `TransicionesPedido` con minimización de datos (LFPDPPP).

---

## Requisitos, Instalación y Ejecución

- **Requisitos:** Windows 10 u 11 (x64) y **.NET 10 SDK** (o Visual Studio 2022/2026 con *Desarrollo de escritorio de .NET*). Sin dependencias externas fuera del SDK estándar.

```powershell
git clone https://github.com/BrayanRomo-bit/SISTEMA-DE-GESTI-N-LOG-STICA-Y-RUTEO-DIN-MICO-DE-ENV-OS.git
cd SISTEMA-DE-GESTI-N-LOG-STICA-Y-RUTEO-DIN-MICO-DE-ENV-OS

# Compilar y ejecutar la aplicación WinForms
dotnet build "SISTEMA DE GESTIÓN LOGÍSTICA/SISTEMA DE GESTIÓN LOGÍSTICA.csproj" -c Release
dotnet run --project "SISTEMA DE GESTIÓN LOGÍSTICA/SISTEMA DE GESTIÓN LOGÍSTICA.csproj" -c Release

# Ejecutar la suite unificada de 101 pruebas automatizadas
dotnet run --project "Pruebas/Pruebas.csproj" -c Release
```

Desde Visual Studio, abre `SISTEMA DE GESTIÓN LOGÍSTICA.slnx` y presiona **F5**.

---

## Uso de la Interfaz (5 Pestañas)

1. **`1. Red Logística y Flota`:** Alta/baja de nodos y aristas ponderadas, registro de vehículos (con origen validado únicamente en Almacén o Centro de Acopio) y botón **Restaurar Red Base**.
2. **`2. Ruteo Óptimo (Dijkstra)`:** Selección de origen/destino, **Calcular Ruta Óptima**, **Limpiar Ruta**, **Agregar Nodo No Conexo (`DOM-ISL`)**, edición interactiva de vértices y conexiones mediante clics sobre el mapa, y **Editar Matriz Adyacencia** (`FormMatrizAdyacencia`).
3. **`3. Asignación de Carga`:** Captura de paquetes `L×A×H` con vista previa volumétrica, **Cargar Lote Demo**, **Importar JSON** (con deduplicación parcial), **Exportar JSON**, selector de `PrioridadReparto`, filtro *Solo paquetes de ruta Dijkstra*, **Asignar Carga**, **Vaciar Vehículos** y acceso directo **Gestionar Recorridos en Mapa ->**.
4. **`4. Transportes y Recorridos`:** Mapa en tiempo real con insignias de camiones, rastro verde de vértices visitados, **Enviar a Ruta**, **Avanzar Vértice**, **Auto (1s)**, **Completar / Regresar**, **Reparación / Disp.** y panel inferior de **Historiales en Tiempo Real** (*Auditoría y Recorridos* filtrable por vehículo seleccionado y *Bitácora de Asignación*).
5. **`5. Ordenamiento y Benchmarks`:** Selector de criterio QuickSort (`PesoKg`, `CodigoPostal`, `Urgencia`), selector de búsqueda (`Todos (Binaria + ABB + Hash)`, `Tabla Hash O(1)`, `Búsqueda Binaria O(log n)` o `Árbol Binario (ABB) O(log n)`), **Ejecutar Benchmark Completo**, **Exportar CSV** y **Exportar PNG**.

---

## Arquitectura, Diagramas UML y Flujos del Sistema

Todos los diagramas vectoriales en formato `.svg` residen en [`docs/diagramas/`](docs/diagramas/) (sincronizados también en [`documentacion/diagramas/`](documentacion/diagramas/)) y están integrados en el [Reporte Técnico Final](docs/Reporte_Tecnico_Final.md).

### Arquitectura en Capas y Paquetes (SOLID / DRY)

![Diagrama de Paquetes y Arquitectura](docs/diagramas/Diagrama_Paquetes_Fase2.svg)

### Diagrama de Clases del Dominio y Contratos Abstractos

![Diagrama de Clases UML](docs/diagramas/Diagrama_Clases_Dominio_Fase2.svg)

### Diagramas de Flujo Operativo y Algorítmico

![Diagrama de Flujos del Sistema](docs/diagramas/Diagrama_Flujos_Sistema.svg)

### Casos de Uso (`UC-01..UC-20`) y Máquinas de Estado

![Diagrama de Casos de Uso](docs/diagramas/Diagrama_Casos_Uso_Fase1.svg)

![Máquina de Estados del Pedido](docs/diagramas/Diagrama_Estados_Pedido.svg)

![Máquina de Estados del Vehículo](docs/diagramas/Diagrama_Estados_Vehiculo.svg)

### Planificación (Gantt) y Gestión de Memoria Principal

![Diagrama de Gantt](docs/diagramas/Diagrama_Gantt_Fase1.svg)

![Organización de Memoria Principal y Buffers](docs/diagramas/Diagrama_Memoria_Buffers_Fase2.svg)

### Topología de la Red Logística y Ruteo Óptimo Dijkstra

![Grafo de Ruta Óptima Dijkstra y Nodo No Conexo](docs/diagramas/Grafo_Ruta_Dijkstra.svg)

---

## Estructura del Proyecto

```text
SISTEMA-DE-GESTI-N-LOG-STICA-Y-RUTEO-DIN-MICO-DE-ENV-OS/
├── .gitignore
├── README.md
├── Catalogo_Requerimientos_IEEE830.md        Catálogo IEEE 830 sincronizado (34 RF, 8 RNF, 20 UC)
├── SISTEMA DE GESTIÓN LOGÍSTICA.slnx
├── docs/                                     Documentación técnica final y diagramas vectoriales
│   ├── Reporte_Tecnico_Final.md              Reporte técnico completo (IFE-1015 + AED-1026)
│   ├── Catalogo_Requerimientos_IEEE830.md    Especificación formal IEEE 830
│   └── diagramas/                            11 diagramas vectoriales SVG actualizados
├── documentacion/                            Secciones por fase y respaldo sincronizado de diagramas
├── Pruebas/                                  Suite unificada de pruebas (101/101 aprobadas)
│   ├── Pruebas.csproj
│   └── ProgramaPruebas.cs
└── SISTEMA DE GESTIÓN LOGÍSTICA/             Aplicación principal WinForms (.NET 10)
    ├── Program.cs
    ├── Form1.cs · Form1.Designer.cs · Form1.resx
    ├── configuracion_logistica.json          Parámetros externos sin magic numbers (DRY)
    ├── datos_ejemplo_paquetes.json           Lote de prueba para importación JSON
    ├── Algoritmos/                           MotorDijkstra, OrdenadorQuickSort, BuscadorSecuencialYBinario, ReconstructorRutaRecursiva
    ├── Estructuras/                          TDAs desde cero con IDisposable (sin cajas negras)
    │   ├── ListaDinamicaEnlazada.cs · NodoListaDinamica.cs
    │   ├── ArregloDinamico.cs
    │   ├── ColaMinimaInterna.cs              Montículo mínimo de struct para Dijkstra
    │   ├── GrafoPonderadoLogistico.cs        Listas de adyacencia + proyección/edición matricial
    │   ├── ColaPrioridadDespacho.cs          Montículo binario con desempate FIFO
    │   ├── PilaAuditoria.cs                  Pila LIFO con reversión e historial
    │   ├── BufferRecepcionCircular.cs        Buffer estático de capacidad fija O(1)
    │   ├── TablaHashPaquetes.cs              Índice Hash FNV-1a con rehash al 75%
    │   ├── ArbolBinarioBusquedaPaquetes.cs   Índice Árbol AVL auto-balanceado
    │   └── InventarioAlmacen.cs              Malla 3D Zona-Pasillo-Nivel
    ├── Nucleo/
    │   ├── Contratos/                        8 interfaces SOLID (DIP / ISP)
    │   └── Modelos/                          Entidades, volumetría, EstadoVehiculo, PrioridadReparto, ConfiguracionLogistica
    ├── Servicios/                            GestorFlota, AsignadorCarga, PlanificadorViajes, PersistenciaJson, BancoPruebas, ProveedorEscenario
    └── Visualizacion/                        RenderizadorGrafo, RenderizadorGraficaBenchmark, FormMatrizAdyacencia
```

---

## Complejidad Algorítmica y Resultados Empíricos Reales

### Complejidad Teórica Verificada

| Operación / Estructura | Complejidad Temporal | Complejidad Espacial |
| :--- | :---: | :---: |
| `GrafoPonderadoLogistico` (recorrido / adyacencias) | $O(V + E)$ | $O(V + E)$ |
| `MotorDijkstra` con `ColaMinimaInterna` | $O((V + E)\log V)$ | $O(V)$ |
| `OrdenadorQuickSort` (Hoare + mediana de tres, promedio) | $O(n \log n)$ | $O(\log n)$ pila |
| `ColaPrioridadDespacho` (`Encolar` / `Desencolar` / `VerFrente`) | $O(\log n)$ / $O(1)$ | $O(n)$ |
| `PilaAuditoria` (`Registrar` / `Deshacer` / `VerCima`) | $O(1)$ | $O(n)$ |
| `BufferRecepcionCircular` (`Recibir` / `Extraer`) | $O(1)$ | $O(C)$ fija |
| `TablaHashPaquetes` (FNV-1a, búsqueda/inserción) | $O(1)$ promedio | $O(n)$ |
| `ArbolBinarioBusquedaPaquetes` (AVL) | $O(\log n)$ garantizado | $O(n)$ |
| `BuscadorSecuencialYBinario` (Binaria vs. Secuencial) | $O(\log n)$ vs. $O(n)$ | $O(1)$ |

### Mediciones Reales (.NET 10 Release x64 — 11 de diciembre de 2026)

- **QuickSort en 100,000 registros:** **82.22 ms** (*PesoKg*, ratio 1.44×), **64.58 ms** (*Código Postal*, ratio 1.44×) y **59.22 ms** (*Urgencia*, ratio 1.32×), todos verificados al 100% con `EstaOrdenado`.
- **Búsqueda en 100,000 guías (mediana de 5 corridas × 500 consultas):** Secuencial **450.654 ms** (51,726 comp./consulta) frente a Búsqueda Binaria **0.359 ms** (**1,255.3×**), Árbol AVL **0.459 ms** (**981.8×**) y Tabla Hash FNV-1a **0.128 ms** (**3,520.7×**, 1.18 comp./consulta).
- **Ruta base `ALM-01 → DOM-02`:** `ALM-01 → ACO-03 → DOM-02`, **560.0 km** y **480.0 min** estimados.

![Gráfica Benchmark QuickSort](docs/diagramas/Grafica_Benchmark_QuickSort_Final.svg)

![Gráfica Benchmark Búsqueda 4 Métodos](docs/diagramas/Grafica_Benchmark_Busqueda_Final.svg)

---

## Suite Unificada de Pruebas (`101 / 101` Aprobadas)

| Grupo | Módulo Evaluado | Pruebas | Estado |
| :--- | :--- | :---: | :---: |
| `COL-01..10` | Cola de prioridad de despacho (incl. estrés 20,000) | 10 | 10/10 |
| `PIL-01..10` | Pila de auditoría LIFO (incl. estrés 10,000 y `Dispose`) | 10 | 10/10 |
| `IDX-01..10` | Índice por tabla hash FNV-1a (rehash 75% y 1,000 guías) | 10 | 10/10 |
| `ABB-01..07` | Índice por árbol AVL (rotaciones y 10,000 guías ordenadas) | 7 | 7/7 |
| `REC-01..06` | Reconstructor recursivo de ruta y detección de ciclos | 6 | 6/6 |
| `PED-01..11` | Pedidos, clientes (LFPDPPP) y máquina de transiciones | 11 | 11/11 |
| `BUF-01..08` | Buffer de recepción circular con control de flujo | 8 | 8/8 |
| `ALM-01..07` | Inventario de almacén 3D (`Zona-Pasillo-Nivel`) | 7 | 7/7 |
| `INT-01..03` | Flujos integrados extremo a extremo entre módulos | 3 | 3/3 |
| `GRA / DIJ / ASI / QKS` | Casos límite de grafo, Dijkstra (`DOM-ISL`), asignación y QuickSort | 11 | 11/11 |
| `VOL-01..05` | Volumetría `L×A×H/5000`, límites 1,000 kg/240 cm y multi-viaje 5,000 cajas | 5 | 5/5 |
| `DRY-01..06` | `configuracion_logistica.json`, JSON DRY, `EstadoVehiculo` y filtro de ruta | 6 | 6/6 |
| `MAT / PRI` | Matriz de adyacencia editable y prioridades peso/volumen | 4 | 4/4 |
| `RUT-01..02` | Rutas multidestino por vértices sin paradas redundantes ni retroceso | 2 | 2/2 |
| `BMK-01` | Suite comparativa completa de 4 búsquedas, resumen ejecutivo y CSV | 1 | 1/1 |
| **Total** | **Suite única `Pruebas/ProgramaPruebas.cs`** | **101** | **101 / 101** |

---

## Limitaciones Actuales y Trabajo Futuro

- **Red sin tráfico en vivo:** las distancias y tiempos se editan manualmente en el mapa o vía `FormMatrizAdyacencia`; a futuro se inyectará un proveedor de tráfico detrás de `IGrafoPonderado` (DIP).
- **Persistencia en RAM con respaldo JSON:** los lotes y parámetros se persisten en JSON (`ServicioPersistenciaJson`, `configuracion_logistica.json`); a futuro se conectará una base de datos SQLite / SQL Server.
- **Heurística multidestino vs. VRP exacto:** `ConstruirRutaVertices` ya evita paradas ya visitadas y retrocesos inmediatos; a futuro se puede extender con búsqueda local 2-opt sobre `IAlgoritmoRuteo`.
- **Visualización de almacén 3D y enlace directo con `Pedido`:** `InventarioAlmacen` y `Pedido.CambiarEstado(Entregado)` están verificados en la suite (`ALM-01..07`, `PED-01..11`) y pueden exponerse como pestaña adicional en la UI reutilizando los contratos existentes.

---

## Documentación Técnica Completa

- [Reporte Técnico Final Completo (`docs/Reporte_Tecnico_Final.md`)](docs/Reporte_Tecnico_Final.md)
- [Catálogo Formal de Requerimientos IEEE 830 (`docs/Catalogo_Requerimientos_IEEE830.md`)](docs/Catalogo_Requerimientos_IEEE830.md)
- [Galería de los 11 Diagramas Vectoriales (`docs/diagramas/`)](docs/diagramas/)
- [Respaldo por fases (`documentacion/`)](documentacion/)

---

## Licencia

Proyecto académico desarrollado para el Tecnológico Nacional de México. Su uso está limitado al contexto educativo en el que fue creado.
