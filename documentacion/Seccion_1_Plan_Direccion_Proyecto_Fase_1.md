# Sección 1 del Reporte Técnico: Plan de Dirección de Proyecto (Fase 1)

**Proyecto Integrador:** Sistema de Gestión Logística y Ruteo Dinámico de Envíos  
**Institución:** Tecnológico Nacional de México — Ingeniería en Informática (III Semestre)  
**Asignaturas evaluadas:** Estructura de Datos (`AED-1026`) y Fundamentos / Ingeniería de Software (`IFE-1015`)  
**Integrante A (Lead de Arquitectura, Algoritmos de Ruteo & Gestión):** Brayan Giovanni Tovar Romo — Matrícula: `I25050387`  
**Integrante B (Lead de Gestión de Datos, Despacho & Aseguramiento de Calidad):** Kenia Aide Martínez Vallesteros — Matrícula: `I25050370`  
**Repositorio Central:** https://github.com/BrayanRomo-bit/SISTEMA-DE-GESTI-N-LOG-STICA-Y-RUTEO-DIN-MICO-DE-ENV-OS  
**Fecha:** Diciembre de 2026

---

## 1. Resumen Ejecutivo y Diagnóstico del Proyecto

El **Sistema de Gestión Logística y Ruteo Dinámico de Envíos** surge como solución integral a las deficiencias operativas de centros de distribución regionales que administran la recepción de paquetería, el control de inventario en almacén, la asignación de carga vehicular y la planificación de rutas de entrega de forma empírica o mediante hojas de cálculo aisladas. La ausencia de estructuras de datos especializadas y de algoritmos formales de optimización ocasiona sobrecostos en combustible, cuellos de botella en la localización de guías, despachos que omiten niveles de urgencia y riesgo de incumplimiento en los límites reglamentarios de carga.

Para atender la problemática de forma integral, el equipo dividió responsabilidades manteniendo un acoplamiento estricto por contratos abstractos bajo principios **SOLID** y programación de estructuras desde cero (sin colecciones de caja negra como `List<T>`, `Dictionary<K,V>` o `PriorityQueue<T,P>`):

- **Bloque Integrante A (Arquitectura, Ruteo y Gestión):** Dirección del proyecto, modelado arquitectónico UML, contenedores dinámicos base (`ListaDinamicaEnlazada<T>`, `ArregloDinamico<T>`, `ColaMinimaInterna`), red de distribución con `GrafoPonderadoLogistico`, motor de rutas mínimas `MotorDijkstra`, gestión de flota (`GestorFlotaVehicular`, `AsignadorCargaVehicular`), ordenamiento masivo `OrdenadorQuickSort`, banco empírico 10k–100k (`BancoPruebasRendimiento`) e interfaz WinForms diseñada en `Form [Design]`.
- **Bloque Integrante B (Datos, Despacho y Calidad):** Levantamiento IEEE 830 y casos de uso, recepción con flujo controlado (`BufferRecepcionCircular`), malla física de ubicaciones (`InventarioAlmacen`, `UbicacionAlmacen`), indexación dual por guía (`TablaHashPaquetes` FNV-1a y `ArbolBinarioBusquedaPaquetes` AVL), despacho priorizado estable (`ColaPrioridadDespacho`), auditoría y reversión LIFO (`PilaAuditoria`, `FormHistorialAuditoria`), reconstrucción recursiva de rutas (`ReconstructorRutaRecursiva`), modelo de pedidos/clientes (`Pedido`, `Cliente`, `TransicionesPedido`) y suite automatizada de **72 pruebas unitarias y de integración**.

> **Estado actual verificado del sistema integrado (11-Dic-2026):** Tras la fusión e integración final en la rama `main` del repositorio, la solución compila con **0 errores y 0 advertencias** en .NET 10 Release, opera sus **cinco pestañas** visuales de forma interactiva y aprueba **101 de 101 pruebas automatizadas** en la suite de consola `Pruebas/`.

---

## 2. Estudio Integral de Viabilidad (Actividades Integrante A)

### 2.1 Viabilidad Técnica
- **Plataforma y lenguaje:** Desarrollado en **C# 14 / .NET 10 (Windows Forms x64)**, entorno multi-herramienta gratuito, estable y soportado de forma nativa en Windows 10/11 con requerimientos mínimos de hardware (CPU 2 núcleos, 8 GB RAM, 500 MB en disco).
- **Cero dependencias externas de caja negra:** Todas las estructuras lineales y no lineales —lista enlazada, arreglo dinámico, buffer circular, cola de prioridad en montículo binario, pila de auditoría, tabla hash con encadenamiento, árbol AVL y grafo ponderado por listas de adyacencia— fueron construidas desde cero en el código fuente, garantizando portabilidad, control total de memoria (`IDisposable`) y eliminación de costos por licencias de motores o librerías comerciales.
- **Arquitectura desacoplada para integración:** La capa `Nucleo/Contratos` define ocho interfaces (`IGrafoPonderado`, `IAlgoritmoRuteo`, `IColaPrioridadDespacho`, `IPilaAuditoria`, `IIndiceBusquedaPaquetes`, `IReconstructorRuta`, `IOrdenadorPaquetes` e `IAsignadorCarga`) que permitieron integrar el reconstructor recursivo, la cola de prioridad, la pila de auditoría y la tabla hash del Integrante B sin refactorizaciones destructivas en la interfaz gráfica ni en los servicios.

