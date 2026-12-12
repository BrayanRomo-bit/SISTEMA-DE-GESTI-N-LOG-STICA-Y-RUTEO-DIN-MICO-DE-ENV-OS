# Especificación de Requerimientos de Software (IEEE Std 830-1998)

**Proyecto:** Sistema de Gestión Logística y Ruteo Dinámico de Envíos  
**Alcance:** Catálogo integral del sistema (módulos de recepción, almacén, despacho, auditoría, indexación, red vial, flota, ruteo Dijkstra, recorridos en vivo, JSON DRY y benchmarks)  
**Asignaturas:** Estructura de Datos (`AED-1026`) e Ingeniería de Software (`IFE-1015`) — TecNM, Informática III Semestre  
**Integrantes:** Brayan Giovanni Tovar Romo (`I25050387`, Int. A) y Kenia Aide Martínez Vallesteros (`I25050370`, Int. B)  
**Fecha de actualización:** 11 de diciembre de 2026

---

## 1. Introducción

### 1.1 Propósito
Este documento especifica de forma completa y verificable los **34 requerimientos funcionales (`RF-01..RF-34`)**, **8 requerimientos no funcionales (`RNF-01..RNF-08`)**, las máquinas de estado de pedido y vehículo, y los **20 casos de uso (`UC-01..UC-20`)** del sistema, trazados directamente contra las clases implementadas y las **101 pruebas automatizadas** en `Pruebas/ProgramaPruebas.cs`.

### 1.2 Alcance
El sistema administra el ciclo completo de un envío logístico: recepción en buffer circular, ubicación física en almacén 3D, indexación por número de guía (Tabla Hash FNV-1a y Árbol AVL), captura volumétrica (`L×A×H/5000`) o importación JSON DRY, encolado prioritario, asignación Best-Fit combinada con filtro por ruta óptima de Dijkstra, seguimiento de camiones vértice a vértice en tiempo real con descarga en destino, auditoría LIFO con reversión controlada y evaluación empírica de ordenamiento QuickSort y 4 algoritmos de búsqueda hasta 100,000 registros.

### 1.3 Definiciones
| Término | Significado |
| :--- | :--- |
| Guía | Identificador único de paquete normalizado a mayúsculas sin espacios laterales |
| Urgencia | Nivel de despacho: `Express`, `Prioritario` o `Estándar` |
| Peso volumétrico | Cálculo `Largo × Ancho × Alto / 5000`; se compara contra peso real para obtener el peso facturable |
| Pedido | Conjunto de paquetes de un cliente gobernado por la máquina de estados `TransicionesPedido` |
| Auditoría | Registro inmutable con marca temporal UTC y estados previo/nuevo en pila LIFO para reversión |
| FIFO / LIFO | Primero en entrar, primero en salir / último en entrar, primero en salir |
| AVL | Árbol binario de búsqueda auto-balanceado mediante rotaciones simples y dobles |
| Best-Fit combinado | Selección del vehículo disponible con menor residuo normalizado de peso y volumen útil (85%) |

### 1.4 Referencias
- IEEE Std 830-1998, *IEEE Recommended Practice for Software Requirements Specifications*.
- NOM-012-SCT-2-2017 (peso y dimensiones vehiculares) y LFPDPPP (minimización de datos personales).
- Guía oficial del Proyecto Integrador de Informática III (TecNM).

---

## 2. Descripción General

### 2.1 Perspectiva del Producto
Aplicación de escritorio Windows Forms en C# / .NET 10 (`net10.0-windows`) organizada en 5 pestañas operativas (`Form1`) más el modal `FormMatrizAdyacencia`. La capa `Nucleo/Contratos` expone 8 interfaces SOLID implementadas por estructuras de datos construidas desde cero en `Estructuras/` y motores puros en `Algoritmos/`.

