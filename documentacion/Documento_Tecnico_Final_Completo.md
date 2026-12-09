# Documento Técnico Final: Sistema de Gestión Logística y Ruteo Dinámico de Envíos

**Institución:** Tecnológico Nacional de México — Ingeniería en Informática (III Semestre)  
**Asignaturas evaluadas:** Estructura de Datos (`AED-1026`) y Fundamentos / Ingeniería de Software (`IFE-1015`)  
**Modalidad:** Equipo de 2 integrantes — Diciembre de 2026  
**Integrante A (Lead de Arquitectura, Algoritmos de Ruteo & Gestión):** Brayan Giovanni Tovar Romo — Matrícula: `I25050387` (`BrayanRomo-bit`)  
**Integrante B (Lead de Gestión de Datos, Despacho & Aseguramiento de Calidad):** Kenia Aide Martínez Vallesteros — Matrícula: `I25050370` (`kniaaide`)  
**Repositorio Central en GitHub:** https://github.com/BrayanRomo-bit/SISTEMA-DE-GESTI-N-LOG-STICA-Y-RUTEO-DIN-MICO-DE-ENV-OS  
**Video Demostrativo en YouTube:** *[Insertar enlace público de YouTube al subir la grabación continua con cámara activa]*

---

## Resumen Ejecutivo

El proyecto integrador **Sistema de Gestión Logística y Ruteo Dinámico de Envíos** concibe, documenta, diseña, implementa y valida una plataforma de escritorio orientada a objetos en **C# / .NET 10 Windows Forms (x64)** con **cero dependencias de colecciones de caja negra** en la lógica de dominio.

El repositorio fusionado compila con **0 errores y 0 advertencias**, registra **18 commits** (12 del Integrante A y 6 del Integrante B), aprueba **98 de 98 pruebas automatizadas** en una sola suite ejecutable (`Pruebas/ProgramaPruebas.cs`) incluyendo cajas L×A×H/5000, flota estándar 3t/5t/20t al 85% útil, `configuracion_logistica.json` sin magic numbers, importación/exportación JSON genérica DRY con deduplicación parcial, `EstadoVehiculo`, filtro de despacho por origen y paradas de ruta Dijkstra, matriz de adyacencia editable en vivo (`FormMatrizAdyacencia`) y prioridad de reparto por peso y volumen (`PrioridadReparto`), y demuestra empíricamente sobre **100,000 registros** el crecimiento en caso promedio $O(n \log n)$ de QuickSort (**59.11 ms**), así como aceleraciones consistentes (mediana de 5 corridas sobre la misma línea base secuencial de **328.086 ms**) de **772.0x** (Búsqueda Binaria), **489.0x** (ABB/AVL) y **2,430.3x** (Tabla Hash).

### Mapa de Cumplimiento de Rúbricas Analíticas (100 + 100 puntos)

| Criterio de Rúbrica | Peso | Responsable | Evidencia Verificada en Código y Reporte |
| :--- | :---: | :--- | :--- |
| **IS-1:** Viabilidad y Gestión | 25 pts | Integrante A | Viabilidad técnica, operativa, legal y económica (VAN \$248,140, B/C 2.56, Payback 9.7 meses) + Gantt de 1 semana. |
| **IS-2:** Administración de Riesgos | 20 pts | Integrante A | Matriz cuantitativa P×I con 9 riesgos (tecnológicos, operativos, gestión), severidades y planes preventivo/reactivo. |
| **IS-3:** Requisitos y Diseño UML | 25 pts | Int. B & Int. A | Catálogo IEEE 830 (30 RF individuales, 8 RNF, máquina de estados), 17 Casos de Uso con 7 escenarios formales y UML de Paquetes y Clases. |
| **IS-4:** Plan y Ejecución de Pruebas | 20 pts | Int. B & Int. A | Suite unificada en `Pruebas/ProgramaPruebas.cs` con **98/98 pruebas aprobadas** (72 base de Int. B + 26 de borde, volumetría, JSON/DRY, matriz editable y prioridad peso/volumen de Int. A). |
| **IS-5:** Repositorio y Reporte APA | 10 pts | Int. A & Int. B | 18 commits trazables (12/6), `README.md` completo, redacción formal y referencias APA 7.ª ed. incluyendo LFPDPPP y NOM-012. |
| **ED-1:** Estructuras Lineales y No Lineales | 30 pts | Int. A & Int. B | Lista enlazada, arreglo dinámico, buffer circular, cola de prioridad (heap), pila LIFO, tabla hash FNV-1a, ABB/AVL y grafo ponderado con `IDisposable`. |
| **ED-2:** Ruteo, Búsqueda y Ordenamiento | 25 pts | Int. A & Int. B | Dijkstra $O((V+E)\log V)$ con verificación de las 11 aristas + Reconstructor recursivo, trazas de Heap, Pila, Hash y AVL, y QuickSort (Secciones II.2, II.3 y II.4). |
| **ED-3:** Banco de Pruebas 10k–100k | 20 pts | Int. A & Int. B | Pruebas reales de 10k, 50k y 100k con mediana de 5 corridas, tiempos de CPU, notas de cuantización/variabilidad y gráficas comparativas SVG consistentes. |
| **ED-4:** Calidad POO / SOLID / Clean Code | 15 pts | Int. A & Int. B | Mapeo explícito S-O-L-I-D a clases/interfaces, refactorización real de Fase 7 (`4b64e53`), diseño en `Form1.Designer.cs` y cero fugas de memoria. |
| **ED-5:** Video Demostrativo YouTube | 10 pts | Int. A & Int. B | Especificación y guion técnico con cámara en esquina inferior derecha y participación equitativa. |

---

# Bloque I: Ingeniería de Software (`IFE-1015`)

## I.1 Estudio Integral de Viabilidad y Análisis Costo/Beneficio

- **Viabilidad Técnica:** C# / .NET 10 Windows Forms x64 gratuito, operable en equipos Windows estándar (2 núcleos, 8 GB RAM, 500 MB disco), sin motores externos ni librerías propietarias y con 8 contratos en `Nucleo/Contratos` para desacoplamiento total.
- **Viabilidad Operativa:** Interfaz sobria en 4 pestañas (*Red Logística y Flota*, *Ruteo Óptimo Dijkstra*, *Asignación de Carga*, *Ordenamiento y Benchmarks*) más el visor modal `FormHistorialAuditoria`, con capacitación < 2 horas para los tres actores operativos.
- **Viabilidad Legal y Normativa:** SDK .NET bajo licencia MIT; minimización de datos personales conforme a la **LFPDPPP** (Congreso de la Unión, 2010) en `Cliente` y `PaqueteEnvio`; validaciones de capacidad peso/volumen alineadas a **NOM-012-SCT-2-2017** en `VehiculoFlota`; auditoría con marca temporal UTC en `PilaAuditoria`.