### 2.2 Viabilidad Operativa
- **Interfaz visual limpia y estructurada:** La aplicación `Form1` organiza la operación en cinco pestañas dedicadas (*1. Red Logística y Flota*, *2. Ruteo Óptimo Dijkstra*, *3. Asignación de Carga*, *4. Transportes y Recorridos* con historiales embebidos en vivo y *5. Ordenamiento y Benchmarks*) más la ventana modal editable `FormMatrizAdyacencia`.
- **Eliminación de errores operativos frecuentes:** El sistema valida automáticamente pesos/volúmenes máximos por vehículo (`VehiculoFlota.PuedeCargar`), controla el orden estricto Express → Prioritario → Estándar respetando FIFO dentro de cada nivel, impide transiciones ilegales de estado en pedidos (por ejemplo, revertir un pedido `Entregado`) y detecta destinos inalcanzables en grafos no conexos.
- **Adopción y capacitación:** El tiempo de inducción requerido para operadores y despachadores es menor a 2 horas, sin necesidad de conocimientos de programación.

### 2.3 Viabilidad Legal y Normativa
- **Licenciamiento de herramientas:** El SDK de .NET 10 y las bibliotecas estándar utilizadas operan bajo licencia abierta **MIT**; el código propio del equipo es versionado en GitHub sin infracción de propiedad intelectual de terceros.
- **Protección de Datos Personales (LFPDPPP):** Tanto `Cliente` como `PaqueteEnvio` aplican el principio de minimización de datos: solo almacenan identificador de cliente, nombre operativo y código postal destino, excluyendo teléfonos, RFC, correos o datos financieros sensibles.
- **Seguridad vial y normativa de carga (NOM-012-SCT-2-2017):** La entidad `VehiculoFlota` bloquea la asignación de paquetes cuando la suma de peso (kg) o volumen (m³) supera la capacidad autorizada de la unidad, promoviendo cumplimiento normativo en despacho.
- **Trazabilidad y auditoría interna:** La estructura `PilaAuditoria` registra sello temporal UTC, operación, estado previo y estado nuevo en cada asignación y salida de almacén, aportando evidencia auditable de las maniobras operativas.

### 2.4 Viabilidad Económica y Análisis Costo/Beneficio

Se evaluó financieramente la implementación piloto del sistema en una operación logística mediana (flota de 10 vehículos, 1,200 envíos mensuales) durante un horizonte de **3 años** y con una tasa de descuento anual (TREMA) del **12%**.

| Concepto Financiero (MXN) | Año 0 (Inversión) | Año 1 | Año 2 | Año 3 | Total Nominal |
| :--- | ---: | ---: | ---: | ---: | ---: |
| Ingeniería y desarrollo de software (2 desarrolladores, 1 semana intensiva) | \$84,000 | \$0 | \$0 | \$0 | \$84,000 |
| Equipamiento de cómputo en almacén y respaldo | \$22,000 | \$0 | \$0 | \$0 | \$22,000 |
| Capacitación a operadores, despachadores y supervisión | \$10,000 | \$0 | \$0 | \$0 | \$10,000 |
| Mantenimiento evolutivo, soporte y pruebas anuales | \$0 | \$18,000 | \$18,000 | \$18,000 | \$54,000 |
| **Total Costos (C)** | **\$116,000** | **\$18,000** | **\$18,000** | **\$18,000** | **\$170,000** |
| Ahorro en combustible por ruteo mínimo Dijkstra (~11% en km) | \$0 | \$96,000 | \$100,800 | \$105,840 | \$302,640 |
| Ahorro en tiempos de búsqueda, ubicación y clasificación de lotes | \$0 | \$42,000 | \$44,100 | \$46,305 | \$132,405 |
| Reducción de penalizaciones por retraso Express y sobrepeso | \$0 | \$24,000 | \$25,200 | \$26,460 | \$75,660 |
| **Total Beneficios (B)** | **\$0** | **\$162,000** | **\$170,100** | **\$178,605** | **\$510,705** |
| **Flujo Neto de Efectivo (B − C)** | **−\$116,000** | **+\$144,000** | **+\$152,100** | **+\$160,605** | **+\$340,705** |
| Flujo Neto Descontado (VP al 12%) | −\$116,000 | +\$128,571 | +\$121,253 | +\$114,316 | **+\$248,140** |