### 2.2 Actores
| Actor | Responsabilidad |
| :--- | :--- |
| **Operador de Recepción** | Recibe paquetes en buffer, los ubica en almacén, importa lotes JSON, indexa guías y consulta ubicaciones. |
| **Despachador** | Administra red vial, matriz de adyacencia y flota; encola y asigna carga vehicular; calcula rutas Dijkstra; dirige recorridos de camiones y registra salidas de almacén. |
| **Supervisor / Analista** | Consulta inventario y antigüedad, elimina guías, revierte operaciones LIFO, audita historiales en vivo y ejecuta benchmarks 10k–100k con exportación CSV/PNG. |

### 2.3 Restricciones
- Cero colecciones de caja negra (`List`, `Dictionary`, `Queue`, `Stack`, `PriorityQueue`) en `Estructuras/` y `Algoritmos/`.
- Ejecución nativa en Windows 10/11 x64 con .NET 10.
- Operación en memoria principal con persistencia de lotes y parámetros mediante archivos JSON (`configuracion_logistica.json`, `ServicioPersistenciaJson`).

---

## 3. Requerimientos Funcionales (`RF-01` a `RF-34`)

### 3.1 Cola de Despacho Prioritario (Int. B)
| ID | Requerimiento | Criterio de Aceptación | Clase | Pruebas |
| :--- | :--- | :--- | :--- | :--- |
| **RF-01** | Encolar paquetes con su nivel de urgencia. | Tras encolar, `Cantidad` incrementa en 1 y `EstaVacia` es falso. | `ColaPrioridadDespacho.Encolar` | `COL-01` |
| **RF-02** | Despachar primero Express, luego Prioritario y al final Estándar. | Entrada mixta E1, X1, P1, X2 produce salida X1, X2, P1, E1. | `ColaPrioridadDespacho.Desencolar` | `COL-02, COL-05` |
| **RF-03** | Respetar orden FIFO dentro de un mismo nivel de urgencia. | A, B, C Express salen en orden de llegada incluso con 20,000 paquetes. | `ColaPrioridadDespacho` | `COL-03, COL-10` |
| **RF-04** | Consultar frente y listar pendientes sin retirar elementos. | `VerFrente` y `ObtenerElementosPendientes` preservan `Cantidad`. | `ColaPrioridadDespacho` | `COL-04, COL-09` |
| **RF-05** | Rechazar extracción en cola vacía con error controlado y permitir vaciado. | `InvalidOperationException` en vacía; `Limpiar` deja `Cantidad = 0`. | `ColaPrioridadDespacho` | `COL-06..08` |
| **RF-06** | Mostrar cola pendiente y contador actualizado en la interfaz. | Grupo muestra conteo y tabla lista guía, urgencia, peso/volumen y origen→destino. | `Form1.RefrescarVistaColaPendiente` | Verificación UI |

### 3.2 Auditoría y Reversión LIFO (Int. B & Int. A)
| ID | Requerimiento | Criterio de Aceptación | Clase | Pruebas |
| :--- | :--- | :--- | :--- | :--- |
| **RF-07** | Registrar en pila de auditoría asignaciones, salidas de almacén y eventos de recorrido/estado vehicular. | Apila `RegistroAuditoria` con tipo, guía/vehículo, estados y hora UTC. | `PilaAuditoria`, `AsignadorCargaVehicular`, `InventarioAlmacen`, `Form1` | `PIL-01, 08`, `ALM-05` |
| **RF-08** | Revertir la última operación devolviendo el estado anterior. | `Deshacer` retorna el más reciente (LIFO); vacía lanza `InvalidOperationException`; `Pedido.RevertirEstado` restaura estado. | `PilaAuditoria.Deshacer`, `Pedido` | `PIL-01, 02, 05`, `INT-01, 03` |
| **RF-09** | Mostrar el historial de auditoría en tiempo real sin mutar la pila y con filtro por vehículo. | `ObtenerHistorial` devuelve del más reciente al más antiguo manteniendo `Cantidad`; visible embebido en Pestaña 4. | `PilaAuditoria`, `Form1.RefrescarHistorialAuditoriaInline` | `PIL-03, 09, 10` |