### Análisis Financiero Costo/Beneficio (3 Años, TREMA 12%, MXN)

| Concepto Financiero (MXN) | Año 0 | Año 1 | Año 2 | Año 3 | Total Nominal |
| :--- | ---: | ---: | ---: | ---: | ---: |
| Desarrollo de software (2 ingenieros, 1 semana intensiva) | \$84,000 | \$0 | \$0 | \$0 | \$84,000 |
| Equipamiento de cómputo en almacén y respaldo | \$22,000 | \$0 | \$0 | \$0 | \$22,000 |
| Capacitación operativa y puesta en marcha | \$10,000 | \$0 | \$0 | \$0 | \$10,000 |
| Mantenimiento evolutivo y soporte anual | \$0 | \$18,000 | \$18,000 | \$18,000 | \$54,000 |
| **Total Costos (C)** | **\$116,000** | **\$18,000** | **\$18,000** | **\$18,000** | **\$170,000** |
| Ahorro en combustible por rutas óptimas Dijkstra (~11%) | \$0 | \$96,000 | \$100,800 | \$105,840 | \$302,640 |
| Ahorro en tiempos de búsqueda, almacén y clasificación | \$0 | \$42,000 | \$44,100 | \$46,305 | \$132,405 |
| Reducción de penalizaciones por retraso Express / sobrecarga | \$0 | \$24,000 | \$25,200 | \$26,460 | \$75,660 |
| **Total Beneficios (B)** | **\$0** | **\$162,000** | **\$170,100** | **\$178,605** | **\$510,705** |
| **Flujo Neto Descontado (VP al 12%)** | **−\$116,000** | **+\$128,571** | **+\$121,253** | **+\$114,316** | **+\$248,140** |

- **Relación Beneficio / Costo (VP 12%):** **2.56** (\$407,373 / \$159,233)
- **VAN (12%):** **\$248,140 MXN** | **ROI (3 años):** **200.4%** | **Payback:** **9.7 meses**

---

## I.2 Matriz Cuantitativa de Administración de Riesgos (`P × I`)

| ID | Tipo | Riesgo Identificado | P | I | S (P×I) | Plan de Mitigación (Preventivo) | Plan de Contingencia (Reactivo) |
| :--- | :--- | :--- | :---: | :---: | :---: | :--- | :--- |
| R-01 | Tecnológico | Incompatibilidad al integrar TDAs del Integrante B con el núcleo del Integrante A. | 4 | 4 | **16 (Crítico)** | Contratos SOLID en `Nucleo/Contratos` desde Día 2 y pruebas `INT-01..03`. | Adaptadores temporales (`AdaptadorColaEntrada`) y revisión conjunta. |
| R-02 | Tecnológico | Degradación $O(n^2)$ o StackOverflow en QuickSort con 100k registros o claves repetidas. | 3 | 5 | **15 (Alto)** | Partición Hoare, mediana de tres y eliminación de recursión de cola (pila $O(\log n)$). | Validación `EstaOrdenado` en cada ejecución del benchmark. |
| R-03 | Tecnológico | Desbalanceo de ABB con guías ordenadas o exceso de colisiones en Tabla Hash. | 4 | 3 | **12 (Alto)** | Auto-balanceo AVL en ABB y dispersión FNV-1a con resize al 75% en Hash. | Comprobar altura ≤ 20 en 10k guías (`ABB-06`) e intercambiar por interfaz. |
| R-04 | Tecnológico | Fugas de memoria en listas/árboles dinámicos o handles GDI+ en WinForms. | 3 | 4 | **12 (Alto)** | `IDisposable` en todos los TDAs, anular enlaces en `Limpiar()` y `using` en GDI+. | Ejecutar pruebas post-`Dispose` (`PIL-06`, `ABB-07`, `ALM-07`, `GRA-02`). |
| R-05 | Tecnológico | Grafo no conexo, aristas negativas o ciclos en predecesores en ruteo. | 3 | 4 | **12 (Alto)** | Validar pesos positivos, distancias ∞ en Dijkstra y visitados en reconstructor. | Retornar *Destino inalcanzable* o `InvalidOperationException` controlada. |
| R-06 | Operativo | Sobrecarga de peso/volumen en flota o desbordamiento de buffer/almacén. | 3 | 4 | **12 (Alto)** | Doble validación kg/m³ en `VehiculoFlota` y contrapresión en `BufferRecepcionCircular`. | Marcar paquete *Rechazado* sin corromper cargas y vaciar buffer a cola. |
| R-07 | Operativo | Congelamiento de UI en benchmarks 100k o ruptura de `Form [Design]`. | 3 | 3 | **9 (Medio)** | Ejecución asíncrona con `Task.Run` y diseño aislado en `Form1.Designer.cs`. | Deshabilitar controles durante benchmark y respaldo por commits Git. |
| R-08 | Operativo | Reversión ilegal de pedido `Entregado` o pérdida de orden FIFO en misma urgencia. | 2 | 4 | **8 (Medio)** | Máquina de estados en `TransicionesPedido` y secuencia monótona en Heap. | Lanzar excepción de dominio y auditar eventos en `PilaAuditoria`. |
| R-09 | Gestión | Desbalance de commits entre integrantes o retrasos de integración final. | 3 | 3 | **9 (Medio)** | Commits atómicos por fase y seguimiento diario del cronograma Gantt. | Usar holgura del Día 6 para pruebas de integración y merge limpio. |

---

## I.3 Cronograma de Proyecto (Diagrama de Gantt — 1 Semana: Día 1 a Día 7)

![Diagrama de Gantt](diagramas/Diagrama_Gantt_Fase1.svg)

---

## I.4 Catálogo Formal de Requerimientos (IEEE Std 830-1998) y Ciclo de Vida