- **Relación Beneficio / Costo (VP al 12%):** **2.56** (VP Beneficios \$407,373 / VP Costos \$159,233)
- **Valor Actual Neto (VAN 12%):** **\$248,140 MXN**
- **ROI Neto Acumulado (3 Años):** **200.4%**
- **Periodo de Recuperación (Payback):** **9.7 meses**

**Dictamen económico:** El proyecto presenta un VAN ampliamente positivo, una relación B/C superior a la unidad (2.56 > 1.0) y recuperación de la inversión antes de cumplir un año operativo.

---

## 3. Matriz Cuantitativa de Administración de Riesgos (Actividades Integrante A)

Escala 1–5 en **Probabilidad (P)** e **Impacto (I)**; **Severidad (`S = P × I`)**: Bajo (1–4), Medio (5–9), Alto (10–15) y Crítico (16–25).

| ID | Tipo | Riesgo Identificado | P | I | S (P×I) | Plan de Mitigación (Preventivo) | Plan de Contingencia (Reactivo) |
| :--- | :--- | :--- | :---: | :---: | :---: | :--- | :--- |
| **R-01** | Tecnológico | Incompatibilidad al integrar TDAs del Integrante B (Cola, Pila, ABB/Hash, Reconstructor) con el núcleo del Integrante A. | 4 | 4 | **16 (Crítico)** | Publicar interfaces en `Nucleo/Contratos` desde Fase 2 y validar con pruebas de integración (`INT-01` a `INT-03`). | Usar adaptadores temporales (`AdaptadorColaEntrada`) y unificar contratos en sesión de revisión conjunta. |
| **R-02** | Tecnológico | Degradación a $O(n^2)$ o StackOverflow en QuickSort con 100,000 paquetes o claves repetidas (ej. Urgencia). | 3 | 5 | **15 (Alto)** | Implementar partición Hoare, pivote por mediana de tres y eliminación de recursión de cola (pila acotada a $O(\log n)$). | Validar orden resultante en cada corrida del benchmark (`EstaOrdenado`) y limitar profundidad recursiva. |
| **R-03** | Tecnológico | Degradación a $O(n)$ en ABB por inserción de guías consecutivas ordenadas o exceso de colisiones en Tabla Hash. | 4 | 3 | **12 (Alto)** | Implementar auto-balanceo AVL en `ArbolBinarioBusquedaPaquetes` y hash FNV-1a con resize al 75% en `TablaHashPaquetes`. | Verificar altura ≤ 20 para 10,000 guías ordenadas (`ABB-06`) y conmutar índice vía `IIndiceBusquedaPaquetes`. |
| **R-04** | Tecnológico | Fugas de memoria o retención de referencias en listas, árboles, buffers o handles GDI+ en WinForms. | 3 | 4 | **12 (Alto)** | Implementar `IDisposable` en todas las estructuras dinámicas, anular enlaces en `Limpiar()` y usar bloques `using` en GDI+. | Ejecutar pruebas de ciclo de vida tras `Dispose` (`PIL-06`, `ABB-07`, `ALM-07`) y monitorear heap con GC. |
| **R-05** | Tecnológico | Grafo no conexo, pesos negativos o ciclos en predecesores que causen bucle infinito en la reconstrucción de ruta. | 3 | 4 | **12 (Alto)** | Validar pesos positivos en `AristaVial`, controlar distancias ∞ en `MotorDijkstra` y arreglo de visitados en `ReconstructorRutaRecursiva`. | Lanzar `InvalidOperationException` controlada o reportar *Destino inalcanzable* sin colgar la interfaz. |
| **R-06** | Operativo | Sobrecarga de peso/volumen en vehículos o desbordamiento de buffer/almacén en picos de recepción. | 3 | 4 | **12 (Alto)** | Validar capacidad dual (kg y m³) en `VehiculoFlota.PuedeCargar()` y política de rechazo controlado en `BufferRecepcionCircular`. | Marcar envío como *Rechazado* en bitácora y vaciar el buffer hacia la cola prioritaria de despacho. |
| **R-07** | Operativo | Congelamiento de la UI WinForms durante benchmarks de 100k registros o ruptura del diseñador `Form [Design]`. | 3 | 3 | **9 (Medio)** | Ejecutar benchmarks en hilo asíncrono con `Task.Run` y aislar todo el diseño visual en `Form1.Designer.cs`. | Deshabilitar botones mientras corre el benchmark y restaurar layout desde historial Git si se altera el diseñador. |
| **R-08** | Operativo | Reversión indebida de pedidos ya entregados o pérdida de orden FIFO entre paquetes con igual urgencia. | 2 | 4 | **8 (Medio)** | Aplicar máquina de estados estricta en `TransicionesPedido` y número de secuencia monótono en `ColaPrioridadDespacho`. | Bloquear transición con excepción de dominio y auditar historial completo vía `PilaAuditoria`. |
| **R-09** | Gestión | Desbalance de commits entre integrantes o retrasos en pruebas de integración al cierre de la Fase 7. | 3 | 3 | **9 (Medio)** | Commits atómicos por fase en rama `main` y seguimiento diario de dependencias según el Diagrama de Gantt. | Utilizar la holgura del Día 6 para completar los casos de prueba `INT-01` a `INT-03` y merge final. |