### 3.3 Pedidos y Clientes (Int. B)
| ID | Requerimiento | Criterio de Aceptación | Clase | Pruebas |
| :--- | :--- | :--- | :--- | :--- |
| **RF-10** | Agrupar un número variable de paquetes dentro de un pedido de cliente. | Admite 50+ paquetes con `ArregloDinamico` y reporta `CantidadPaquetes == 50`. | `Pedido`, `ArregloDinamico` | `PED-09` |
| **RF-11** | Almacenar y validar únicamente identificador, nombre y código postal (LFPDPPP). | ID vacío o CP fuera de `1000..99999` lanzan excepción controlada. | `Cliente` | `PED-10, PED-11` |
| **RF-15** | Controlar transiciones válidas del pedido; `Entregado` y `Cancelado` son finales e irreversibles. | Saltar estados o revertir `Entregado` lanza `InvalidOperationException`. | `TransicionesPedido`, `Pedido` | `PED-01..08` |

### 3.4 Índice Dual de Paquetería (Int. B)
| ID | Requerimiento | Criterio de Aceptación | Clase | Pruebas |
| :--- | :--- | :--- | :--- | :--- |
| **RF-12** | Indexar paquetes por guía única y rechazar duplicados. | Segunda inserción de misma guía lanza `ArgumentException` sin alterar `Cantidad`. | `TablaHashPaquetes`, `ArbolBinarioBusquedaPaquetes` | `IDX-03, 04`, `ABB-03` |
| **RF-13** | Buscar y eliminar por guía normalizando mayúsculas y espacios laterales. | Guía inexistente devuelve `null` / `false` conservando las demás entradas. | `IIndiceBusquedaPaquetes` | `IDX-01, 02, 05, 06, 08`, `ABB-01, 02, 04, 05` |
| **RF-14** | Sostener desempeño en ≥10,000 guías incluso con inserción ordenada. | Hash redimensiona al 75%; AVL mantiene altura y comparaciones ≤ 20. | `TablaHashPaquetes`, `ArbolBinarioBusquedaPaquetes` | `IDX-07`, `ABB-06` |

### 3.5 Reconstrucción de Ruta, Recepción y Almacén 3D (Int. B)
| ID | Requerimiento | Criterio de Aceptación | Clase | Pruebas |
| :--- | :--- | :--- | :--- | :--- |
| **RF-16** | Reconstruir recursivamente la hoja de ruta origen→destino desde el vector de predecesores. | Produce `ALM-01 → ACO-03 → DOM-02`; origen=destino retorna un solo nodo. | `ReconstructorRutaRecursiva` | `REC-01, 02, 06` |
| **RF-17** | Informar destino inalcanzable y rechazar índices fuera de rango o ciclos en predecesores. | Sin predecesor devuelve arreglo vacío; ciclo lanza `InvalidOperationException`. | `ReconstructorRutaRecursiva` | `REC-03..05` |
| **RF-18** | Recibir paquetes en buffer circular estático FIFO con control de flujo. | Con capacidad 3, el 4.º paquete devuelve `false`; `Extraer` reutiliza ranuras en $O(1)$. | `BufferRecepcionCircular` | `BUF-01..08` |
| **RF-19** | Asignar ubicación física libre `Zona-Pasillo-Nivel` en malla 3D. | En almacén 2×2×2 asigna `A-01-1`, `A-01-2`; lleno rechaza. | `InventarioAlmacen`, `UbicacionAlmacen` | `ALM-01, ALM-02` |
| **RF-20** | Consultar ubicación por guía y contenido de una ubicación física. | Guía inexistente devuelve `null`; formato inválido se rechaza. | `InventarioAlmacen` | `ALM-03, ALM-04` |
| **RF-21** | Registrar salida de almacén, liberar posición y auditarla automáticamente. | Celda queda disponible y se apila evento en `PilaAuditoria`. | `InventarioAlmacen.RegistrarSalida` | `ALM-05` |
| **RF-22** | Alertar paquetes cuya antigüedad supere un umbral en minutos. | Con umbral 60 min reporta 120 min y excluye 10 min. | `InventarioAlmacen.PaquetesConAntiguedadMayorA` | `ALM-06` |