Actores: **Operador de Recepción**, **Despachador** y **Supervisor / Analista**. `RF-01` a `RF-22` cubren despacho, almacén y paquetería (catálogo IEEE 830 del Integrante B), y `RF-23` a `RF-28` especifican individualmente red vial, flota, ruteo, asignación Best-Fit, ordenamiento QuickSort y banco de pruebas:

| ID | Módulo | Requerimiento Funcional | Criterio de Aceptación | Clase / Pruebas |
| :--- | :--- | :--- | :--- | :--- |
| RF-01..03 | Despacho | Encolar paquetes y extraer primero Express, luego Prioritario y Estándar respetando FIFO en empates. | Salida X1, X2, P1, E1; estable hasta 20,000 paquetes. | `ColaPrioridadDespacho` (`COL-01..03, 10`) |
| RF-04..06 | Despacho / UI | Consultar frente sin extraer, rechazar cola vacía, vaciar y mostrar pendientes + contador en UI. | `InvalidOperationException` en vacía; tabla y contador en Pestaña 3. | `ColaPrioridadDespacho`, `Form1` (`COL-04..09`) |
| RF-07..09 | Auditoría | Apilar cada asignación/salida con hora UTC, revertir última operación (LIFO) y visualizar historial intacto. | `Deshacer` restaura estado previo; modal `FormHistorialAuditoria`. | `PilaAuditoria` (`PIL-01..10`, `ALM-05`) |
| RF-10, 11 | Pedidos / Cliente | Agrupar paquetes variables en pedido y validar datos mínimos de cliente (ID, nombre, CP 1000–99999). | 50 paquetes en pedido; CP 0 o ID vacío lanzan excepción (LFPDPPP). | `Pedido`, `Cliente` (`PED-09..11`) |
| RF-12..14 | Indexación | Indexar guías únicas normalizadas, buscar/eliminar sin errores y mantener rendimiento en ≥10,000 guías. | Duplicado lanza `ArgumentException`; Hash resize 75%; AVL altura ≤ 20. | `TablaHashPaquetes`, `ABB` (`IDX`, `ABB`) |
| RF-15 | Pedidos | Controlar transiciones válidas del ciclo de vida; un pedido `Entregado` no se revierte. | Salto de estado o revertir `Entregado` lanza `InvalidOperationException`. | `TransicionesPedido`, `Pedido` (`PED-01..08`) |
| RF-16, 17 | Ruteo | Reconstruir recursivamente el camino origen→destino, detectar inalcanzables y ciclos en predecesores. | Retorna `ALM-01→ACO-03→DOM-02`; ciclo lanza excepción. | `ReconstructorRutaRecursiva` (`REC-01..06`) |
| RF-18 | Recepción | Recibir paquetes en buffer circular fijo FIFO con control de flujo (rechazo al llenarse). | Capacidad 3 rechaza 4.º paquete con `false`; reutiliza ranuras. | `BufferRecepcionCircular` (`BUF-01..08`) |
| RF-19..22 | Almacén | Asignar ubicación `Zona-Pasillo-Nivel`, consultar, registrar salida auditada y alertar antigüedad. | Asigna `A-01-1`; salida libera y audita; umbral 60 min filtra 120 vs 10 min. | `InventarioAlmacen` (`ALM-01..07`) |
| RF-23 | Red Logística | Alta y baja de nodos (Almacén, Acopio, Domicilio) y aristas viales ponderadas (dirigidas/bidireccionales). | Rechaza lazos y pesos ≤ 0; eliminar nodo purga todas sus aristas incidentes. | `GrafoPonderadoLogistico` (`GRA-01..02`) |
| RF-24 | Flota Vehicular | Registrar, consultar, descargar y eliminar unidades con límites máximos de peso (kg) y volumen (m³). | Rechaza ID duplicado y libera carga interna al eliminar unidad. | `GestorFlotaVehicular`, `VehiculoFlota` |
| RF-25 | Ruteo Dijkstra | Calcular camino mínimo ponderado con traza tabular paso a paso y manejo de grafos no conexos. | `ALM-01→DOM-02` = 560 km; nodo aislado retorna `EsAlcanzable=false`. | `MotorDijkstra` (`DIJ-01..03`) |
| RF-26 | Asignación Carga | Consumir la cola prioritaria y asignar paquetes por mejor ajuste (Best-Fit) validando kg y m³. | Rechaza excesos de capacidad y flota vacía sin corromper carga previa. | `AsignadorCargaVehicular` (`ASI-01..02`) |
| RF-27 | Ordenamiento | Ordenar lotes masivos de paquetes mediante QuickSort por Peso (kg), Código Postal o Urgencia. | `EstaOrdenado` es verdadero en vacíos, 1 elemento, invertidos, duplicados y 100k ítems. | `OrdenadorQuickSort` (`QKS-01..04`) |
| RF-28 | Benchmarks | Generar lotes aleatorios de 10k, 50k y 100k registros, cronometrar CPU/búsqueda, graficar y exportar CSV. | Ejecución asíncrona sin congelar UI y generación de archivo CSV válido. | `BancoPruebasRendimiento`, `Form1` |
| RF-29 | Volumetría y Tarifa | Capturar cajas (L×A×H cm, máx. 240 cm y 1,000 kg), calcular peso volumétrico (L×A×H/5000) y tarifar por el mayor (real vs. volumétrico). | Rechaza >1,000 kg o >240 cm; cobra `max(PesoReal, PesoVol)`. | `PaqueteEnvio` (`VOL-01..02`) |
| RF-30 | Plan Multi-Viaje | Consolidar lotes (cola actual o 5,000 cajas) en viajes secuenciales sobre camiones estándar 3t/5t/20t con volumen útil práctico (85%). | Reparte 5,000 cajas en viajes #1..#K sin exceder peso ni volumen útil. | `PlanificadorViajesDespacho`, `FormPlanViajes` (`VOL-03..05`) |

- **Requerimientos No Funcionales:** `RNF-01` (cero cajas negras), `RNF-02`/`RNF-03` (complejidades $O(1)$ promedio en Hash, $O(\log n)$ en cola/AVL, $O((V+E)\log V)$ en Dijkstra y $O(n \log n)$ promedio en QuickSort), `RNF-04` (`IDisposable` y `ObjectDisposedException`), `RNF-05` (robustez), `RNF-06` (SOLID DIP), `RNF-07` (Windows 10/11 x64 .NET 10) y `RNF-08` (LFPDPPP).

![Ciclo de vida del pedido](diagramas/Diagrama_Estados_Pedido.svg)