---

## 4. Planificación y Calendarización (WBS y Diagrama de Gantt)

La ejecución del proyecto abarca **1 semana (7 días naturales)** dividida en las 7 fases oficiales de la guía integradora. El diagrama vectorial se encuentra en [Diagrama_Gantt_Fase1.svg](diagramas/Diagrama_Gantt_Fase1.svg).

![Diagrama de Gantt Fase 1](diagramas/Diagrama_Gantt_Fase1.svg)

| Fase | Paquete de Trabajo (WBS) | Responsable | Ventana | Predecesoras | Entregable Verificable |
| :--- | :--- | :--- | :---: | :--- | :--- |
| Fase 1 | Viabilidad, Costo/Beneficio, Riesgos, Gantt + Catálogo IEEE 830 y Casos de Uso | Int. A + Int. B | Día 1 | Inicio | Sección 1 (Plan de Dirección) y IEEE 830 |
| Fase 2 | UML, Contratos SOLID, TDAs Dinámicos + Buffer, Almacén, Pedido y Cliente | Int. A + Int. B | Día 2 | Fase 1 | Repositorio base con interfaces y modelos |
| Fase 3 | Cola de Prioridad, Pila Auditoría e Integración de Asignación Vehicular | Int. B → Int. A | Día 3 | Fase 2 | Módulo de despacho y carga validado |
| Fase 4 | Índice Hash/AVL y Contraste Empírico vs. Búsqueda Secuencial | Int. B + Int. A | Día 4 | Fase 2 | Módulo de búsqueda con reporte temporal |
| Fase 5 | Grafo Ponderado, Algoritmo de Dijkstra y Reconstructor Recursivo | Int. A + Int. B | Día 4–5 | Fase 3 | Módulo de ruteo con traza gráfica/tabular |
| Fase 6 | QuickSort y Banco de Pruebas 10k / 50k / 100k Registros | Int. A & Int. B | Día 5–6 | Fase 5 | Submódulo de ordenamiento y CSV/gráficas |
| Fase 7 | Suite de 101 Pruebas, UI 5 Pestañas, Refactorización SOLID, Merge, Reporte PDF y Video | Int. A & Int. B | Día 6–7 | Fase 6 | Repositorio final en GitHub, `docs/`, PDF y Video |

---

## 5. Catálogo Formal de Requerimientos IEEE 830 (Actividades Integrante B y Alcance Global)

### 5.1 Perspectiva, Actores y Restricciones
- **Perspectiva:** Aplicación de escritorio Windows Forms (.NET 10) estructurada en capas mediante contratos en `Nucleo/Contratos` y contenedores propios en memoria principal sin dependencias de bases de datos externas.
- **Actores:**
  1. **Operador de Recepción:** recibe paquetes en buffer, asigna ubicación física en almacén e indexa/consulta por guía.
  2. **Despachador:** administra red logística y flota, encola envíos por urgencia, asigna carga vehicular, gestiona estados de pedido, calcula rutas óptimas Dijkstra y da salida de almacén.
  3. **Supervisor / Analista:** consulta inventario y antigüedad, elimina guías, revierte operaciones vía auditoría LIFO, inspecciona historial y ejecuta benchmarks de rendimiento.
- **Restricciones:** Cero colecciones de caja negra en lógica de dominio; almacenamiento en memoria RAM durante la sesión; compatibilidad Windows 10/11 x64 (.NET 10).

### 5.2 Requerimientos Funcionales (RF)