### 3.6 Red Logística, Flota, Dijkstra, Volumetría, Transportes y Benchmarks (Int. A & Integración)
| ID | Requerimiento | Criterio de Aceptación | Clase | Pruebas |
| :--- | :--- | :--- | :--- | :--- |
| **RF-23** | Administrar nodos (`AlmacenCentral`, `CentroAcopio`, `DomicilioEntrega`) y aristas ponderadas bidireccionales/dirigidas. | Rechaza auto-lazos y pesos ≤ 0; `EliminarNodo` purga aristas incidentes. | `GrafoPonderadoLogistico` | `GRA-01..02` |
| **RF-24** | Registrar, consultar, descargar y eliminar vehículos de flota con origen válido solo en Almacén o Acopio. | Impide ID duplicado y origen en domicilio; libera memoria en `Dispose`. | `GestorFlotaVehicular`, `VehiculoFlota`, `Form1` | `DRY-04`, UI |
| **RF-25** | Calcular ruta mínima por Dijkstra con traza iteración por iteración, limpieza de ruta y alerta visual de grafo no conexo (`DOM-ISL`). | `ALM-01→DOM-02` = 560.0 km; nodo aislado muestra alerta roja y fila `FIN` con `∞`. | `MotorDijkstra`, `Form1` | `DIJ-01..03` |
| **RF-26** | Asignar paquetes por Best-Fit combinado (kg y 85% vol. útil) soportando 4 prioridades (`PrioridadReparto`) y filtro opcional por ruta Dijkstra. | Retiene paquetes fuera de ruta; rechaza excesos como `PENDIENTE` sin corromper carga. | `AsignadorCargaVehicular` | `ASI-01..02`, `DRY-05`, `PRI-01..02` |
| **RF-27** | Ordenar lotes masivos con QuickSort por `PesoKg`, `CodigoPostal` o `Urgencia`. | Verificado en vacío, 1 elemento, inversos, 100% duplicados y 100,000 registros. | `OrdenadorQuickSort` | `QKS-01..04` |
| **RF-28** | Ejecutar banco empírico asíncrono (10k, 50k, 100k registros) midiendo tiempo real, CPU, comparaciones, intercambios, ratio y memoria, y exportar CSV. | No congela UI, muestra progreso y genera CSV con 9 columnas válidas. | `BancoPruebasRendimiento`, `Form1` | `BMK-01` |
| **RF-29** | Capturar cajas `L×A×H` cm (máx. 240 cm y 1,000 kg), calcular peso volumétrico `L×A×H/5000`, base de cobro y validar origen solo desde Almacén/Acopio (`origen != destino`). | Rechaza excesos de peso/lado; vista previa en vivo en Pestaña 3. | `PaqueteEnvio`, `Form1` | `VOL-01..02`, `DRY-06` |
| **RF-30** | Consolidar lotes masivos en múltiples viajes sobre camiones estándar 3t/5t/20t al 85% de volumen útil. | Distribuye 5,000 cajas en viajes secuenciales sin exceder límites de peso ni volumen útil. | `PlanificadorViajesDespacho` | `VOL-03..05` |
| **RF-31** | Editar vértices/aristas con clic directo en el mapa GDI+ y editar la matriz de adyacencia en vivo (`∞`/`-` desconecta arista). | Cambios en matriz o mapa recalculan Dijkstra y redibujan inmediatamente. | `FormMatrizAdyacencia`, `RenderizadorGrafo`, `Form1` | `MAT-01..02` |
| **RF-32** | Cargar parámetros de negocio desde `configuracion_logistica.json` sin magic numbers e importar/exportar paquetes JSON con deduplicación parcial. | Inserta paquetes válidos nuevos y omite duplicados e inválidos con resumen detallado. | `ConfiguracionLogistica`, `ServicioPersistenciaJson` | `DRY-01..03` |
| **RF-33** | Gestionar transportes en Pestaña 4 con estados `Disponible`/`EnRuta`/`EnReparacion`, ruta multidestino sin retroceso, avance manual o `Auto (1s)`, descarga automática en destino y limpieza de rastro al retornar. | Bloquea carga fuera de patio; elimina destinos de paso ya visitados; actualiza mapa e historiales en tiempo real. | `VehiculoFlota`, `PlanificadorViajesDespacho`, `Form1` | `DRY-04`, `RUT-01..02` |
| **RF-34** | Comparar en Pestaña 5 los 4 métodos de búsqueda (`Secuencial`, `Binaria`, `ABB/AVL`, `Hash`) simultánea o individualmente, graficar con escala `log10` automática y exportar la gráfica en PNG. | Despliega tabla comparativa, resumen ejecutivo y guarda imagen `1200×820` PNG. | `BancoPruebasRendimiento`, `RenderizadorGraficaBenchmark`, `Form1` | `BMK-01` |