---

## I.5 Diagramas UML (Casos de Uso, Paquetes y Clases)

![Diagrama de Casos de Uso](diagramas/Diagrama_Casos_Uso_Fase1.svg)

### Especificación Formal de Escenarios Clave (7 Escenarios)

1. **UC-01 — Recibir paquete en buffer circular (Operador de Recepción):** Precondición: buffer inicializado con capacidad fija $C > 0$ y paquete válido. Flujo: `BufferRecepcionCircular.Recibir` calcula `(_cabeza + _cantidad) % C` y guarda la referencia en $O(1)$, incrementa `Cantidad` y retorna `true`. Alterno: buffer lleno → retorna `false` (control de flujo) sin asignar memoria adicional. Postcondición: paquete encolado en FIFO listo para almacén.
2. **UC-02 — Ubicar paquete en almacén (Operador de Recepción):** Precondición: paquete recibido y celda libre disponible. Flujo: `InventarioAlmacen.Recibir` asigna la primera celda libre `Zona-Pasillo-Nivel`, registra marca temporal e indexa la guía (UC-10). Alternos: guía duplicada (excepción) o almacén lleno (rechazo). Postcondición: paquete ubicado y localizable por guía.
3. **UC-04 — Registrar salida de almacén con auditoría (Despachador):** Precondición: la guía existe en el inventario. Flujo: `InventarioAlmacen.RegistrarSalida` libera la posición `Zona-Pasillo-Nivel` y apila el evento en `PilaAuditoria` (UC-13). Alterno: guía inexistente → retorna `false` sin auditar. Postcondición: celda disponible nuevamente y salida auditada.
4. **UC-06 y UC-07 — Encolar por prioridad y Asignar carga vehicular (Despachador):** Precondición: paquete válido y flota registrada. Flujo: inserción en `ColaPrioridadDespacho` (Express→Prioritario→Estándar + FIFO); `AsignadorCargaVehicular` extrae en orden prioritario, aplica Best-Fit kg/m³ y registra en `PilaAuditoria` (UC-13). Alternos: cola vacía o sin capacidad (paquete marcado *Rechazado*). Postcondición: flota actualizada y asignaciones auditadas.
5. **UC-09 — Calcular ruta óptima Dijkstra y reconstruir hoja de ruta (Despachador):** Precondición: origen y destino en `GrafoPonderadoLogistico` con pesos positivos. Flujo: `MotorDijkstra` relaja aristas con `ColaMinimaInterna` generando traza tabular; `ReconstructorRutaRecursiva` construye la ruta origen→destino; el lienzo GDI+ resalta el trayecto. Alternos: nodo aislado (*Destino inalcanzable*) o ciclo en predecesores (excepción controlada). Postcondición: hoja de ruta desplegada.
6. **UC-14 y UC-15 — Revertir última operación y Consultar historial (Supervisor):** Precondición: pila con al menos un registro y pedido en estado distinto a `Entregado`. Flujo: `PilaAuditoria.Deshacer()` extrae la cima LIFO y `Pedido.RevertirEstado()` restituye el estado anterior; en UC-15 `FormHistorialAuditoria` muestra todos los eventos sin mutar la pila. Alternos: pila vacía o pedido `Entregado` → `InvalidOperationException`. Postcondición: estado restaurado o historial consultado.
7. **UC-17 — Ejecutar banco de pruebas empírico 10k–100k (Supervisor / Analista):** Precondición: criterio de ordenamiento y consultas seleccionados en Pestaña 4. Flujo: ejecución asíncrona (`Task.Run`) para 10k, 50k y 100k registros, cronometrado de QuickSort verificando orden, contraste de búsqueda secuencial vs. `TablaHashPaquetes`, trazado de gráficas y habilitación de CSV. Postcondición: métricas empíricas y gráficas listas para análisis.

![Diagrama de Paquetes](diagramas/Diagrama_Paquetes_Fase2.svg)

![Diagrama de Clases UML](diagramas/Diagrama_Clases_Dominio_Fase2.svg)

---

## I.6 Plan y Ejecución de Pruebas de Software (Suite Unificada: 98/98)

Ejecución verificada en Windows 11 x64 (.NET 10 Release, 8 de diciembre de 2026) dentro de una **única suite automatizada** en `Pruebas/ProgramaPruebas.cs` (`dotnet run --project Pruebas/Pruebas.csproj -c Release`), integrando los 9 grupos construidos por el Integrante B (**72 pruebas**) y los 7 grupos añadidos por el Integrante A en `c484b7f`, `b877c28`, `4521ead` y `1fc4ea6` (**26 pruebas individuales**):