| ID | Módulo | Descripción del Requerimiento | Criterio de Aceptación | Clase / Pruebas |
| :--- | :--- | :--- | :--- | :--- |
| **RF-01** | Despacho | Encolar un paquete con su nivel de urgencia (Express, Prioritario, Estándar). | Al encolar, `Cantidad` aumenta en 1 y `EstaVacia` es falso. | `ColaPrioridadDespacho` (`COL-01`) |
| **RF-02** | Despacho | Despachar primero Express, luego Prioritario y al final Estándar. | Con entrada mixta E1, X1, P1, X2, la salida es X1, X2, P1, E1. | `ColaPrioridadDespacho` (`COL-02, 05`) |
| **RF-03** | Despacho | Mantener orden de llegada (FIFO) dentro del mismo nivel de urgencia. | Paquetes A, B, C Express salen en ese orden incluso con 20,000 ítems. | `ColaPrioridadDespacho` (`COL-03, 10`) |
| **RF-04** | Despacho | Consultar frente y listar pendientes sin extraerlos de la cola. | `VerFrente` no altera `Cantidad` y coincide con `Desencolar`. | `ColaPrioridadDespacho` (`COL-04, 09`) |
| **RF-05** | Despacho | Rechazar extracción en cola vacía con error controlado y permitir vaciado. | `Desencolar`/`VerFrente` lanzan `InvalidOperationException`; `Limpiar` deja 0. | `ColaPrioridadDespacho` (`COL-06..08`) |
| **RF-06** | Despacho / UI | Mostrar en interfaz los paquetes pendientes en tabla y contador actualizado. | El grupo muestra conteo y tabla con guía, urgencia, peso y destino. | `Form1.RefrescarVistaColaPendiente` |
| **RF-07** | Auditoría | Registrar en pila de auditoría cada asignación vehicular y salida de almacén. | Apila `RegistroAuditoria` con tipo, guía, estado previo/nuevo y hora UTC. | `PilaAuditoria`, `AsignadorCargaVehicular` (`PIL-01, 08`, `ALM-05`) |
| **RF-08** | Auditoría | Revertir la última operación devolviendo el estado anterior del pedido. | `Deshacer` entrega registro más reciente (LIFO); pila vacía lanza excepción. | `PilaAuditoria`, `Pedido` (`PIL-01, 02`, `INT-01`) |
| **RF-09** | Auditoría / UI | Visualizar historial de auditoría sin alterar la pila subyacente. | `ObtenerHistorial` muestra más reciente a antiguo sin cambiar `Cantidad`. | `FormHistorialAuditoria` (`PIL-03, 09, 10`) |
| **RF-10** | Pedidos | Agrupar un número variable de paquetes dentro de un pedido de cliente. | Permite agregar 50 paquetes y reporta `CantidadPaquetes == 50`. | `Pedido`, `ArregloDinamico` (`PED-09`) |
| **RF-11** | Clientes | Almacenar únicamente ID, nombre y código postal con validación estricta. | ID vacío o CP fuera de rango (ej. 0) lanzan excepción controlada. | `Cliente` (`PED-10, PED-11`) |
| **RF-12** | Indexación | Indexar paquetes por guía única rechazando duplicados. | Segunda inserción de misma guía lanza `ArgumentException`. | `TablaHashPaquetes`, `ABB` (`IDX-03`, `ABB-03`) |
| **RF-13** | Indexación | Buscar y eliminar por guía normalizando mayúsculas y espacios. | Guía inexistente retorna `null`/`false` sin afectar otros nodos. | `IIndiceBusquedaPaquetes` (`IDX`, `ABB`) |
| **RF-14** | Indexación | Mantener desempeño con 10,000 o más guías incluso si llegan ordenadas. | Hash redimensiona al 75%; AVL mantiene altura y comparaciones ≤ 20. | `TablaHashPaquetes`, `ABB` (`IDX-07`, `ABB-06`) |
| **RF-15** | Pedidos | Controlar transiciones válidas del pedido; un pedido Entregado es irreversible. | Saltar estados o salir de estado final lanza `InvalidOperationException`. | `TransicionesPedido`, `Pedido` (`PED-01..08`) |
| **RF-16** | Ruteo | Reconstruir recursivamente la hoja de ruta a partir de predecesores. | Retorna `ALM-01 → ACO-03 → DOM-02`; origen=destino retorna 1 nodo. | `ReconstructorRutaRecursiva` (`REC-01, 02, 06`) |
| **RF-17** | Ruteo | Informar destino inalcanzable y rechazar ciclos o índices fuera de rango. | Sin predecesor devuelve vacío; ciclo lanza `InvalidOperationException`. | `ReconstructorRutaRecursiva` (`REC-03..05`) |
| **RF-18** | Recepción | Recibir paquetes en buffer circular fijo con control de flujo FIFO. | Con capacidad 3, el 4.º paquete retorna `false`; extracción reutiliza espacios. | `BufferRecepcionCircular` (`BUF-01..08`) |
| **RF-19** | Almacén | Asignar ubicación física libre `Zona-Pasillo-Nivel` a cada paquete. | Almacén 2×2×2 asigna `A-01-1`, `A-01-2`; lleno rechaza entrada. | `InventarioAlmacen`, `UbicacionAlmacen` (`ALM-01, 02`) |
| **RF-20** | Almacén | Consultar ubicación de una guía y el contenido de una ubicación física. | Guía inexistente retorna `null`; formato inválido lanza excepción. | `InventarioAlmacen` (`ALM-03, ALM-04`) |
| **RF-21** | Almacén | Registrar salida de almacén, liberar ubicación y apilar auditoría. | Posición queda libre y se registra evento en `PilaAuditoria`. | `InventarioAlmacen.RegistrarSalida` (`ALM-05`) |
| **RF-22** | Almacén | Detectar paquetes con antigüedad en almacén superior a un umbral (min). | Con umbral 60 min, reporta paquete de 120 min y excluye uno de 10 min. | `PaquetesConAntiguedadMayorA` (`ALM-06`) |
| **RF-23*** | Red / Flota | Administrar nodos, aristas ponderadas bidireccionales/dirigidas y flota. | Alta/baja limpia aristas incidentes y actualiza combos/mapa GDI+. | `GrafoPonderadoLogistico`, `GestorFlotaVehicular` |
| **RF-24*** | Ruteo / Carga | Calcular ruta mínima Dijkstra con traza tabular y asignar carga Best-Fit. | Minimiza distancia km, detecta grafo no conexo y valida kg/m³ por unidad. | `MotorDijkstra`, `AsignadorCargaVehicular` |
| **RF-25*** | Rendimiento | Ordenar lotes masivos con QuickSort y ejecutar benchmarks 10k–100k con CSV. | Verifica orden en Peso/CP/Urgencia, mide CPU/ms y exporta resultados. | `OrdenadorQuickSort`, `BancoPruebasRendimiento` |