---

## 4. Requerimientos No Funcionales (`RNF-01` a `RNF-08`)

| ID | Categoría | Especificación | Verificación |
| :--- | :--- | :--- | :--- |
| **RNF-01** | Restricción de diseño | Todas las estructuras en `Estructuras/` y algoritmos en `Algoritmos/` se implementan desde cero sin colecciones de caja negra. | Auditoría directa del código fuente |
| **RNF-02** | Rendimiento | Cola de prioridad $O(\log n)$ / frente $O(1)$; Dijkstra $O((V+E)\log V)$. | `COL-10` (20,000), `DIJ-01..03` |
| **RNF-03** | Rendimiento | Índice Hash $O(1)$ promedio, AVL y Binaria $O(\log n)$ garantizado, QuickSort $O(n \log n)$ promedio hasta 100k registros. | `IDX-07`, `ABB-06`, `BancoPruebasRendimiento` |
| **RNF-04** | Gestión de memoria | Toda estructura dinámica implementa `IDisposable`, desvincula referencias (`Array.Clear` / `null`) y lanza `ObjectDisposedException` tras cierre. | `PIL-06..07`, `BUF-07`, `ABB-07`, `ALM-07`, `GRA-02` |
| **RNF-05** | Robustez | Entradas inválidas, grafos no conexos y ciclos producen excepciones o alertas controladas sin corrupción de datos. | `COL-06`, `PIL-02`, `PED-03..04`, `REC-05`, `DIJ-02` |
| **RNF-06** | Mantenibilidad | Arquitectura en capas con 8 interfaces SOLID (DIP/ISP) y configuración centralizada DRY. | Revisión de `Nucleo/Contratos/` y `DRY-01..06` |
| **RNF-07** | Portabilidad | Compila y opera nativamente en Windows 10/11 x64 sobre .NET 10 (`0` errores, `0` advertencias). | `dotnet build -c Release` |
| **RNF-08** | Privacidad y Normativa | Minimización de datos personales (LFPDPPP) y límites de carga/volumetría (NOM-012-SCT-2-2017). | Revisión de `Cliente`, `PaqueteEnvio`, `VehiculoFlota` |

---

## 5. Máquinas de Estado (`RF-15` y `RF-33`)

![Ciclo de vida del pedido](docs/diagramas/Diagrama_Estados_Pedido.svg)

![Ciclo de estados del vehículo](docs/diagramas/Diagrama_Estados_Vehiculo.svg)

---

## 6. Especificación de Casos de Uso (`UC-01` a `UC-20`)