| Grupo | Módulo Evaluado | Pruebas | Aprobadas | Fallidas | Casos Límite y Estrés Cubiertos |
| :--- | :--- | :---: | :---: | :---: | :--- |
| `COL-01..10` | `ColaPrioridadDespacho` (Int. B) | 10 | 10 | 0 | Express/Prioritario/Estándar, FIFO, cola vacía, estrés **20,000 paquetes**. |
| `PIL-01..10` | `PilaAuditoria` (Int. B) | 10 | 10 | 0 | LIFO, pila vacía, historial sin mutar, `Dispose`, estrés **10,000 registros**. |
| `IDX-01..10` | `TablaHashPaquetes` (Int. B) | 10 | 10 | 0 | Duplicados, normalización, colisiones, resize 75%, estrés **1,000 guías**. |
| `ABB-01..07` | `ArbolBinarioBusquedaPaquetes` (Int. B) | 7 | 7 | 0 | Rotaciones AVL, borrados, **10,000 guías ordenadas** (altura ≤ 20), `Dispose`. |
| `REC-01..06` | `ReconstructorRutaRecursiva` (Int. B) | 6 | 6 | 0 | Multi-salto, origen=destino, nodo no conexo, rango inválido, ciclos. |
| `PED-01..11` | `Pedido`, `Cliente`, `Transiciones` (Int. B) | 11 | 11 | 0 | Ciclo de vida, bloqueo de saltos, irreversibilidad de `Entregado`, CP inválido. |
| `BUF-01..08` | `BufferRecepcionCircular` (Int. B) | 8 | 8 | 0 | FIFO circular, buffer lleno (`false`), vacío, reutilización de ranuras, `Dispose`. |
| `ALM-01..07` | `InventarioAlmacen` (Int. B) | 7 | 7 | 0 | `A-01-1`, almacén lleno, parseo inválido, salida auditada, alerta antigüedad. |
| `INT-01..03` | Integración entre módulos (Int. B) | 3 | 3 | 0 | Flujo extremo a extremo Buffer → Almacén → Hash/AVL → Cola → Auditoría → Reversión. |
| `GRA-01..02` | `GrafoPonderadoLogistico` (Int. A, `c484b7f`) | 2 | 2 | 0 | Rechazo de lazo y peso negativo; `EliminarNodo` purga aristas incidentes; `Dispose`. |
| `DIJ-01..03` | `MotorDijkstra` (Int. A, `c484b7f`) | 3 | 3 | 0 | Ruta óptima 560 km, **grafo no conexo** (`DOM-ISL`, `EsAlcanzable=False`), grafo vacío y nodo inexistente. |
| `ASI-01..02` | `AsignadorCargaVehicular` (Int. A, `c484b7f`) | 2 | 2 | 0 | Exceso peso/volumen retorna `PENDIENTE` sin corromper carga; flota vacía retorna `SIN-VEHICULO`. |
| `QKS-01..04` | `OrdenadorQuickSort` (Int. A, `c484b7f`) | 4 | 4 | 0 | Casos separados: `QKS-01` vacío, `QKS-02` 1 elemento, `QKS-03` 500 inversos, `QKS-04` 500 duplicados. |
| `VOL-01..05` | Volumetría y `PlanificadorViajesDespacho` (Int. A, `b877c28`) | 5 | 5 | 0 | Cobro `max(Real, Vol)`, límites 1000 kg / 240 cm, camión 3t al 85% útil (15.3 m³) y multi-viaje 5,000 cajas. |
| `DRY-01..06` | Config JSON, DRY, `EstadoVehiculo` y Filtro Ruta (Int. A, `4521ead`) | 6 | 6 | 0 | `configuracion_logistica.json`, importación JSON con deduplicación parcial, `EnRuta`/`EnReparacion` y filtro origen+paradas Dijkstra. |
| `MAT-01..02` / `PRI-01..02` | Matriz Adyacencia Editable y Prioridad Peso/Volumen (Int. A, `1fc4ea6`) | 4 | 4 | 0 | Edición de pesos/∞ en matriz de adyacencia con recálculo Dijkstra y despacho por `UrgenciaYMayorPeso`, `UrgenciaYMayorVolumen` y `PesoYVolumenCombinado` + Best-Fit combinado. |
| **Total** | **Suite única `Pruebas/ProgramaPruebas.cs`** | **98** | **98** | **0** | **100% aprobadas (`98 aprobadas, 0 fallidas`) en .NET 10 Release x64.** |

---

## I.7 Gestión del Repositorio en GitHub

Historial en `main`: **18 commits** trazables — **12 commits de `Brayan` (66.7%)** (`bcef0bb`, `15f4851`, `0b94b2e`, `912a6a1`, `820b088`, `88e4081`, `fb00878`, `85af5c0`, `c484b7f`, `b877c28`, `4521ead`, `1fc4ea6`) y **6 commits de `kniaaide` (33.3%)** (`2e2b2f5`, `1aeddc8`, `a5b5fc9`, `4b64e53`, `386ec65`, `8c13571`), con `.gitignore` excluyendo binarios y entregables locales, más `README.md` técnico completo.

*Trazabilidad de autoría frente a la guía:* Para habilitar desarrollo en paralelo desde el Día 2, el Integrante A creó el modelo compartido `PaqueteEnvio` en `15f4851` y el motor `OrdenadorQuickSort` + `BancoPruebasRendimiento` en `88e4081`; el Integrante B implementó los TDAs de negocio (`Cliente`, `Pedido`, `TransicionesPedido`, `UbicacionAlmacen`, `RegistroAuditoria`), los índices `TablaHashPaquetes` y `ArbolBinarioBusquedaPaquetes` contrastados en el benchmark, y la base de 72 pruebas automatizadas en `Pruebas/ProgramaPruebas.cs`, ampliada a 83 casos por el Integrante A en `c484b7f`.

---

# Bloque II: Estructura de Datos (`AED-1026`)

## II.1 Justificación Técnica, Complejidad ($O$) y Memoria Dinámica

| Estructura (Autor) | Justificación Técnica | Complejidad Temporal | Espacial | Memoria / GC |
| :--- | :--- | :--- | :---: | :--- |
| `ListaDinamicaEnlazada<T>` (A) | Adyacencias, flota y carga vehicular sin desplazamientos contiguos. | Inicio/fin: $O(1)$; Buscar/Elim: $O(n)$ | $O(n)$ | Anula `Siguiente` y `Dato` en `Dispose`. |
| `ArregloDinamico<T>` (A) | Vértices, paquetes de pedido y trazas con acceso aleatorio directo. | Índice: $O(1)$; Agregar amort.: $O(1)$ | $O(n)$ | Crece ×2, contrae al 25%, `Array.Clear`. |
| `BufferRecepcionCircular` (B) | Andén de recepción con RAM fija ($8\cdot C + 24\text{ B}$) y control de flujo. | `Recibir` / `Extraer`: $O(1)$ | $O(C)$ | Sin picos de copia; `Array.Clear`. |
| `ColaPrioridadDespacho` (B) | Montículo binario mínimo con desempate FIFO; supera lista ordenada $O(n)$. | Encolar/Desencolar: $O(\log n)$; Frente: $O(1)$ | $O(n)$ | Arreglo propio + `Dispose`. |
| `PilaAuditoria` (B) | Reversión LIFO natural sobre nodos enlazados sin redimensionamientos. | Registrar/Deshacer/Cima: $O(1)$ | $O(n)$ | Desvincula nodos en `Dispose`. |
| `TablaHashPaquetes` (B) | Hash FNV-1a + encadenamiento; recuperación casi constante por guía. | Prom.: $O(1)$ / Peor: $O(n)$ (resize 75%) | $O(n)$ | Reenlaza nodos sin fugas. |
| `ArbolBinarioBusquedaPaquetes` (B) | ABB auto-balanceado **AVL**; evita degeneración $O(n)$ con guías ordenadas. | Insert/Buscar/Elim.: $O(\log n)$ | $O(n)$ | Pila $O(\log n)$; post-orden en `Dispose`. |
| `GrafoPonderadoLogistico` + `ColaMinimaInterna` (A) | Listas de adyacencia para red dispersa ($E \ll V^2$) + proyección matricial + heap mínimo de `struct`. | Adyacentes: $O(\text{grado}(u))$; Heap: $O(\log V)$ | $O(V + E)$ | Libera listas internas; sin *boxing*. |
| `InventarioAlmacen` (B) | Malla física 3D (`Zonas × Pasillos × Niveles`). | `ContenidoDe`: $O(1)$; Buscar/Libre: $O(N)$ | $O(N)$ | `Array.Clear` en `Dispose`. |