*(Nota: RF-01 a RF-22 corresponden al catálogo formal del Integrante B; RF-23\* a RF-25\* complementan la trazabilidad de los módulos del Integrante A para cubrir el 100% del sistema.)*

### 5.3 Requerimientos No Funcionales (RNF)

| ID | Categoría | Especificación del Requerimiento | Mecanismo de Verificación |
| :--- | :--- | :--- | :--- |
| **RNF-01** | Restricción de diseño | Estructuras lineales y no lineales implementadas desde cero sin colecciones de caja negra. | Inspección de código en `Estructuras/` y `Algoritmos/`. |
| **RNF-02** | Rendimiento | Cola de prioridad en $O(\log n)$ para encolar/desencolar y $O(1)$ en frente; Dijkstra en $O((V+E)\log V)$. | Prueba `COL-10` (20,000 paquetes) y traza cronometrada en `Form1`. |
| **RNF-03** | Rendimiento | Índice en $O(1)$ promedio (Hash) u $O(\log n)$ garantizado (AVL) y QuickSort en $O(n \log n)$ hasta 100k datos. | Pruebas `IDX-07`, `ABB-06` y `BancoPruebasRendimiento` (10k–100k). |
| **RNF-04** | Gestión de memoria | Toda estructura dinámica implementa `IDisposable`, libera referencias y lanza `ObjectDisposedException` tras cierre. | Pruebas `PIL-06, 07`, `BUF-07`, `ABB-07`, `ALM-07` y bloques `using` GDI+. |
| **RNF-05** | Robustez | Entradas inválidas o estados imposibles producen excepciones claras sin corrupción de datos. | Pruebas `COL-06`, `PIL-02`, `BUF-04`, `PED-03`, `PED-04` y validadores. |
| **RNF-06** | Mantenibilidad | Módulos desacoplados por interfaces (DIP) que permiten intercambiar implementaciones sin alterar consumidores. | Revisión de `Nucleo/Contratos/` e inyección en `Form1`. |
| **RNF-07** | Portabilidad | Ejecución nativa estable en Windows 10/11 x64 sobre .NET 10. | Compilación Release y ejecución WinForms/Consola. |
| **RNF-08** | Privacidad | Minimización de datos personales de clientes conforme a principios de la LFPDPPP. | Revisión de campos de `Cliente` y `PaqueteEnvio`. |

### 5.4 Ciclo de Vida del Pedido (RF-15)

![Máquina de estados del pedido](diagramas/Diagrama_Estados_Pedido.svg)

---

## 6. Casos de Uso y Especificación Formal de Escenarios

![Diagrama integral de Casos de Uso](diagramas/Diagrama_Casos_Uso_Fase1.svg)