![Diagrama de Casos de Uso](docs/diagramas/Diagrama_Casos_Uso_Fase1.svg)

| ID | Caso de Uso | Actor Principal | RF Asociados | Clase(s) Principal(es) | Disponible en UI |
| :--- | :--- | :--- | :--- | :--- | :--- |
| UC-01 | Recibir paquete en buffer circular | Operador de recepción | RF-18 | `BufferRecepcionCircular` | Suite (`BUF-01..08`) |
| UC-02 | Ubicar paquete en almacén 3D | Operador de recepción | RF-19 | `InventarioAlmacen` | Suite (`ALM-01..02`) |
| UC-03 | Consultar ubicación e inventario | Operador, Supervisor | RF-20 | `InventarioAlmacen` | Suite (`ALM-03..04`) |
| UC-04 | Registrar salida de almacén | Despachador | RF-21 | `InventarioAlmacen` | Suite (`ALM-05`) |
| UC-05 | Alertar antigüedad en almacén | Supervisor | RF-22 | `InventarioAlmacen` | Suite (`ALM-06`) |
| UC-06 | Encolar paquete con volumetría | Despachador | RF-01..06, RF-29 | `ColaPrioridadDespacho`, `PaqueteEnvio` | Pestaña 3 |
| UC-07 | Asignar carga Best-Fit y filtro ruta | Despachador | RF-02, RF-07, RF-26 | `AsignadorCargaVehicular` | Pestaña 3 |
| UC-08 | Gestionar ciclo de vida del pedido | Despachador | RF-10, RF-11, RF-15 | `Pedido`, `TransicionesPedido` | Suite (`PED-01..11`) |
| UC-09 | Calcular ruta Dijkstra y hoja de ruta | Despachador | RF-16, RF-17, RF-25 | `MotorDijkstra`, `ReconstructorRutaRecursiva` | Pestaña 2 |
| UC-10 | Indexar paquete por guía (Hash/AVL) | Operador de recepción | RF-12, RF-14 | `TablaHashPaquetes`, `ArbolBinarioBusquedaPaquetes` | Pestaña 3 / 5 / Suite |
| UC-11 | Buscar paquete por número de guía | Operador, Despachador | RF-13 | Ambos índices | Pestaña 5 / Suite |
| UC-12 | Eliminar guía del índice activo | Supervisor | RF-13 | Ambos índices | Suite (`IDX`, `ABB`) |
| UC-13 | Registrar evento en pila auditoría | Sistema (`<<include>>`) | RF-07 | `PilaAuditoria` | Automático |
| UC-14 | Revertir última operación (LIFO) | Supervisor | RF-08 | `PilaAuditoria`, `Pedido` | Suite (`PIL`, `INT`) |
| UC-15 | Consultar historiales en tiempo real | Supervisor | RF-09 | `PilaAuditoria`, `Form1` | Pestaña 4 (embebido) |
| UC-16 | Administrar nodos, aristas y flota | Despachador | RF-23, RF-24 | `GrafoPonderadoLogistico`, `GestorFlotaVehicular` | Pestaña 1 |
| UC-17 | Ejecutar benchmark 4 métodos y exportar CSV/PNG | Supervisor / Analista | RF-27, RF-28, RF-34 | `BancoPruebasRendimiento`, `RenderizadorGraficaBenchmark` | Pestaña 5 |
| UC-18 | Editar grafo por clic y matriz de adyacencia | Despachador | RF-31 | `FormMatrizAdyacencia`, `RenderizadorGrafo` | Pestaña 2 + Modal |
| UC-19 | Dirigir recorridos de transportes por vértice en mapa | Despachador | RF-30, RF-33 | `VehiculoFlota`, `PlanificadorViajesDespacho` | Pestaña 4 |
| UC-20 | Importar/exportar lotes JSON DRY con deduplicación | Operador / Despachador | RF-32 | `ServicioPersistenciaJson`, `ConfiguracionLogistica` | Pestaña 3 |