![Organización de memoria principal](diagramas/Diagrama_Memoria_Buffers_Fase2.svg)

---

## II.2 Pruebas de Escritorio de Estructuras Lineales (Fase 3: Heap y Pila)

### Prueba de Escritorio 1: `ColaPrioridadDespacho` (Encolar / Desencolar con desempate FIFO)

Tuplas `(Guía, Rango, Secuencia)` donde `0 = Express`, `1 = Prioritario`, `2 = Estándar`:

| Paso | Operación | Ajuste Interno del Montículo | Estado del Arreglo `_monticulo[0..n-1]` | Salida |
| :---: | :--- | :--- | :--- | :---: |
| 1 | `Encolar(E1, Estándar)` | Inserta en `[0]`, sin flotación. | `[(E1, r=2, s=0)]` | — |
| 2 | `Encolar(X1, Express)` | Inserta en `[1]`; `FlotarDesde(1)` intercambia con `[0]` (`r=0 < r=2`). | `[(X1, r=0, s=1), (E1, r=2, s=0)]` | — |
| 3 | `Encolar(P1, Prioritario)` | Inserta en `[2]`; padre `[0]` tiene `r=0 < r=1` (no flota). | `[(X1, 0, 1), (E1, 2, 0), (P1, 1, 2)]` | — |
| 4 | `Encolar(X2, Express)` | Inserta en `[3]`; flota sobre `[1]` (`r=0 < r=2`); frena ante `[0]` porque `s=3 > s=1`. | `[(X1, 0, 1), (X2, 0, 3), (P1, 1, 2), (E1, 2, 0)]` | — |
| 5 | `Desencolar()` | Extrae `[0]=X1`; sube `[3]=E1` a `[0]`; `HundirDesde(0)` baja con hijo menor `[1]=X2`. | `[(X2, 0, 3), (E1, 2, 0), (P1, 1, 2)]` | **X1** |
| 6 | `Desencolar()` | Extrae `[0]=X2`; sube `[2]=P1` a `[0]`; `HundirDesde(0)` mantiene `P1` (`r=1 < r=2`). | `[(P1, 1, 2), (E1, 2, 0)]` | **X2** |
| 7 | `Desencolar()` | Extrae `[0]=P1`; sube `[1]=E1` a `[0]`; limpia último slot (`default`). | `[(E1, 2, 0)]` | **P1** |
| 8 | `Desencolar()` | Extrae `[0]=E1`; limpia slot; `Cantidad = 0` (`EstaVacia = true`). | `[]` (vacía) | **E1** |

### Prueba de Escritorio 2: `PilaAuditoria` (Traza Transaccional LIFO y Reversión en `Pedido`)

| Paso | Operación Ejecutada | Cadena de Nodos desde `_cima` | Cant. | Estado de `Pedido` |
| :---: | :--- | :--- | :---: | :--- |
| 1 | `Registrar(ENV-1001: EnCola→Asignado)` | `[N1: EnCola→Asignado] → null` | 1 | `Asignado` (VEH-01) |
| 2 | `Registrar(ENV-1001: Asignado→EnRuta)` | `[N2: Asignado→EnRuta] → [N1: EnCola→Asignado] → null` | 2 | `EnRuta` |
| 3 | `Deshacer()` + `RevertirEstado()` | `[N1: EnCola→Asignado] → null` (`N2.Dato=null; N2.Sig=null`) | 1 | Restaurado a **`Asignado`** |
| 4 | `Deshacer()` + `RevertirEstado()` | `_cima = null` (`N1.Dato=null; N1.Sig=null`) | 0 | Restaurado a **`EnCola`** |

---

## II.3 Red Logística, Dijkstra (Verificación de 11 Aristas), Hash y AVL

![Topología y ruta óptima Dijkstra](diagramas/Grafo_Ruta_Dijkstra.svg)

| Iter. | Nodo Sel. | Dist. (km) | Relajaciones Exitosas (6 de 11 aristas) | Vector de Distancias Acumuladas (km) |
| :---: | :--- | ---: | :--- | :--- |
| 1 | **ALM-01** | 0.0 | ALM-01→ACO-01 (65.0); ALM-01→ACO-02 (132.0); ALM-01→ACO-03 (215.0) | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=∞ \| DOM-02=∞ \| DOM-03=∞ |
| 2 | **ACO-01** | 65.0 | ACO-01→DOM-01 (375.0) | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=375.0 \| DOM-02=∞ \| DOM-03=∞ |
| 3 | **ACO-02** | 132.0 | ACO-02→DOM-03 (406.0) | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=375.0 \| DOM-02=∞ \| DOM-03=406.0 |
| 4 | **ACO-03** | 215.0 | ACO-03→DOM-02 (560.0) | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=375.0 \| DOM-02=560.0 \| DOM-03=406.0 |
| 5 | **DOM-01** | 375.0 | Sin mejoras | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=375.0 \| DOM-02=560.0 \| DOM-03=406.0 |
| 6 | **DOM-03** | 406.0 | Sin mejoras | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=375.0 \| DOM-02=560.0 \| DOM-03=406.0 |
| 7 | **DOM-02** | 560.0 | Sin mejoras | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=375.0 \| DOM-02=560.0 \| DOM-03=406.0 |

> **Verificación explícita de las 5 aristas restantes del grafo (evaluadas y descartadas por no mejorar la distancia mínima):**
> 1. `ACO-01→ACO-03` (178 km): `65 + 178 = 243 > 215` (actual)
> 2. `ACO-02→ACO-03` (285 km): `132 + 285 = 417 > 215`
> 3. `ACO-03→DOM-01` (172 km): `215 + 172 = 387 > 375`
> 4. `ACO-03→DOM-03` (490 km): `215 + 490 = 705 > 406`
> 5. `DOM-01→DOM-02` (220 km): `375 + 220 = 595 > 560`
>
> Con ello se comprueba exhaustivamente que las 11 aristas del grafo fueron evaluadas sin omitir ninguna mejora.