| ID | Caso de Uso | Actor Principal | RF Asociados | Clase(s) Principal(es) | Interfaz |
| :--- | :--- | :--- | :--- | :--- | :--- |
| UC-01 | Recibir paquete en buffer | Operador recepción | RF-18 | `BufferRecepcionCircular` | Suite pruebas |
| UC-02 | Ubicar paquete en almacén | Operador recepción | RF-19 | `InventarioAlmacen` | Suite pruebas |
| UC-03 | Consultar ubicación e inventario | Operador, Supervisor | RF-20 | `InventarioAlmacen` | Suite pruebas |
| UC-04 | Registrar salida de almacén | Despachador | RF-21 | `InventarioAlmacen` | Suite pruebas |
| UC-05 | Alertar antigüedad en almacén | Supervisor | RF-22 | `InventarioAlmacen` | Suite pruebas |
| UC-06 | Encolar paquete para despacho | Despachador | RF-01 a RF-06 | `ColaPrioridadDespacho` | Pestaña 3 UI |
| UC-07 | Asignar carga a vehículos | Despachador | RF-02, RF-07, RF-24 | `AsignadorCargaVehicular` | Pestaña 3 UI |
| UC-08 | Gestionar estado del pedido | Despachador | RF-10, RF-11, RF-15 | `Pedido`, `TransicionesPedido` | Suite pruebas |
| UC-09 | Calcular ruta Dijkstra y hoja de ruta | Despachador | RF-16, RF-17, RF-24 | `MotorDijkstra`, `ReconstructorRutaRecursiva` | Pestaña 2 UI |
| UC-10 | Indexar paquete por guía | Operador recepción | RF-12, RF-14 | `TablaHashPaquetes`, `ABB` | Pestaña 4 / Suite |
| UC-11 | Buscar paquete por guía | Operador, Despachador | RF-13 | `TablaHashPaquetes`, `ABB` | Pestaña 4 / Suite |
| UC-12 | Eliminar guía del índice | Supervisor | RF-13 | `TablaHashPaquetes`, `ABB` | Suite pruebas |
| UC-13 | Registrar operación en auditoría | Sistema (incluido) | RF-07 | `PilaAuditoria` | Indirecto |
| UC-14 | Revertir última operación | Supervisor | RF-08 | `PilaAuditoria`, `Pedido` | Suite pruebas |
| UC-15 | Consultar historial de auditoría | Supervisor | RF-09 | `FormHistorialAuditoria` | Modal UI |
| UC-16 | Administrar nodos, aristas y flota | Despachador | RF-23 | `GrafoPonderadoLogistico`, `GestorFlotaVehicular` | Pestaña 1 UI |
| UC-17 | Ejecutar benchmark QuickSort y búsqueda | Supervisor / Analista | RF-25 | `BancoPruebasRendimiento` | Pestaña 4 UI |

### 6.1 Especificación Formal de Escenarios

- **UC-02 — Ubicar paquete en almacén (Operador de Recepción):**
  - *Precondición:* El paquete fue recibido válidamente y existe al menos una ubicación física libre en la malla.
  - *Flujo Principal:* (1) El operador entrega el paquete recibido; (2) el sistema asigna la primera ubicación libre en formato `Zona-Pasillo-Nivel`; (3) registra la marca de tiempo de recepción; (4) indexa la guía en el índice activo (UC-10).
  - *Flujos Alternos:* (2a) Guía ya presente en almacén: se rechaza con excepción; (2b) Almacén lleno: se informa ausencia de espacio libre.
  - *Postcondición:* El paquete queda almacenado con ubicación asignada y localizable por guía.

- **UC-06 — Encolar paquete para despacho (Despachador):**
  - *Precondición:* Los datos del paquete cumplen las invariantes de dominio (guía no vacía, peso y volumen > 0, CP 1000–99999).
  - *Flujo Principal:* (1) El despachador captura guía, peso, volumen, CP, urgencia y destino en la Pestaña 3; (2) el sistema instancia `PaqueteEnvio`; (3) inserta en `ColaPrioridadDespacho` conservando prioridad y secuencia FIFO; (4) actualiza la tabla de pendientes y su contador.
  - *Flujos Alternos:* (2a) Dato inválido: se muestra advertencia sin alterar la cola.
  - *Postcondición:* El paquete queda en su posición correspondiente del montículo mínimo listo para despacho.

- **UC-07 — Asignar carga a vehículos (Despachador):**
  - *Precondición:* Existen paquetes en `IColaPrioridadDespacho` y unidades registradas en `GestorFlotaVehicular`.
  - *Flujo Principal:* (1) El despachador presiona *Asignar Carga*; (2) `AsignadorCargaVehicular` desencola en orden estricto de prioridad; (3) selecciona el vehículo con menor residuo de peso disponible que cumpla peso y volumen (Best-Fit); (4) carga el paquete y apila el evento en `PilaAuditoria` (UC-13); (5) actualiza bitácora y tabla de ocupación.
  - *Flujos Alternos:* (1a) Cola vacía: notifica al usuario; (3a) Ningún vehículo tiene capacidad: registra paquete como *Rechazado/Pendiente*.
  - *Postcondición:* Los vehículos reflejan su nueva carga y cada asignación queda auditada en la pila LIFO.