- **Tabla Hash (`ENV-1001` a `ENV-1020`):** Factor de carga 12/16 (75%) en la 12.ª inserción; en `ENV-1013` redimensiona de **16 → 32**; colisiones resueltas por encadenamiento en cubetas 2, 8, 21 y 27.
- **Árbol AVL:** Inserción ascendente `ENV-1001`, `ENV-1002`, `ENV-1003` activa rotación izquierda dejando `ENV-1002` como raíz (altura 2); con 10,000 guías ordenadas (`ABB-06`), altura y comparaciones permanecen ≤ 20.
- **Asignación Best-Fit + Auditoría:** Consolida `VEH-01` al **97.6%** (780.5/800 kg), `VEH-02` al **68.0%** y `VEH-03` al **28.7%**, registrando cada evento en `PilaAuditoria`.

---

## II.4 Banco de Pruebas Empírico (10,000, 50,000 y 100,000 Registros)

### Tabla 1. QuickSort ($O(n \log n)$ en caso promedio) — Resultados Reales (.NET 10 Release x64)

| Registros ($n$) | Criterio | Real (ms) | CPU (ms)\* | Comparaciones ($C$) | Intercambios | Teórico $n \log_2 n$ | $C / (n \log_2 n)$ | OK |
| ---: | :--- | ---: | ---: | ---: | ---: | ---: | ---: | :---: |
| 10,000 | PesoKg | 6.410 | 15.625 | 200,196 | 34,743 | 132,877 | 1.51 | Sí |
| 50,000 | PesoKg | 44.858 | 46.875 | 1,154,626 | 223,018 | 780,482 | 1.48 | Sí |
| 100,000 | PesoKg | 59.111 | 78.125 | 2,386,675 | 495,300 | 1,660,964 | 1.44 | Sí |
| 10,000 | CodigoPostal | 2.775 | < 1.000 | 206,220 | 31,967 | 132,877 | 1.55 | Sí |
| 50,000 | CodigoPostal | 18.160 | 31.250 | 1,163,220 | 190,720 | 780,482 | 1.49 | Sí |
| 100,000 | CodigoPostal | 51.556 | 46.875 | 2,397,992 | 416,350 | 1,660,964 | 1.44 | Sí |
| 10,000 | Urgencia | 1.568 | < 1.000 | 186,802 | 60,425 | 132,877 | 1.41 | Sí |
| 50,000 | Urgencia | 16.710 | 31.250 | 1,041,401 | 359,953 | 780,482 | 1.33 | Sí |
| 100,000 | Urgencia | 29.560 | 31.250 | 2,187,939 | 776,757 | 1,660,964 | 1.32 | Sí |

> **Notas metodológicas de la Tabla 1:**
> 1. *Complejidad en caso promedio:* QuickSort posee peor caso teórico $O(n^2)$, pero mediante pivote por mediana de tres y partición Hoare mantiene empíricamente un comportamiento de **caso promedio $O(n \log n)$**, con razón $C / (n \log_2 n)$ entre **1.32 y 1.55** (próxima al valor esperado $2 \ln 2 \approx 1.386$).
> 2. *Espacio en pila vs. heap:* Al ordenar *in-place* con eliminación de recursión de cola, el espacio auxiliar en pila de llamadas es estrictamente **$O(\log n)$**; la lectura constante de **16.06 KB** en `GC.GetTotalMemory` refleja únicamente sobrecarga fija del heap administrado del CLR (cero asignaciones dinámicas proporcionales a $n$).
> 3. *\*CPU mayor al tiempo real:* `Process.TotalProcessorTime` en Windows combina la cuantización del reloj del sistema en ticks de 64 Hz (múltiplos de **15.625 ms**: 15.625, 31.250, 46.875, 78.125) con el tiempo acumulado por hilos secundarios del runtime .NET (compilación JIT en segundo plano, recolección de basura GC y otros hilos del proceso) en múltiples núcleos; por ello, en corridas menores a 100 ms el tiempo de CPU del proceso puede superar al tiempo real de pared medido con `Stopwatch`.

![Gráfica Benchmark QuickSort](diagramas/Grafica_Benchmark_QuickSort_Final.svg)

### Tabla 2. Contraste Unificado de Búsqueda (Mediana de 5 Corridas × 500 Consultas, Misma Línea Base)

| Registros ($n$) | Secuencial $O(n)$ (ms / Comp.) | Binaria $O(\log n)$ (ms / Comp. / Acel.) | ABB / AVL $O(\log n)$ (ms / Comp. / Acel.) | Tabla Hash $O(1)$ (ms / Comp. / Acel.) | Comp./Consulta (Sec : AVL : Hash) |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 10,000 | 17.109 ms (2,463,852) | 0.250 ms (6,231 / **68.4x**) | 0.339 ms (6,319 / **50.5x**) | **0.141 ms** (659 / **121.3x**) | 4,928 : 12.6 : **1.32** |
| 50,000 | 143.285 ms (12,446,391) | 0.357 ms (7,359 / **401.4x**) | 0.514 ms (7,477 / **278.8x**) | **0.118 ms** (585 / **1,214.3x**) | 24,893 : 15.0 : **1.17** |
| 100,000 | 328.086 ms (25,862,846) | 0.425 ms (7,905 / **772.0x**) | 0.671 ms (8,027 / **489.0x**) | **0.135 ms** (589 / **2,430.3x**) | 51,726 : 16.1 : **1.18** |

> *Consistencia y estabilidad sub-milisegundo:* Cada aceleración corresponde al cociente exacto `Tiempo_Secuencial / Tiempo_Método` de la misma fila (a 100k: `328.086 / 0.425 = 772.0x`, `328.086 / 0.671 = 489.0x`, `328.086 / 0.135 = 2,430.3x`). Reportar la **mediana de 5 corridas** (tras calentamiento JIT y recolección previa de GC) atenúa el ruido sub-milisegundo de caché L1/L2, planificador del SO y GC, evidenciando progresión monótona en Binaria (`0.250 → 0.357 → 0.425 ms`, favorecida por localidad contigua frente al AVL) y AVL (`0.339 → 0.514 → 0.671 ms`), mientras la Tabla Hash permanece casi constante (~0.12–0.14 ms).