- **UC-09 — Calcular ruta óptima Dijkstra y reconstruir hoja de ruta (Despachador):**
  - *Precondición:* Existen nodos de origen y destino registrados en `GrafoPonderadoLogistico` con pesos no negativos.
  - *Flujo Principal:* (1) El despachador selecciona origen y destino en la Pestaña 2; (2) `MotorDijkstra` ejecuta la relajación con `ColaMinimaInterna` registrando la traza paso a paso; (3) invoca a `ReconstructorRutaRecursiva` sobre el vector de predecesores; (4) resalta la ruta óptima en el lienzo GDI+ y muestra distancia, tiempo y traza tabular.
  - *Flujos Alternos:* (2a) Nodo aislado (distancia ∞): informa *Destino inalcanzable (grafo no conexo)*; (3a) Ciclo o índice inválido: error controlado.
  - *Postcondición:* Se presenta la hoja de ruta mínima verificada o el diagnóstico controlado de desconexión.

- **UC-14 y UC-15 — Revertir última operación y consultar historial (Supervisor):**
  - *Precondición (UC-14):* La pila de auditoría contiene al menos un registro y el pedido no está en estado `Entregado`.
  - *Flujo Principal (UC-14):* (1) El supervisor solicita deshacer; (2) `PilaAuditoria.Deshacer()` extrae el registro más reciente (LIFO); (3) `Pedido.RevertirEstado()` restaura el estado previo almacenado en el registro.
  - *Flujo Alterno:* Pila vacía o pedido `Entregado`: se rechaza mediante `InvalidOperationException`.
  - *Flujo Principal (UC-15):* El supervisor abre *Historial de Auditoría* en Pestaña 3 y `FormHistorialAuditoria` despliega todos los registros sin modificar la pila.

- **UC-17 — Ejecutar benchmark empírico QuickSort y búsqueda (Supervisor / Analista):**
  - *Precondición:* El usuario selecciona criterio (Peso, CP o Urgencia) y número de consultas en la Pestaña 4.
  - *Flujo Principal:* (1) El sistema ejecuta asíncronamente (`Task.Run`) lotes de 10,000, 50,000 y 100,000 paquetes; (2) mide tiempo real, tiempo de CPU, comparaciones e intercambios de `OrdenadorQuickSort` verificando orden final; (3) contrasta búsqueda secuencial $O(n)$ frente a `TablaHashPaquetes`; (4) renderiza tablas, gráficas comparativas y habilita exportación a CSV.
  - *Postcondición:* Quedan documentadas las curvas empíricas frente a la complejidad teórica.

---

## 7. Dictamen de Cierre de Fase 1 y Referencias (APA 7.ª Edición)

**Conclusión de Fase 1:** Con base en la factibilidad técnica, operativa y legal comprobada, una relación Beneficio/Costo de **2.56** (VAN \$248,140 MXN, recuperación en 9.7 meses), una matriz de 9 riesgos con planes preventivos y reactivos vinculados directamente a decisiones de arquitectura, un cronograma Gantt trazable a 1 semana (7 días), y un catálogo formal IEEE 830 ampliado a 34 requerimientos y 20 casos de uso alineados al código real y sus **101 pruebas automatizadas** (`docs/Catalogo_Requerimientos_IEEE830.md`), el **Plan de Dirección de Proyecto queda formalmente aprobado** para sustentar el desarrollo completo del sistema.

### Referencias
- Cormen, T. H., Leiserson, C. E., Rivest, R. L., & Stein, C. (2022). *Introduction to algorithms* (4th ed.). The MIT Press.
- IEEE. (1998). *IEEE recommended practice for software requirements specifications* (IEEE Std 830-1998). IEEE Computer Society.
- Martin, R. C. (2017). *Clean architecture: A craftsman's guide to software structure and design*. Prentice Hall.
- Pressman, R. S., & Maxim, B. R. (2020). *Software engineering: A practitioner's approach* (9th ed.). McGraw-Hill Education.
- Project Management Institute. (2021). *A guide to the project management body of knowledge (PMBOK Guide)* (7th ed.). Project Management Institute.
- Secretaría de Comunicaciones y Transportes. (2017). *Norma Oficial Mexicana NOM-012-SCT-2-2017, Sobre el peso y dimensiones máximas con los que pueden circular los vehículos de autotransporte*. Diario Oficial de la Federación.
- Sommerville, I. (2016). *Software engineering* (10th ed.). Pearson Education.