![Gráfica Benchmark Búsqueda](diagramas/Grafica_Benchmark_Busqueda_Final.svg)

---

## II.5 Calidad de Código (POO / SOLID / Clean Code) y Video Demostrativo

| Principio SOLID | Clases / Contratos Concretos | Aplicación Verificable en el Código Fuente |
| :--- | :--- | :--- |
| **S** — Responsabilidad Única | `Form1.Designer.cs`, `RenderizadorGrafo`, `MotorDijkstra`, `GestorFlotaVehicular`, `TransicionesPedido` | Diseño visual aislado en `Form [Design]`; renderizado GDI+ separado de lógica de dominio; reglas de transición encapsuladas fuera de UI y contenedores. |
| **O** — Abierto / Cerrado | `IIndiceBusquedaPaquetes`, `TablaHashPaquetes`, `ArbolBinarioBusquedaPaquetes`, `BancoPruebasRendimiento` | Permite añadir nuevas estructuras de búsqueda o criterios en `CriterioOrdenamiento` sin modificar el motor de benchmarks ni la interfaz. |
| **L** — Sustitución de Liskov | `AdaptadorColaEntrada` ↔ `ColaPrioridadDespacho` (vía `IColaPrioridadDespacho`); `TablaHashPaquetes` ↔ `ArbolBinarioBusquedaPaquetes` | Cualquier implementación cumple invariantes del contrato (excepción en vacío, conteo de comparaciones y `Dispose()`) y es intercambiable en ejecución. |
| **I** — Segregación de Interfaces | 8 contratos pequeños en `Nucleo/Contratos` (`IGrafoPonderado`, `IAlgoritmoRuteo`, `IReconstructorRuta`, `IPilaAuditoria`, etc.) | Ninguna clase implementa métodos ajenos: `ReconstructorRutaRecursiva` expone solo `ReconstruirCamino` y `OrdenadorQuickSort` solo `Ordenar` / `EstaOrdenado`. |
| **D** — Inversión de Dependencias | `AsignadorCargaVehicular`, `MotorDijkstra`, `BancoPruebasRendimiento` | Servicios de alto nivel dependen de abstracciones (`IColaPrioridadDespacho`, `IPilaAuditoria`, `IGrafoPonderado`, `IReconstructorRuta`, `IIndiceBusquedaPaquetes`). |

> **Ejemplo concreto de refactorización en Fase 7 (commit `4b64e53`):** Se eliminó la clase duplicada `Nucleo/Modelos/PilaAuditoria.cs` centralizando la implementación en `Estructuras/PilaAuditoria.cs` (**S**); se amplió `IPilaAuditoria` con `ObtenerHistorial()` para que `FormHistorialAuditoria` consultara eventos sin acceder a nodos internos ni vaciar la pila (**I** y **D**); y en `Form1.cs`/`AsignadorCargaVehicular.cs` se sustituyó `AdaptadorColaEntrada` por `ColaPrioridadDespacho` detrás de `IColaPrioridadDespacho` sin modificar la lógica Best-Fit (**L**).

---

## Conclusiones y Referencias (APA 7.ª Edición)

- **Integrante A (Brayan Giovanni Tovar Romo — Matrícula `I25050387`):** La integración entre gestión de proyectos (viabilidad, riesgos, Gantt), contratos SOLID, configuración JSON sin magic numbers, servicios genéricos DRY, estructuras dinámicas desde cero, matriz de adyacencia editable, prioridad de reparto por peso y volumen, volumetría de cajas (L×A×H/5000) y filtro de despacho por origen/ruta permitió acoplar todos los módulos del equipo sin conflictos, consolidar 26 pruebas adicionales junto a la suite existente (**98/98**), y comprobar empíricamente el comportamiento en caso promedio $O(n \log n)$ de QuickSort (**59.11 ms** en 100k registros) y las aceleraciones por mediana de 5 corridas de **772.0x** (Binaria), **489.0x** (AVL) y **2,430.3x** (Tabla Hash).
- **Integrante B (Kenia Aide Martínez Vallesteros — Matrícula `I25050370`):** Implementar desde cero el montículo binario con desempate FIFO, la pila LIFO de auditoría, el buffer circular estático, la tabla hash FNV-1a y el árbol AVL, aplicando refactorización SOLID en la Fase 7 y consolidando la suite automatizada en `Pruebas/ProgramaPruebas.cs` (72 pruebas base ampliadas a **98 pruebas aprobadas** con casos de borde, volumetría, configuración JSON, DRY, matriz editable y prioridad peso/volumen), garantizó la estabilidad del flujo logístico de extremo a extremo.
- **Institucional:** El sistema acredita de manera integral las asignaturas de Estructura de Datos (`AED-1026`) e Ingeniería de Software (`IFE-1015`) del Tecnológico Nacional de México.

### Referencias
- Congreso de la Unión. (2010). *Ley Federal de Protección de Datos Personales en Posesión de los Particulares (LFPDPPP)*. Diario Oficial de la Federación.
- Cormen, T. H., Leiserson, C. E., Rivest, R. L., & Stein, C. (2022). *Introduction to algorithms* (4th ed.). The MIT Press.
- Gamma, E., Helm, R., Johnson, R., & Vlissides, J. (1994). *Design patterns: Elements of reusable object-oriented software*. Addison-Wesley.
- IEEE. (1998). *IEEE recommended practice for software requirements specifications* (IEEE Std 830-1998). IEEE Computer Society.
- Martin, R. C. (2008). *Clean code: A handbook of agile software craftsmanship*. Prentice Hall.
- Martin, R. C. (2017). *Clean architecture: A craftsman's guide to software structure and design*. Prentice Hall.
- Pressman, R. S., & Maxim, B. R. (2020). *Software engineering: A practitioner's approach* (9th ed.). McGraw-Hill Education.
- Project Management Institute. (2021). *A guide to the project management body of knowledge (PMBOK Guide)* (7th ed.). Project Management Institute.
- Secretaría de Comunicaciones y Transportes. (2017). *Norma Oficial Mexicana NOM-012-SCT-2-2017, Sobre el peso y dimensiones máximas con los que pueden circular los vehículos de autotransporte*. Diario Oficial de la Federación.
- Sedgewick, R., & Wayne, K. (2011). *Algorithms* (4th ed.). Addison-Wesley Professional.
- Sommerville, I. (2016). *Software engineering* (10th ed.). Pearson Education.
