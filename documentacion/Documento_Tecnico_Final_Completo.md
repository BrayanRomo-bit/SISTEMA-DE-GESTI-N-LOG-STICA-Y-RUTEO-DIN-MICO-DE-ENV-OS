# Reporte Técnico Final: Sistema de Gestión Logística y Ruteo Dinámico de Envíos

**Institución:** Tecnológico Nacional de México — Ingeniería en Informática (III Semestre)  
**Asignaturas evaluadas:** Estructura de Datos (`AED-1026`) y Fundamentos / Ingeniería de Software (`IFE-1015`)  
**Plataforma:** Windows 10/11 x64 (.NET 10 / C# Windows Forms, Nullable habilitado, SDK estándar sin dependencias externas)  
**Solución:** `SISTEMA DE GESTIÓN LOGÍSTICA.slnx`  
**Fecha de verificación y cierre:** 11 de diciembre de 2026  
**Integrante A (Lead de Arquitectura, Algoritmos de Ruteo & Gestión):** Brayan Giovanni Tovar Romo — Matrícula: `I25050387` (`BrayanRomo-bit`)  
**Integrante B (Lead de Gestión de Datos, Despacho & Aseguramiento de Calidad):** Kenia Aide Martínez Vallesteros — Matrícula: `I25050370` (`kniaaide`)  
**Repositorio Central en GitHub:** https://github.com/BrayanRomo-bit/SISTEMA-DE-GESTI-N-LOG-STICA-Y-RUTEO-DIN-MICO-DE-ENV-OS  
**Video Demostrativo en YouTube:** *[Insertar enlace público de YouTube al subir la grabación continua con cámara activa en esquina inferior derecha]*

---

## Resumen Ejecutivo

El proyecto integrador **Sistema de Gestión Logística y Ruteo Dinámico de Envíos** concibe, especifica, diseña, implementa y valida una aplicación de escritorio orientada a objetos en **C# / .NET 10 Windows Forms (x64)** cuya capa de estructuras de datos y algoritmos del dominio opera **sin colecciones de caja negra** (`List<T>`, `Dictionary<K,V>`, `PriorityQueue<T,P>` o `Queue<T>`).

Al cierre técnico del 11 de diciembre de 2026, el sistema presenta los siguientes resultados verificados:

- **Compilación limpia:** **0 errores y 0 advertencias** en compilación `Release` (.NET 10 x64) tanto en la aplicación WinForms (`SISTEMA DE GESTIÓN LOGÍSTICA.csproj`) como en la suite de consola (`Pruebas/Pruebas.csproj`).
- **Trazabilidad en Git:** **28 commits** consolidados en `main` (**18 de `Brayan`** y **10 de `kniaaide`**), integrando las mejoras finales de interfaz, rutas multidestino sin retroceso y banco de pruebas de 4 métodos.
- **Calidad automatizada:** **101 de 101 pruebas aprobadas (0 fallidas)** en una sola suite ejecutable (`Pruebas/ProgramaPruebas.cs`): 72 pruebas base del Integrante B + 29 pruebas del Integrante A (casos de borde de grafo/Dijkstra/asignación/QuickSort, volumetría `L×A×H/5000`, flota estándar 3t/5t/20t al 85% útil, `configuracion_logistica.json`, importación/exportación JSON DRY con deduplicación parcial, `EstadoVehiculo`, filtro de despacho por ruta Dijkstra, matriz de adyacencia editable, prioridad por peso/volumen, rutas multidestino sin retroceso `RUT-01..02` y suite comparativa completa de benchmarks `BMK-01`).
- **Interfaz operativa de 5 pestañas integradas:** (1) *Red Logística y Flota*, (2) *Ruteo Óptimo (Dijkstra)* con edición interactiva directa sobre el lienzo GDI+, alerta visual de grafo no conexo (`DOM-ISL`) y modal `FormMatrizAdyacencia`, (3) *Asignación de Carga* con vista previa volumétrica, importación/exportación JSON DRY y 4 prioridades de reparto, (4) *Transportes y Recorridos* con mapa en tiempo real, avance por vértices manual o automático cada segundo, descarga automática en destino e historiales embebidos en vivo (*Auditoría y Recorridos* filtrable por vehículo y *Bitácora de Asignación*), y (5) *Ordenamiento y Benchmarks* con contraste en vivo de **4 métodos de búsqueda** (Secuencial, Binaria, ABB/AVL y Tabla Hash), progreso asíncrono, gráfica GDI+ con escala logarítmica automática y exportación a **CSV y PNG**.
- **Desempeño empírico real en 100,000 registros (.NET 10 Release x64):** QuickSort ordena 100,000 paquetes en **82.22 ms** (*PesoKg*), **64.58 ms** (*Código Postal*) y **59.22 ms** (*Urgencia*), manteniendo $C / (n \log_2 n)$ entre **1.32 y 1.55**. En búsqueda (mediana de 5 corridas × 500 consultas frente a **450.654 ms** secuencial), la Búsqueda Binaria logra **1,255.3×** (**0.359 ms**), el Árbol AVL **981.8×** (**0.459 ms**) y la Tabla Hash FNV-1a **3,520.7×** (**0.128 ms**, con apenas 1.18 comparaciones por consulta).

### Mapa de Cumplimiento de Rúbricas Analíticas (100 + 100 puntos)

| Criterio de Rúbrica | Peso | Responsable | Evidencia Verificada en Código y Reporte |
| :--- | :---: | :--- | :--- |
| **IS-1:** Viabilidad y Gestión | 25 pts | Integrante A | Viabilidad técnica, operativa (5 pestañas), legal (LFPDPPP / NOM-012 / MIT) y económica (VAN \$248,140, B/C 2.56, Payback 9.7 meses) + Gantt de 1 semana (Fig. 1). |
| **IS-2:** Administración de Riesgos | 20 pts | Integrante A | Matriz cuantitativa `P × I` con 9 riesgos (tecnológicos, operativos, gestión), severidades y planes preventivo/reactivo vinculados al código. |
| **IS-3:** Requisitos y Diseño UML | 25 pts | Int. B & Int. A | Catálogo IEEE 830 actualizado (**34 RF**, **8 RNF**), máquinas de estado de Pedido y Vehículo (Figs. 2–3), **20 Casos de Uso** con 8 escenarios formales (Fig. 4), UML de Paquetes, Clases y Flujos (Figs. 5–7). |
| **IS-4:** Plan y Ejecución de Pruebas | 20 pts | Int. B & Int. A | Suite unificada en `Pruebas/ProgramaPruebas.cs` con **101/101 pruebas aprobadas** (72 base Int. B + 29 Int. A cubriendo casos límite, volumetría, JSON DRY, matriz editable, rutas sin retroceso y benchmark completo). |
| **IS-5:** Repositorio y Reporte APA | 10 pts | Int. A & Int. B | **28 commits** trazables en `main` (18 A / 10 B), carpeta `docs/` con 11 diagramas SVG, `README.md` actualizado, reporte técnico y referencias APA 7.ª ed. |
| **ED-1:** Estructuras Lineales y No Lineales | 30 pts | Int. A & Int. B | Lista enlazada, arreglo dinámico, buffer circular, cola de prioridad (heap binario), pila LIFO, tabla hash FNV-1a, ABB/AVL, malla 3D de almacén y grafo ponderado con `IDisposable` (Fig. 8). |
| **ED-2:** Ruteo, Búsqueda y Ordenamiento | 25 pts | Int. A & Int. B | Dijkstra $O((V+E)\log V)$ con verificación de las 11 aristas + Reconstructor recursivo + heurística multidestino sin retroceso (Fig. 9), pruebas de escritorio (Heap, Pila, Hash, AVL) y QuickSort Hoare + mediana de tres. |
| **ED-3:** Banco de Pruebas 10k–100k | 20 pts | Int. A & Int. B | Mediciones reales en 10k, 50k y 100k (.NET 10 Release, 11-Dic-2026) con mediana de 5 corridas sobre los 4 métodos de búsqueda, tiempos reales/CPU y gráficas SVG (Figs. 10–11). |
| **ED-4:** Calidad POO / SOLID / Clean Code | 15 pts | Int. A & Int. B | Mapeo S-O-L-I-D + DRY (`configuracion_logistica.json`, `ServicioPersistenciaJson`), refactorizaciones reales (`4b64e53`, `e1c618c`), diseñador `Form [Design]` aislado y cero fugas de memoria. |
| **ED-5:** Video Demostrativo YouTube | 10 pts | Int. A & Int. B | Checklist técnico, secuencia de demostración en vivo sobre las 5 pestañas y participación equitativa con cámara activa en esquina inferior derecha. |

---

# Bloque I: Ingeniería de Software (`IFE-1015`)

## I.1 Estudio Integral de Viabilidad y Análisis Costo/Beneficio

- **Viabilidad Técnica:** Desarrollado en **C# / .NET 10 Windows Forms (x64)** sin licencias propietarias ni motores de base de datos externos. Funciona en equipos estándar Windows 10/11 (CPU 2 núcleos, 8 GB RAM, 500 MB en disco). Los **8 contratos abstractos** en `Nucleo/Contratos` garantizan desacoplamiento total entre UI, servicios, algoritmos y estructuras de datos.
- **Viabilidad Operativa:** La interfaz unificada `Form1` organiza todo el ciclo logístico en **5 pestañas secuenciales** (*1. Red Logística y Flota*, *2. Ruteo Óptimo Dijkstra*, *3. Asignación de Carga*, *4. Transportes y Recorridos*, *5. Ordenamiento y Benchmarks*) más la ventana modal `FormMatrizAdyacencia`. Al unificar el mapa de camiones y los historiales de auditoría/asignación dentro de la Pestaña 4 (eliminando diálogos redundantes), la curva de aprendizaje para los tres actores operativos se mantiene por debajo de 2 horas.
- **Viabilidad Legal y Normativa:** El SDK .NET opera bajo licencia **MIT**. El sistema aplica minimización de datos personales conforme a la **LFPDPPP** (Congreso de la Unión, 2010) en `Cliente` y `PaqueteEnvio` (solo identificador, nombre y código postal); impone controles estrictos de peso, dimensiones (máx. 1,000 kg y 240 cm por lado) y volumen útil vehicular (85% en camiones de 3t, 5t y 20t) alineados a la **NOM-012-SCT-2-2017** (SCT, 2017); y registra evidencia auditable con marca temporal UTC en `PilaAuditoria`.

### Análisis Financiero Costo/Beneficio (Horizonte 3 Años, TREMA 12%, MXN)

Evaluación para una operación logística piloto mediana (flota de 10 vehículos, 1,200 envíos mensuales):

| Concepto Financiero (MXN) | Año 0 | Año 1 | Año 2 | Año 3 | Total Nominal |
| :--- | ---: | ---: | ---: | ---: | ---: |
| Ingeniería y desarrollo de software (2 ingenieros, 1 semana intensiva) | \$84,000 | \$0 | \$0 | \$0 | \$84,000 |
| Equipamiento de cómputo en almacén y respaldo | \$22,000 | \$0 | \$0 | \$0 | \$22,000 |
| Capacitación operativa y puesta en marcha | \$10,000 | \$0 | \$0 | \$0 | \$10,000 |
| Mantenimiento evolutivo, soporte y pruebas anuales | \$0 | \$18,000 | \$18,000 | \$18,000 | \$54,000 |
| **Total Costos (C)** | **\$116,000** | **\$18,000** | **\$18,000** | **\$18,000** | **\$170,000** |
| Ahorro en combustible por rutas óptimas Dijkstra (~11% en km) | \$0 | \$96,000 | \$100,800 | \$105,840 | \$302,640 |
| Ahorro en tiempos de búsqueda, ubicación y clasificación de lotes | \$0 | \$42,000 | \$44,100 | \$46,305 | \$132,405 |
| Reducción de penalizaciones por retraso Express y sobrecarga | \$0 | \$24,000 | \$25,200 | \$26,460 | \$75,660 |
| **Total Beneficios (B)** | **\$0** | **\$162,000** | **\$170,100** | **\$178,605** | **\$510,705** |
| **Flujo Neto de Efectivo (B − C)** | **−\$116,000** | **+\$144,000** | **+\$152,100** | **+\$160,605** | **+\$340,705** |
| **Flujo Neto Descontado (VP al 12%)** | **−\$116,000** | **+\$128,571** | **+\$121,253** | **+\$114,316** | **+\$248,140** |

- **Relación Beneficio / Costo (VP 12%):** **2.56** (\$407,373 / \$159,233)
- **VAN (12%):** **\$248,140 MXN** | **ROI Neto (3 años):** **200.4%** | **Payback:** **9.7 meses**

---

## I.2 Matriz Cuantitativa de Administración de Riesgos (`P × I`)

Escala 1–5 en Probabilidad (`P`) e Impacto (`I`). Severidad (`S = P × I`): Bajo (1–4), Medio (5–9), Alto (10–15), Crítico (16–25).

| ID | Tipo | Riesgo Identificado | P | I | S (P×I) | Plan de Mitigación (Preventivo) | Plan de Contingencia (Reactivo) |
| :--- | :--- | :--- | :---: | :---: | :---: | :--- | :--- |
| **R-01** | Tecnológico | Incompatibilidad al integrar TDAs del Integrante B con el núcleo y UI del Integrante A. | 4 | 4 | **16 (Crítico)** | Publicar 8 interfaces SOLID en `Nucleo/Contratos` desde el Día 2 y validar con pruebas `INT-01..03`. | Emplear adaptadores temporales (`AdaptadorColaEntrada`) y revisión conjunta de contratos. |
| **R-02** | Tecnológico | Degradación a $O(n^2)$ o `StackOverflow` en QuickSort con 100k registros o claves repetidas. | 3 | 5 | **15 (Alto)** | Partición Hoare, pivote por mediana de tres y eliminación de recursión de cola (pila $O(\log n)$). | Validar `EstaOrdenado` en cada corrida y verificar casos límite (`QKS-01..04`). |
| **R-03** | Tecnológico | Degeneración a $O(n)$ en ABB con guías ordenadas o saturación de colisiones en Tabla Hash. | 4 | 3 | **12 (Alto)** | Auto-balanceo AVL (`LL/RR/LR/RL`) en ABB y dispersión FNV-1a con rehash automático al 75% en Hash. | Comprobar altura ≤ 20 en 10,000 guías (`ABB-06`) e intercambiar índice vía `IIndiceBusquedaPaquetes`. |
| **R-04** | Tecnológico | Fugas de memoria en listas/árboles dinámicos o handles GDI+ en WinForms. | 3 | 4 | **12 (Alto)** | Implementar `IDisposable` en todos los TDAs, anular enlaces en `Limpiar()`, `Array.Clear()` y `using` en GDI+. | Ejecutar pruebas post-`Dispose` (`PIL-06..07`, `ABB-07`, `ALM-07`, `GRA-02`) y liberar en `FormClosed`. |
| **R-05** | Tecnológico | Grafo no conexo, pesos negativos o ciclos en predecesores durante el ruteo. | 3 | 4 | **12 (Alto)** | Validar pesos positivos, distancias ∞ en `MotorDijkstra` y arreglo de visitados en `ReconstructorRutaRecursiva`. | Mostrar alerta roja de *GRAFO NO CONEXO* en UI + fila `FIN` en traza (`DIJ-02`, `REC-05`). |
| **R-06** | Operativo | Sobrecarga de peso/volumen útil en flota o desbordamiento de buffer/almacén. | 3 | 4 | **12 (Alto)** | Validación dual kg y volumen útil 85% en `VehiculoFlota` y control de flujo en `BufferRecepcionCircular`. | Marcar paquete *Rechazado* (`PENDIENTE`) sin corromper cargas previas (`ASI-01`, `VOL-03`). |
| **R-07** | Operativo | Congelamiento de UI en benchmarks 100k o ruptura de `Form [Design]`. | 3 | 3 | **9 (Medio)** | Ejecución asíncrona con `Task.Run` + `IProgress<string>` y diseño aislado en `Form1.Designer.cs`. | Deshabilitar botones durante ejecución con barra de progreso y respaldar layout en Git. |
| **R-08** | Operativo | Reversión ilegal de pedido `Entregado`, origen inválido de paquete/vehículo o pérdida de orden FIFO. | 2 | 4 | **8 (Medio)** | Máquina de estados en `TransicionesPedido`, validación de origen solo Almacén/Acopio y secuencia monótona en Heap. | Bloquear operación con excepción de dominio o aviso claro y auditar en `PilaAuditoria`. |
| **R-09** | Gestión | Desbalance de commits entre integrantes o retrasos de integración final. | 3 | 3 | **9 (Medio)** | Commits atómicos por fase en rama `main` y seguimiento diario del cronograma Gantt. | Aprovechar holgura del Día 6 para unificar pruebas (`101/101`) y cerrar documentación. |

---

## I.3 Planificación y Cronograma de Proyecto (WBS y Diagrama de Gantt)

La ejecución se organizó en **1 semana (7 días naturales)** abarcando las 7 fases oficiales del proyecto integrador:

![Figura 1. Diagrama de Gantt de 1 semana (Fases 1 a 7)](diagramas/Diagrama_Gantt_Fase1.svg)

*Figura 1. Cronograma de actividades (WBS), dependencias entre integrantes y cierre con 101 pruebas automatizadas.*

| Fase | Paquete de Trabajo (WBS) | Responsable | Ventana | Predecesoras | Entregable Verificable |
| :--- | :--- | :--- | :---: | :--- | :--- |
| Fase 1 | Viabilidad, Costo/Beneficio, Riesgos, Gantt + Catálogo IEEE 830 y Casos de Uso | Int. A + Int. B | Día 1 | Inicio | Plan de Dirección y Catálogo IEEE 830 |
| Fase 2 | UML, 8 Contratos SOLID, TDAs Dinámicos + Buffer, Almacén, Pedido y Cliente | Int. A + Int. B | Día 2 | Fase 1 | Repositorio base con interfaces y modelos |
| Fase 3 | Cola de Prioridad (Heap), Pila Auditoría, Volumetría, JSON DRY y Asignación Best-Fit | Int. B → Int. A | Día 3 | Fase 2 | Módulo de despacho y carga validado |
| Fase 4 | Índices Hash FNV-1a / Árbol AVL y Contraste Empírico $O(n)$ vs. $O(\log n)$ vs. $O(1)$ | Int. B + Int. A | Día 4 | Fase 2 | Módulo de búsqueda indexada verificado |
| Fase 5 | Grafo Ponderado, Matriz Editable, Dijkstra, Reconstructor Recursivo y Recorridos | Int. A + Int. B | Día 4–5 | Fase 3 | Ruteo óptimo, mapa editable y transportes |
| Fase 6 | QuickSort y Banco de Pruebas 10k / 50k / 100k (4 métodos) con CSV y PNG | Int. A & Int. B | Día 5–6 | Fase 5 | Submódulo de benchmarks y gráficas GDI+ |
| Fase 7 | Suite Unificada 101/101, UI 5 Pestañas, SOLID, `docs/`, PDF y Video YouTube | Int. A & Int. B | Día 6–7 | Fase 6 | Repositorio final, `README.md`, PDF y Video |

---

## I.4 Catálogo Formal de Requerimientos (IEEE Std 830-1998) y Máquinas de Estado

Actores operativos: **Operador de Recepción**, **Despachador** y **Supervisor / Analista**. El catálogo completo detallado se encuentra en [Catalogo_Requerimientos_IEEE830.md](../Catalogo_Requerimientos_IEEE830.md) e integra **34 Requerimientos Funcionales (`RF-01` a `RF-34`)** y **8 Requerimientos No Funcionales (`RNF-01` a `RNF-08`)**:

| ID | Módulo | Requerimiento Funcional | Criterio de Aceptación | Clase / Pruebas |
| :--- | :--- | :--- | :--- | :--- |
| **RF-01..03** | Despacho | Encolar paquetes y extraer primero Express, luego Prioritario y Estándar respetando FIFO en empates. | Salida `X1, X2, P1, E1`; orden estable hasta 20,000 paquetes. | `ColaPrioridadDespacho` (`COL-01..03, 10`) |
| **RF-04..06** | Despacho / UI | Consultar frente sin extraer, rechazar cola vacía, vaciar y mostrar pendientes + contador en UI. | `InvalidOperationException` en vacía; tabla legible y contador en Pestaña 3. | `ColaPrioridadDespacho`, `Form1` (`COL-04..09`) |
| **RF-07..09** | Auditoría | Apilar cada asignación, salida y cambio de estado vehicular con hora UTC, revertir última operación (LIFO) y consultar historial en vivo sin mutar la pila. | `Deshacer` restaura estado previo; pestaña embebida en Pestaña 4 con filtro por vehículo. | `PilaAuditoria`, `Form1` (`PIL-01..10`, `ALM-05`) |
| **RF-10, 11** | Pedidos / Cliente | Agrupar paquetes variables en pedido y validar datos mínimos de cliente (ID, nombre, CP 1000–99999). | 50 paquetes en pedido; CP 0 o ID vacío lanzan excepción (LFPDPPP). | `Pedido`, `Cliente` (`PED-09..11`) |
| **RF-12..14** | Indexación | Indexar guías únicas normalizadas, buscar/eliminar sin errores y mantener rendimiento en ≥10,000 guías. | Duplicado lanza `ArgumentException`; Hash rehash 75%; AVL altura ≤ 20. | `TablaHashPaquetes`, `ABB` (`IDX-01..10`, `ABB-01..07`) |
| **RF-15** | Pedidos | Controlar transiciones válidas del ciclo de vida; un pedido `Entregado` o `Cancelado` es final e irreversible. | Salto de estado o revertir `Entregado` lanza `InvalidOperationException`. | `TransicionesPedido`, `Pedido` (`PED-01..08`) |
| **RF-16, 17** | Ruteo | Reconstruir recursivamente el camino origen→destino, detectar inalcanzables y ciclos en predecesores. | Retorna `ALM-01→ACO-03→DOM-02`; ciclo lanza excepción. | `ReconstructorRutaRecursiva` (`REC-01..06`) |
| **RF-18** | Recepción | Recibir paquetes en buffer circular fijo FIFO con control de flujo (rechazo al llenarse). | Capacidad 3 rechaza 4.º paquete con `false`; reutiliza ranuras en $O(1)$. | `BufferRecepcionCircular` (`BUF-01..08`) |
| **RF-19..22** | Almacén | Asignar ubicación `Zona-Pasillo-Nivel`, consultar, registrar salida auditada y alertar antigüedad. | Asigna `A-01-1`; salida libera y audita; umbral 60 min filtra 120 vs. 10 min. | `InventarioAlmacen` (`ALM-01..07`) |
| **RF-23** | Red Logística | Alta y baja de nodos (Almacén, Acopio, Domicilio) y aristas ponderadas (dirigidas/bidireccionales). | Rechaza lazos y pesos ≤ 0; eliminar nodo purga aristas incidentes. | `GrafoPonderadoLogistico` (`GRA-01..02`) |
| **RF-24** | Flota Vehicular | Registrar, consultar, descargar y eliminar unidades con límites de peso/volumen y origen válido (Almacén o Acopio). | Rechaza ID duplicado, impide asignar domicilio como base y libera memoria en `Dispose`. | `GestorFlotaVehicular`, `VehiculoFlota` |
| **RF-25** | Ruteo Dijkstra | Calcular camino mínimo ponderado con traza tabular, detección visual de grafo no conexo (`DOM-ISL`) y botón limpiar ruta. | `ALM-01→DOM-02` = 560 km; nodo aislado muestra alerta roja y fila `FIN` con ∞. | `MotorDijkstra`, `Form1` (`DIJ-01..03`) |
| **RF-26** | Asignación Carga | Consumir la cola según `PrioridadReparto` (`UrgenciaFifo`, `MayorPeso`, `MayorVolumen`, `PesoYVolumenCombinado`), filtrar opcionalmente por ruta Dijkstra y aplicar Best-Fit combinado kg + vol. útil. | Rechaza excesos de capacidad sin corromper carga previa; retiene paquetes fuera de ruta. | `AsignadorCargaVehicular` (`ASI-01..02`, `DRY-05`, `PRI-01..02`) |
| **RF-27** | Ordenamiento | Ordenar lotes masivos mediante QuickSort por `PesoKg`, `CodigoPostal` o `Urgencia`. | `EstaOrdenado` verdadero en vacíos, 1 elemento, invertidos, 100% duplicados y 100k ítems. | `OrdenadorQuickSort` (`QKS-01..04`) |
| **RF-28** | Benchmarks | Generar lotes aleatorios deterministas de 10k, 50k y 100k registros, cronometrar tiempo real/CPU/memoria y exportar CSV. | Ejecución asíncrona (`Task.Run`) con barra de progreso y CSV válido. | `BancoPruebasRendimiento`, `Form1` (`BMK-01`) |
| **RF-29** | Volumetría | Capturar cajas `L×A×H` cm (máx. 240 cm y 1,000 kg), calcular peso volumétrico `L×A×H/5000`, base de cobro (`max(Real, Vol)`) y validar origen solo desde Almacén/Acopio con `origen != destino`. | Rechaza >1,000 kg o >240 cm; vista previa en vivo en Pestaña 3 sin tarifa monetaria expuesta. | `PaqueteEnvio`, `Form1` (`VOL-01..02`, `DRY-06`) |
| **RF-30** | Plan Multi-Viaje | Consolidar lotes masivos (hasta 5,000 cajas) en viajes secuenciales sobre camiones estándar 3t/5t/20t al 85% de volumen útil. | Distribuye 5,000 cajas sin exceder peso ni volumen útil de ninguna unidad. | `PlanificadorViajesDespacho` (`VOL-03..05`) |
| **RF-31** | Edición en Mapa / Matriz | Editar vértices (nombre/tipo) y conexiones haciendo clic directo sobre el mapa GDI+, así como editar pesos o desconectar con `∞`/`-` mediante `FormMatrizAdyacencia`. | Cambios recalculan Dijkstra y redibujan el mapa al instante. | `FormMatrizAdyacencia`, `RenderizadorGrafo` (`MAT-01..02`) |
| **RF-32** | Config y JSON DRY | Centralizar límites, factores y camiones en `configuracion_logistica.json` sin magic numbers e importar/exportar lotes JSON con deduplicación parcial por Tabla Hash. | Omite guías duplicadas e inválidas sin abortar registros válidos. | `ConfiguracionLogistica`, `ServicioPersistenciaJson` (`DRY-01..03`) |
| **RF-33** | Transportes en Vivo | Gestionar estados `Disponible`, `EnRuta` y `EnReparacion`; construir ruta por vértices evitando paradas redundantes y retrocesos; avanzar paso a paso o en `Auto (1s)` descargando paquetes al llegar a su destino y mostrando rastro e historiales en tiempo real. | Limpia rastro al regresar a base; audita salida, avance, entrega y retorno. | `VehiculoFlota`, `PlanificadorViajesDespacho`, `Form1` (`DRY-04`, `RUT-01..02`) |
| **RF-34** | Benchmark 4 Métodos y PNG | Permitir comparar en Pestaña 5 todos los métodos simultáneamente (`Binaria + ABB/AVL + Hash` vs. `Secuencial`) o individualmente, renderizar gráfica en escala `log10` automática y exportar gráfica a PNG. | Tabla y gráfica muestran los 4 métodos y generan imagen `1200×820` PNG. | `BancoPruebasRendimiento`, `RenderizadorGraficaBenchmark` (`BMK-01`) |

- **Requerimientos No Funcionales:** `RNF-01` (cero cajas negras en `Estructuras/` y `Algoritmos/`), `RNF-02`/`RNF-03` (complejidades $O(1)$ promedio en Hash, $O(\log n)$ en cola/AVL/binaria, $O((V+E)\log V)$ en Dijkstra y $O(n \log n)$ promedio en QuickSort), `RNF-04` (`IDisposable` y `ObjectDisposedException`), `RNF-05` (robustez ante entradas inválidas y grafos no conexos), `RNF-06` (principios SOLID y DRY), `RNF-07` (portabilidad Windows 10/11 x64 .NET 10) y `RNF-08` (privacidad LFPDPPP).

![Figura 2. Máquina de estados del pedido](diagramas/Diagrama_Estados_Pedido.svg)

*Figura 2. Ciclo de vida controlado del pedido (`TransicionesPedido`, RF-15).*

![Figura 3. Máquina de estados del vehículo y recorrido por vértices](diagramas/Diagrama_Estados_Vehiculo.svg)

*Figura 3. Ciclo operativo del vehículo (`EstadoVehiculo`, RF-33) con descarga automática en destino y limpieza de rastro.*

---

## I.5 Modelado UML (Casos de Uso, Arquitectura, Clases y Flujos del Sistema)

### I.5.1 Diagrama de Casos de Uso (20 Casos de Uso) y Escenarios Formales

![Figura 4. Diagrama UML de Casos de Uso del Sistema](diagramas/Diagrama_Casos_Uso_Fase1.svg)

*Figura 4. Diagrama de Casos de Uso integrado (3 actores, 20 casos de uso `UC-01..UC-20` en 4 subsistemas).*

1. **UC-01 — Recibir paquete en buffer circular (Operador de Recepción):** Precondición: buffer inicializado con capacidad $C > 0$. Flujo: `BufferRecepcionCircular.Recibir()` calcula `(_cabeza + _cantidad) % C` en $O(1)$ y retorna `true`. Alterno: buffer lleno → retorna `false` (control de flujo). Postcondición: paquete encolado en FIFO.
2. **UC-02 y UC-04 — Ubicar y dar salida en almacén 3D (Operador / Despachador):** Precondición: celda libre en `InventarioAlmacen` para alta o guía existente para salida. Flujo: `Recibir()` asigna `Zona-Pasillo-Nivel` e indexa la guía (`UC-10`); `RegistrarSalida()` libera la celda y apila el evento en `PilaAuditoria` (`UC-13`). Alternos: guía duplicada o almacén lleno → excepción/rechazo.
3. **UC-06 y UC-20 — Capturar paquete con volumetría o importar lote JSON DRY (Operador / Despachador):** Precondición: nodos de origen (Almacén o Acopio) y destino distintos. Flujo: `PaqueteEnvio.CalcularCotizacion()` calcula volumen y `L×A×H/5000` en vivo; `ServicioPersistenciaJson.ImportarPaquetes()` lee JSON, consulta `_indiceGuias` para omitir duplicados e inválidos e inserta los nuevos en la cola. Postcondición: cola y tabla de pendientes actualizadas.
4. **UC-07 — Asignar carga vehicular Best-Fit con filtro de ruta (Despachador):** Precondición: cola con pendientes y flota registrada. Flujo: desencola según `PrioridadReparto`, filtra opcionalmente por origen y paradas de la ruta Dijkstra activa, aplica Best-Fit combinado (peso + volumen útil 85%) y registra en `PilaAuditoria` (`UC-13`). Alterno: sin capacidad → marca `PENDIENTE` sin alterar carga existente.
5. **UC-09 y UC-18 — Calcular ruta óptima Dijkstra y editar red/matriz en vivo (Despachador):** Precondición: grafo con pesos positivos. Flujo: el operador puede editar vértices con clic en el mapa o modificar pesos/`∞` en `FormMatrizAdyacencia`; `MotorDijkstra` calcula el camino mínimo en $O((V+E)\log V)$ y delega a `ReconstructorRutaRecursiva`. Alterno: nodo aislado (`DOM-ISL`) → alerta roja de *GRAFO NO CONEXO* + fila `FIN` con `∞`.
6. **UC-19 — Gestionar recorridos de transportes por vértice en tiempo real (Despachador):** Precondición: camión `Disponible` con paquetes asignados. Flujo: *Enviar a Ruta* invoca `PlanificadorViajesDespacho.ConstruirRutaVertices()` eliminando paradas ya visitadas de paso y evitando retrocesos; *Avanzar Vértice* o *Auto (1s)* mueve el camión vértice a vértice, ejecuta `DescargarPaquetesEnDestino()`, traza el rastro verde en el mapa y registra cada evento en auditoría; *Completar / Regresar* limpia el rastro y retorna el camión `Disponible` a su base.
7. **UC-14 y UC-15 — Revertir operación y consultar historiales en tiempo real (Supervisor):** Precondición: pila con registros y pedido no `Entregado`. Flujo: `PilaAuditoria.Deshacer()` extrae la cima LIFO y `Pedido.RevertirEstado()` restaura el estado previo; en Pestaña 4 los historiales *Auditoría y Recorridos* (filtrable por camión) y *Bitácora de Asignación* se actualizan automáticamente sin mutar la pila.
8. **UC-17 — Ejecutar benchmark empírico de 4 métodos y exportar CSV/PNG (Supervisor / Analista):** Precondición: criterio de QuickSort, modo de búsqueda (`Todos` o individual) y consultas configurados en Pestaña 5. Flujo: `Task.Run` ejecuta 10k, 50k y 100k registros reportando progreso vía `IProgress<string>`, valida orden al 100%, renderiza gráficas duales GDI+ (con escala `log10` automática en búsqueda) y habilita exportación a `.csv` y `.png`.

### I.5.2 Arquitectura y Organización del Proyecto (Diagrama de Paquetes)

| Carpeta / Archivo | Componentes Clave | Responsabilidad (SRP) |
| :--- | :--- | :--- |
| `Program.cs` | `Program.Main` | Punto de entrada `[STAThread]`; inicializa `ApplicationConfiguration` y lanza `Form1`. |
| `Form1.cs` / `Form1.Designer.cs` | `Form1` (5 pestañas) | Diseño visual aislado en `Form [Design]`; coordinación de eventos, edición interactiva en mapa, `Timer` auto-paso 1s e historiales en vivo. |
| `Nucleo/Contratos/` | 8 interfaces (`IGrafoPonderado`, `IAlgoritmoRuteo`, `IReconstructorRuta`, `IColaPrioridadDespacho`, `IAsignadorCarga`, `IPilaAuditoria`, `IIndiceBusquedaPaquetes`, `IOrdenadorPaquetes`) | Contratos abstractos SOLID (DIP/ISP) que desacoplan módulos de ambos integrantes. |
| `Nucleo/Modelos/` | `NodoDistribucion`, `AristaVial`, `VehiculoFlota`, `EstadoVehiculo`, `PaqueteEnvio`, `ConfiguracionLogistica`, `PrioridadReparto`, `TipoCamionEstandar`, `ViajeDespacho`, `Cliente`, `Pedido`, `TransicionesPedido`, `UbicacionAlmacen`, `RegistroAuditoria` y DTOs de resultados | TDAs del dominio, invariantes, volumetría `L×A×H/5000`, carga de `configuracion_logistica.json` y máquina de estados. |
| `Estructuras/` | `ListaDinamicaEnlazada<T>`, `NodoListaDinamica<T>`, `ArregloDinamico<T>`, `ColaMinimaInterna`, `GrafoPonderadoLogistico`, `BufferRecepcionCircular`, `ColaPrioridadDespacho`, `PilaAuditoria`, `TablaHashPaquetes`, `ArbolBinarioBusquedaPaquetes`, `InventarioAlmacen` | Implementación desde cero de todas las estructuras lineales y no lineales con ciclo de vida `IDisposable`. |
| `Algoritmos/` | `MotorDijkstra`, `ReconstructorRutaRecursiva`, `OrdenadorQuickSort`, `BuscadorSecuencialYBinario` | Motores algorítmicos puros sin estado acoplado a UI. |
| `Servicios/` | `GestorFlotaVehicular`, `AsignadorCargaVehicular`, `PlanificadorViajesDespacho`, `ServicioPersistenciaJson`, `BancoPruebasRendimiento`, `ProveedorEscenarioLogistico`, `AdaptadorColaEntrada` | Casos de uso de aplicación: gestión de flota, Best-Fit, rutas multidestino, persistencia JSON DRY y banco empírico 10k–100k. |
| `Visualizacion/` | `RenderizadorGrafo`, `RenderizadorGraficaBenchmark`, `FormMatrizAdyacencia` | Renderizado GDI+ con antialiasing (mapa interactivo, rastro de camiones, gráficas con escala `log10` y exportación PNG) y modal editable de matriz de adyacencia. |
| `Pruebas/` | `ProgramaPruebas.cs`, `Pruebas.csproj` | Suite unificada de consola con **101 pruebas automatizadas** (unitarias, casos de borde, estrés e integración). |
| `configuracion_logistica.json` / `datos_ejemplo_paquetes.json` | Parámetros y lotes JSON | Configuración externalizada sin magic numbers y lotes de prueba para importación DRY. |

![Figura 5. Diagrama UML de Paquetes y Arquitectura en Capas](diagramas/Diagrama_Paquetes_Fase2.svg)

*Figura 5. Arquitectura en capas del sistema integrado reflejando las 5 pestañas, `FormMatrizAdyacencia`, servicios DRY y la suite de 101 pruebas.*

### I.5.3 Diagrama de Clases UML y Diagramas de Flujo del Sistema

![Figura 6. Diagrama UML de Clases del Dominio, Contratos SOLID y Servicios](diagramas/Diagrama_Clases_Dominio_Fase2.svg)

*Figura 6. Relaciones polimórficas entre los contratos SOLID, estructuras desde cero, TDAs actualizados y servicios de aplicación.*

![Figura 7. Diagramas de Flujo Operativo y Algorítmico del Sistema](diagramas/Diagrama_Flujos_Sistema.svg)

*Figura 7. Flujo operativo extremo a extremo en `Form1` (superior) y flujo algorítmico de Dijkstra, reconstrucción recursiva y detección de grafo no conexo (inferior).*

#### Flujo de Renderizado Visual GDI+ (`RenderizadorGrafo` y `RenderizadorGraficaBenchmark`)
1. **Mapa de red y transportes (`RenderizadorGrafo.Dibujar`):** limpia lienzo con antialiasing → dibuja aristas base y etiquetas de km → sobrepone ruta óptima Dijkstra (azul oscuro), ruta pendiente de camiones (azul punteado) y rastro recorrido por vértices (verde esmeralda) → dibuja halos de selección/edición y nodos codificados por tipo → dibuja insignias de camiones en su vértice actual con avance `(paso/total)` y color por `EstadoVehiculo` → renderiza leyenda.
2. **Gráficas de rendimiento (`RenderizadorGraficaBenchmark.Dibujar`):** divide el lienzo en dos paneles; arriba grafica QuickSort (*Real*, *CPU* y curva teórica escalada $O(n \log n)$); abajo agrupa barras de búsqueda comparando `Secuencial` contra los métodos ejecutados (`Binaria`, `ABB/AVL`, `Hash`), activando **escala `log10` automática** cuando la razón `max/min > 25×` para mantener legibles los tiempos sub-milisegundo.

---

## I.6 Plan y Ejecución de Pruebas de Software (Suite Unificada: 101/101)

Ejecución verificada en Windows 11 x64 (.NET 10 Release, **11 de diciembre de 2026**) dentro de una **única suite automatizada** en `Pruebas/ProgramaPruebas.cs` (`dotnet run --project Pruebas/Pruebas.csproj -c Release`), integrando **72 pruebas base del Integrante B** y **29 pruebas del Integrante A**:

| Grupo | Módulo Evaluado | Pruebas | Aprobadas | Fallidas | Casos Límite y Estrés Cubiertos |
| :--- | :--- | :---: | :---: | :---: | :--- |
| `COL-01..10` | `ColaPrioridadDespacho` (Int. B) | 10 | 10 | 0 | Express/Prioritario/Estándar, FIFO, cola vacía, estrés **20,000 paquetes**. |
| `PIL-01..10` | `PilaAuditoria` (Int. B) | 10 | 10 | 0 | LIFO, pila vacía, historial sin mutar, `Dispose`, estrés **10,000 registros**. |
| `IDX-01..10` | `TablaHashPaquetes` (Int. B) | 10 | 10 | 0 | Duplicados, normalización, colisiones, rehash 75%, estrés **1,000 guías**. |
| `ABB-01..07` | `ArbolBinarioBusquedaPaquetes` (Int. B) | 7 | 7 | 0 | Rotaciones AVL, borrados, **10,000 guías ordenadas** (altura ≤ 20), `Dispose`. |
| `REC-01..06` | `ReconstructorRutaRecursiva` (Int. B) | 6 | 6 | 0 | Multi-salto, origen=destino, nodo no conexo, rango inválido, ciclos. |
| `PED-01..11` | `Pedido`, `Cliente`, `Transiciones` (Int. B) | 11 | 11 | 0 | Ciclo de vida, bloqueo de saltos, irreversibilidad de `Entregado`, CP inválido. |
| `BUF-01..08` | `BufferRecepcionCircular` (Int. B) | 8 | 8 | 0 | FIFO circular, buffer lleno (`false`), vacío, reutilización de ranuras, `Dispose`. |
| `ALM-01..07` | `InventarioAlmacen` (Int. B) | 7 | 7 | 0 | `A-01-1`, almacén lleno, parseo inválido, salida auditada, alerta antigüedad. |
| `INT-01..03` | Integración entre módulos (Int. B) | 3 | 3 | 0 | Flujo extremo a extremo Buffer → Almacén → Hash/AVL → Cola → Auditoría → Reversión. |
| `GRA-01..02` | `GrafoPonderadoLogistico` (Int. A) | 2 | 2 | 0 | Rechazo de lazo y peso negativo; `EliminarNodo` purga aristas incidentes; `Dispose`. |
| `DIJ-01..03` | `MotorDijkstra` (Int. A) | 3 | 3 | 0 | Ruta óptima 560 km, **grafo no conexo** (`DOM-ISL`, `EsAlcanzable=False`), grafo vacío y nodo inexistente. |
| `ASI-01..02` | `AsignadorCargaVehicular` (Int. A) | 2 | 2 | 0 | Exceso peso/volumen retorna `PENDIENTE` sin corromper carga; flota vacía retorna `SIN-VEHICULO`. |
| `QKS-01..04` | `OrdenadorQuickSort` (Int. A) | 4 | 4 | 0 | Vacío, 1 elemento, 500 inversos y 500 con 100% claves duplicadas (Peso/CP/Urgencia). |
| `VOL-01..05` | Volumetría y `PlanificadorViajesDespacho` (Int. A) | 5 | 5 | 0 | Cobro `max(Real, Vol)`, límites 1,000 kg / 240 cm, 85% vol. útil (15.3 m³) y multi-viaje 5,000 cajas. |
| `DRY-01..06` | Config JSON, DRY, `EstadoVehiculo` y Filtro Ruta (Int. A) | 6 | 6 | 0 | `configuracion_logistica.json`, importación JSON con deduplicación parcial, `EnRuta`/`EnReparacion`, filtro origen+paradas Dijkstra y cotización DRY. |
| `MAT-01..02` | Matriz Adyacencia Editable (Int. A) | 2 | 2 | 0 | Edición de peso (`ALM-01↔DOM-02 = 200 km`) y desconexión con `∞` recalculando ruta alterna (595 km). |
| `PRI-01..02` | Prioridad Reparto Peso/Volumen (Int. A) | 2 | 2 | 0 | `UrgenciaYMayorPeso`, `UrgenciaYMayorVolumen`, `PesoYVolumenCombinado` y Best-Fit combinado. |
| `RUT-01..02` | Rutas Multidestino por Vértices (Int. A) | 2 | 2 | 0 | Eliminación de paradas de paso (`DOM-02` y `ACO-03` → `ALM-01→ACO-03→DOM-02`) y lote multidestino sin retroceso inmediato. |
| `BMK-01` | Benchmark Comparativo Completo (Int. A) | 1 | 1 | 0 | `EjecutarSuiteBusquedaCompleta` valida Binaria, ABB/AVL y Hash contra Secuencial + resumen ejecutivo + CSV con ratio/memoria. |
| **Total** | **Suite única `Pruebas/ProgramaPruebas.cs`** | **101** | **101** | **0** | **100% aprobadas (`101 aprobadas, 0 fallidas`) en .NET 10 Release x64.** |

---

## I.7 Gestión del Repositorio en GitHub

Historial verificado en rama `main` al 11 de diciembre de 2026: **28 commits** trazables — **18 commits de `Brayan` (64.3%)** y **10 commits de `kniaaide` (35.7%)**, excluyendo binarios, archivos locales de Visual Studio y artefactos externos (`entregables/`, `guiones/`) vía `.gitignore`.

*Trazabilidad de evolución reciente (commits posteriores al corte inicial del 8 de diciembre):*
- `9467287` (Brayan): edición interactiva del grafo por clic en lienzo, seguimiento de camiones por vértices con rastro y ocultamiento de tarifa monetaria en UI.
- `6227515`, `c06cb34`, `72ff8a2` (kniaaide): actualización del `README.md` y refinamiento visual en `FormMatrizAdyacencia.Designer.cs` y `Form1.Designer.cs`.
- `68a5cfd`, `fa4a965`, `192dd4f` (Brayan): validación de origen exclusivo en Almacén/Acopio, botón *Limpiar Ruta*, descarga automática de paquetes al llegar a su destino y limpieza del rastro al completar viaje.
- `e1c618c` (Brayan): unificación de la Pestaña 4 (*4. Transportes y Recorridos*) con mapa en vivo e historiales embebidos, eliminando formularios duplicados (`FormHistorialAuditoria` y `FormPlanViajes`).
- **Cierre final (11-Dic-2026):** `ConstruirRutaVertices` sin retroceso (`RUT-01..02`), alerta roja de grafo no conexo en UI, benchmark de 4 métodos simultáneos con escala `log10` y exportación PNG (`BMK-01`), y documentación técnica actualizada en `docs/` y `README.md`.

---

# Bloque II: Estructura de Datos (`AED-1026`)

## II.1 Justificación Técnica, Complejidad ($O$) y Gestión de Memoria Dinámica

Todas las estructuras en `Estructuras/` y algoritmos en `Algoritmos/` fueron construidos desde cero sin colecciones de caja negra e implementan `IDisposable` con liberación explícita de nodos/arreglos y protección `ObjectDisposedException`:

| Estructura (Autor) | Justificación Técnica | Complejidad Temporal | Espacial | Memoria / GC |
| :--- | :--- | :--- | :---: | :--- |
| `ListaDinamicaEnlazada<T>` (A) | Adyacencias, flota, carga vehicular y rastro de vértices sin desplazamientos contiguos. | Inicio/fin: $O(1)$; Buscar/Elim: $O(n)$ | $O(n)$ | Anula `Siguiente` y `Dato` en `Dispose`. |
| `ArregloDinamico<T>` (A) | Vértices, paquetes de pedido y trazas con acceso aleatorio directo. | Índice: $O(1)$; Agregar amort.: $O(1)$ | $O(n)$ | Crece ×2, contrae al 25%, `Array.Clear`. |
| `BufferRecepcionCircular` (B) | Andén de recepción con RAM fija ($8\cdot C + 24\text{ B}$ en x64) y control de flujo. | `Recibir` / `Extraer`: $O(1)$ | $O(C)$ | Sin picos de copia; `Array.Clear`. |
| `ColaPrioridadDespacho` (B) | Montículo binario mínimo con secuencia FIFO; supera inserción $O(n)$ de lista ordenada. | Encolar/Desencolar: $O(\log n)$; Frente: $O(1)$ | $O(n)$ | Arreglo propio + `Dispose`. |
| `PilaAuditoria` (B) | Reversión LIFO natural sobre nodos enlazados sin redimensionamientos. | Registrar/Deshacer/Cima: $O(1)$ | $O(n)$ | Desvincula nodos en `Dispose`. |
| `TablaHashPaquetes` (B) | Hash FNV-1a + encadenamiento separado; recuperación constante por guía. | Prom.: $O(1)$ / Peor: $O(n)$ (rehash 75%) | $O(n)$ | Reenlaza nodos sin fugas. |
| `ArbolBinarioBusquedaPaquetes` (B) | ABB auto-balanceado **AVL**; impide degeneración $O(n)$ con guías ascendentes. | Insert/Buscar/Elim.: $O(\log n)$ | $O(n)$ | Altura ≤ 20 en 10k; post-orden en `Dispose`. |
| `GrafoPonderadoLogistico` + `ColaMinimaInterna` (A) | Listas de adyacencia para red dispersa ($E \ll V^2$) + proyección/edición matricial + heap mínimo de `struct`. | Adyacentes: $O(\text{grado}(u))$; Heap: $O(\log V)$ | $O(V + E)$ | Libera listas internas; `struct` sin *boxing*. |
| `InventarioAlmacen` (B) | Malla física tridimensional (`Zonas × Pasillos × Niveles`). | `ContenidoDe`: $O(1)$; Buscar/Libre: $O(N)$ | $O(N)$ | `Array.Clear` en `Dispose`. |

### Comparativa Teórica de Consumo en Memoria Principal (.NET 10 x64)

| Capacidad ($C$) | Buffer Estático Circular ($8\cdot C + 24\text{ B}$) | Arreglo Dinámico (Pico al Redimensionar ×2) | Lista Enlazada (~$32\text{ B} \times C$) |
| ---: | ---: | ---: | ---: |
| 64 | **536 B** | 536 B + 280 B = **816 B** (+52.2%) | ~**2,048 B** (3.8×) |
| 1,024 | **8,216 B** | 8,216 B + 4,120 B = **12,336 B** (+50.1%) | ~**32,768 B** (4.0×) |
| 16,384 | **131,096 B** | 131,096 B + 65,560 B = **196,656 B** (+50.0%) | ~**524,288 B** (4.0×) |

![Figura 8. Organización de memoria principal: buffers estáticos vs contenedores dinámicos](diagramas/Diagrama_Memoria_Buffers_Fase2.svg)

*Figura 8. Comparativa de layout en memoria principal entre buffer estático circular, arreglo dinámico y lista enlazada.*

---

## II.2 Pruebas de Escritorio de Estructuras Lineales (Heap y Pila)

### Prueba de Escritorio 1: `ColaPrioridadDespacho` (Encolar / Desencolar con desempate FIFO)

Tuplas `(Guía, Rango, Secuencia)` donde `0 = Express`, `1 = Prioritario`, `2 = Estándar`:

| Paso | Operación | Ajuste Interno del Montículo | Estado del Arreglo `_monticulo[0..n-1]` | Salida |
| :---: | :--- | :--- | :--- | :---: |
| 1 | `Encolar(E1, Estándar)` | Inserta en `[0]`, sin flotación. | `[(E1, r=2, s=0)]` | — |
| 2 | `Encolar(X1, Express)` | Inserta en `[1]`; `FlotarDesde(1)` intercambia con `[0]` (`r=0 < r=2`). | `[(X1, r=0, s=1), (E1, r=2, s=0)]` | — |
| 3 | `Encolar(P1, Prioritario)` | Inserta en `[2]`; padre `[0]` tiene `r=0 < r=1` (no flota). | `[(X1, 0, 1), (E1, 2, 0), (P1, 1, 2)]` | — |
| 4 | `Encolar(X2, Express)` | Inserta en `[3]`; flota sobre `[1]`; frena ante `[0]` porque `s=3 > s=1`. | `[(X1, 0, 1), (X2, 0, 3), (P1, 1, 2), (E1, 2, 0)]` | — |
| 5 | `Desencolar()` | Extrae `[0]=X1`; sube `[3]=E1` a `[0]`; `HundirDesde(0)` baja con `[1]=X2`. | `[(X2, 0, 3), (E1, 2, 0), (P1, 1, 2)]` | **X1** |
| 6 | `Desencolar()` | Extrae `[0]=X2`; sube `[2]=P1` a `[0]`; mantiene `P1` (`r=1 < r=2`). | `[(P1, 1, 2), (E1, 2, 0)]` | **X2** |
| 7 | `Desencolar()` | Extrae `[0]=P1`; sube `[1]=E1` a `[0]`; limpia último slot (`default`). | `[(E1, 2, 0)]` | **P1** |
| 8 | `Desencolar()` | Extrae `[0]=E1`; limpia slot; `Cantidad = 0` (`EstaVacia = true`). | `[]` (vacía) | **E1** |

### Prueba de Escritorio 2: `PilaAuditoria` (Traza Transaccional LIFO y Reversión en `Pedido`)

| Paso | Operación Ejecutada | Cadena de Nodos desde `_cima` | Cant. | Estado de `Pedido` |
| :---: | :--- | :--- | :---: | :--- |
| 1 | `Registrar(ENV-1001: EnCola→Asignado)` | `[N1: EnCola→Asignado] → null` | 1 | `Asignado` (`VEH-01`) |
| 2 | `Registrar(ENV-1001: Asignado→EnRuta)` | `[N2: Asignado→EnRuta] → [N1: EnCola→Asignado] → null` | 2 | `EnRuta` |
| 3 | `Deshacer()` + `RevertirEstado()` | `[N1: EnCola→Asignado] → null` (`N2.Dato=null; N2.Sig=null`) | 1 | Restaurado a **`Asignado`** |
| 4 | `Deshacer()` + `RevertirEstado()` | `_cima = null` (`N1.Dato=null; N1.Sig=null`) | 0 | Restaurado a **`EnCola`** |

---

## II.3 Red Logística, Dijkstra (Verificación de 11 Aristas), Rutas Multidestino, Hash y AVL

![Figura 9. Topología de la red base, ruta óptima Dijkstra y nodo aislado DOM-ISL](diagramas/Grafo_Ruta_Dijkstra.svg)

*Figura 9. Red logística base (7 nodos, 11 aristas bidireccionales), ruta mínima `ALM-01 → ACO-03 → DOM-02` (560.0 km / 480.0 min) y nodo no conexo `DOM-ISL`.*

| Iter. | Nodo Sel. | Dist. (km) | Relajaciones Exitosas (6 de 11 aristas) | Vector de Distancias Acumuladas (km) |
| :---: | :--- | ---: | :--- | :--- |
| 1 | **ALM-01** | 0.0 | ALM-01→ACO-01 (65.0); ALM-01→ACO-02 (132.0); ALM-01→ACO-03 (215.0) | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=∞ \| DOM-02=∞ \| DOM-03=∞ |
| 2 | **ACO-01** | 65.0 | ACO-01→DOM-01 (375.0) | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=375.0 \| DOM-02=∞ \| DOM-03=∞ |
| 3 | **ACO-02** | 132.0 | ACO-02→DOM-03 (406.0) | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=375.0 \| DOM-02=∞ \| DOM-03=406.0 |
| 4 | **ACO-03** | 215.0 | ACO-03→DOM-02 (560.0) | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=375.0 \| DOM-02=560.0 \| DOM-03=406.0 |
| 5 | **DOM-01** | 375.0 | Sin mejoras | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=375.0 \| DOM-02=560.0 \| DOM-03=406.0 |
| 6 | **DOM-03** | 406.0 | Sin mejoras | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=375.0 \| DOM-02=560.0 \| DOM-03=406.0 |
| 7 | **DOM-02** | 560.0 | Sin mejoras | ALM-01=0.0 \| ACO-01=65.0 \| ACO-02=132.0 \| ACO-03=215.0 \| DOM-01=375.0 \| DOM-02=560.0 \| DOM-03=406.0 |

> **Verificación exhaustiva de las 5 aristas restantes descartadas:** (1) `ACO-01→ACO-03` (`65+178=243 > 215`), (2) `ACO-02→ACO-03` (`132+285=417 > 215`), (3) `ACO-03→DOM-01` (`215+172=387 > 375`), (4) `ACO-03→DOM-03` (`215+490=705 > 406`), (5) `DOM-01→DOM-02` (`375+220=595 > 560`). Las 11 aristas fueron evaluadas sin omisiones. Si se agrega el nodo aislado `DOM-ISL`, `MotorDijkstra` retorna `EsAlcanzable = false` y la UI destaca el banner rojo *ALERTA [GRAFO NO CONEXO]* y una fila `FIN` roja con distancia `∞`.

- **Rutas multidestino sin retroceso (`PlanificadorViajesDespacho.ConstruirRutaVertices`):** Cuando un camión lleva paquetes a múltiples destinos, calcula en cada paso el tramo Dijkstra al destino pendiente más cercano priorizando trayectos que no retrocedan inmediatamente al vértice anterior y eliminando automáticamente los destinos ya visitados de paso (ejemplo `RUT-01`: destinos `DOM-02` y `ACO-03` desde `ALM-01` producen `ALM-01 → ACO-03 → DOM-02`; ejemplo `RUT-02`: 5 destinos producen `ALM-01 → ACO-01 → DOM-01 → DOM-02 → ACO-03 → ACO-02 → DOM-03` con cero retrocesos inmediatos).
- **Tabla Hash FNV-1a (`ENV-1001` a `ENV-1020`):** Alcanza factor de carga 12/16 (75%) en la 12.ª inserción; en `ENV-1013` redimensiona de **16 → 32** cubetas; resuelve colisiones por encadenamiento en cubetas 2 (`[ENV-1017, ENV-1008]`), 8 (`[ENV-1020, ENV-1019, ENV-1006]`), 21 (`[ENV-1016, ENV-1009]`) y 27 (`[ENV-1018, ENV-1007]`).
- **Árbol AVL:** La inserción ascendente `ENV-1001`, `ENV-1002`, `ENV-1003` activa rotación izquierda dejando `ENV-1002` como raíz (altura 2); con 10,000 guías ascendentes (`ABB-06`), altura y comparaciones se mantienen ≤ 20.
- **Asignación Best-Fit Combinado sobre flota actual (3t / 5t / 20t al 85% útil):** Sobre el lote demo inicial (`ENV-1001..1006`, suma 2,270.0 kg y 9.745 m³, incluyendo cajas con base `Volumétrico` como `ENV-1002` de 45 kg reales / 475.2 kg volumétricos y `ENV-1004` de 65 kg reales / 672.0 kg volumétricos), el procesamiento general consolida las 6 cajas en `VEH-01` (*Camión 3 Toneladas*: **75.7%** de peso `2,270.0/3,000.0 kg` y **63.7%** de volumen útil `9.745/15.300 m³`), dejando libres `VEH-02` (5t en `ALM-01`) y `VEH-03` (Tráiler 20t en `ACO-03`). Con el filtro *Solo paquetes de ruta Dijkstra* activo sobre `ALM-01 → ACO-03 → DOM-02`, despacha únicamente `ENV-1002` y `ENV-1003` y retiene los 4 restantes en la cola.

---

## II.4 Banco de Pruebas Empírico (10,000, 50,000 y 100,000 Registros)

Todas las mediciones se ejecutaron el **11 de diciembre de 2026** en compilación **.NET 10 Release x64** sobre `BancoPruebasRendimiento` (semillas deterministas, calentamiento JIT previo de 2,000 registros y recolección controlada de GC).

### Tabla 1. QuickSort ($O(n \log n)$ caso promedio) — Resultados Reales (.NET 10 Release x64)

| Registros ($n$) | Criterio | Real (ms) | CPU (ms)\* | Comparaciones ($C$) | Intercambios | Teórico $n \log_2 n$ | $C / (n \log_2 n)$ | Mem. (KB) | OK |
| ---: | :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | :---: |
| 10,000 | PesoKg | 6.482 | 15.625 | 200,196 | 34,743 | 132,877 | 1.51 | 16.06 | Sí |
| 50,000 | PesoKg | 35.384 | 31.250 | 1,154,626 | 223,018 | 780,482 | 1.48 | 11.97 | Sí |
| 100,000 | PesoKg | **82.223** | 93.750 | 2,386,675 | 495,300 | 1,660,964 | 1.44 | 24.09 | Sí |
| 10,000 | CodigoPostal | 3.970 | < 1.000 | 206,220 | 31,967 | 132,877 | 1.55 | 16.06 | Sí |
| 50,000 | CodigoPostal | 27.529 | 31.250 | 1,163,220 | 190,720 | 780,482 | 1.49 | 11.97 | Sí |
| 100,000 | CodigoPostal | **64.581** | 78.125 | 2,397,992 | 416,350 | 1,660,964 | 1.44 | 16.06 | Sí |
| 10,000 | Urgencia | 2.943 | < 1.000 | 186,802 | 60,425 | 132,877 | 1.41 | 16.06 | Sí |
| 50,000 | Urgencia | 24.661 | 15.625 | 1,041,401 | 359,953 | 780,482 | 1.33 | 11.97 | Sí |
| 100,000 | Urgencia | **59.220** | 46.875 | 2,187,939 | 776,757 | 1,660,964 | 1.32 | 16.06 | Sí |

> **Notas metodológicas (Tabla 1):** (1) Aunque QuickSort tiene peor caso teórico $O(n^2)$, la partición Hoare + mediana de tres mantiene un crecimiento empírico estable $O(n \log n)$ con razón $C/(n \log_2 n)$ entre **1.32 y 1.55** (próxima al teórico $2 \ln 2 \approx 1.386$). (2) Con eliminación de recursión de cola el espacio en pila es estrictamente $O(\log n)$; los 12–24 KB observados en `GC.GetTotalMemory` corresponden a sobrecarga fija del CLR (cero asignaciones proporcionales a $n$). (3) *Nota sobre CPU vs. Real:* `Process.TotalProcessorTime` en Windows cuantiza en ticks de 64 Hz (múltiplos de **15.625 ms**) y suma hilos de fondo del runtime (JIT/GC).

![Figura 10. Gráfica empírica de QuickSort vs curva teórica O(n log n)](diagramas/Grafica_Benchmark_QuickSort_Final.svg)

*Figura 10. Rendimiento real de `OrdenadorQuickSort` en 10k, 50k y 100k registros frente a la curva teórica $c \cdot n \log_2 n$.*

### Tabla 2. Contraste Unificado de 4 Métodos de Búsqueda (Mediana de 5 Corridas × 500 Consultas)

Ejecutado mediante `BancoPruebasRendimiento.EjecutarSuiteBusquedaCompleta(500)` sobre exactamente los mismos lotes y guías objetivo:

| Registros ($n$) | Secuencial $O(n)$ (ms / Comp.) | Binaria $O(\log n)$ (ms / Comp. / Acel.) | ABB / AVL $O(\log n)$ (ms / Comp. / Acel.) | Tabla Hash $O(1)$ (ms / Comp. / Acel.) | Comp./Consulta (Sec : Bin : AVL : Hash) |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 10,000 | 13.735 ms (2,463,852) | 0.151 ms (6,231 / **91.0×**) | 0.252 ms (6,319 / **54.5×**) | **0.048 ms** (659 / **286.1×**) | 4,928 : 12.5 : 12.6 : **1.32** |
| 50,000 | 186.657 ms (12,446,391) | 0.345 ms (7,359 / **541.0×**) | 0.274 ms (7,477 / **681.2×**) | **0.122 ms** (585 / **1,530.0×**) | 24,893 : 14.7 : 15.0 : **1.17** |
| 100,000 | 450.654 ms (25,862,846) | 0.359 ms (7,905 / **1,255.3×**) | 0.459 ms (8,027 / **981.8×**) | **0.128 ms** (589 / **3,520.7×**) | 51,726 : 15.8 : 16.1 : **1.18** |

> *Interpretación empírica:* A 100,000 registros, la **Tabla Hash FNV-1a** reduce las comparaciones por consulta de **51,726** a **1.18** (**43,910× menos trabajo**) y acelera el tiempo real **3,520.7×**; la **Búsqueda Binaria** (**1,255.3×**) aprovecha localidad contigua en caché frente a los punteros del **Árbol AVL** (**981.8×**), mientras el AVL ofrece inserción/eliminación dinámica garantizada en $O(\log n)$ sin reordenar todo el arreglo.

![Figura 11. Gráfica comparativa unificada de los 4 métodos de búsqueda en escala log10](diagramas/Grafica_Benchmark_Busqueda_Final.svg)

*Figura 11. Contraste de los 4 métodos de búsqueda en escala logarítmica (`log10`) para 10k, 50k y 100k registros.*

---

## II.5 Calidad de Código (SOLID / DRY), Análisis Crítico y Guion de Video (ED-5)

### Cumplimiento Verificable de Principios SOLID y DRY

| Principio | Clases / Contratos Concretos | Aplicación Verificable en el Código Fuente |
| :--- | :--- | :--- |
| **S** — Responsabilidad Única | `Form1.Designer.cs`, `RenderizadorGrafo`, `RenderizadorGraficaBenchmark`, `MotorDijkstra`, `TransicionesPedido` | Diseño visual aislado en `Designer.cs`; renderizado GDI+ separado de lógica de dominio; transiciones encapsuladas fuera de la UI. |
| **O** — Abierto / Cerrado | `IIndiceBusquedaPaquetes`, `TablaHashPaquetes`, `ArbolBinarioBusquedaPaquetes`, `BancoPruebasRendimiento` | Permite añadir nuevas estructuras de búsqueda o criterios en `CriterioOrdenamiento` y `PrioridadReparto` sin alterar el motor de benchmarks ni el asignador. |
| **L** — Sustitución de Liskov | `AdaptadorColaEntrada` ↔ `ColaPrioridadDespacho`; `TablaHashPaquetes` ↔ `ArbolBinarioBusquedaPaquetes` | Toda implementación respeta excepciones en vacío, conteo de comparaciones y ciclo `IDisposable`, siendo intercambiable en ejecución. |
| **I** — Segregación de Interfaces | 8 contratos en `Nucleo/Contratos` | Interfaces pequeñas y cohesivas: `IReconstructorRuta` expone solo `ReconstruirCamino` y `IOrdenadorPaquetes` solo `Ordenar` / `EstaOrdenado`. |
| **D** — Inversión de Dependencias | `AsignadorCargaVehicular`, `MotorDijkstra`, `BancoPruebasRendimiento`, `ServicioPersistenciaJson` | Servicios dependen de abstracciones (`IGrafoPonderado`, `IColaPrioridadDespacho`, `IPilaAuditoria`, `IReconstructorRuta`, `IIndiceBusquedaPaquetes`). |
| **DRY** — Sin Duplicación | `ConfiguracionLogistica`, `ServicioPersistenciaJson`, `PaqueteEnvio.CalcularCotizacion` | Cero magic numbers (leídos de `configuracion_logistica.json`); un solo cálculo volumétrico compartido por UI y entidad; serialización genérica `ExportarJson<T>` / `ImportarJson<T>`. |

> **Evidencias reales de refactorización:** (1) En Fase 7 (`4b64e53`) se eliminó la clase duplicada `Nucleo/Modelos/PilaAuditoria.cs`, se amplió `IPilaAuditoria` con `ObtenerHistorial()` y se inyectó `ColaPrioridadDespacho` detrás de `IColaPrioridadDespacho`. (2) En el cierre (`e1c618c`) se eliminaron los formularios redundantes `FormHistorialAuditoria` y `FormPlanViajes`, consolidando el mapa de transportes y los historiales filtrables en tiempo real dentro de la Pestaña 4.

### Análisis Crítico de Limitaciones, Mitigación Actual y Evolución Futura

| Limitación Identificada | Mitigación Implementada Hoy en el Programa | Solución Escalable Futura (Esfuerzo Estimado) |
| :--- | :--- | :--- |
| Red vial sin tráfico en tiempo real | Edición instantánea de pesos y cortes (`∞`) vía clic directo en el mapa y modal `FormMatrizAdyacencia`. | Inyectar proveedor de tráfico vía `IGrafoPonderado` (DIP) sin modificar `MotorDijkstra` (1–2 días). |
| Persistencia en memoria RAM (sin BD) | Importación/exportación de lotes en JSON con `ServicioPersistenciaJson` DRY y deduplicación parcial por Hash. | Conectar repositorio SQLite / SQL Server detrás de los contratos existentes (2–3 días). |
| Secuencia multidestino heurística (no TSP exacto) | `PlanificadorViajesDespacho.ConstruirRutaVertices()` elimina paradas ya visitadas de paso y evita retrocesos inmediatos (`RUT-01..02`). | Añadir mejora local 2-opt / VRP implementando `IAlgoritmoRuteo` (OCP, 3–5 días). |
| Inventario 3D de almacén solo en suite | 100% validado en 7 pruebas unitarias (`ALM-01..07`) y 3 de integración (`INT-01..03`). | Conectar panel visual de malla `Zona-Pasillo-Nivel` reutilizando `InventarioAlmacen` (1 día). |
| Estado de `Pedido` en entrega desde UI | Al llegar al destino el camión descarga los paquetes y audita `EnRuta → Entregado` en `PilaAuditoria`. | Vincular instancia `Pedido` por guía en UI para invocar `Pedido.CambiarEstado(Entregado)` (0.5 días). |

### Especificación del Video Demostrativo en YouTube (Rúbrica ED-5 · 10 pts)

- **Requisitos de formato:** Grabación continua 1080p (12–15 min), cámara web activa en esquina inferior derecha mostrando a ambos integrantes, participación equitativa y demostración en vivo sin cortes.
- **Secuencia demostrativa sobre la app actual (5 pestañas) + terminal:**
  1. **Pestaña 1 (*Red Logística y Flota*):** mostrar red base (7 nodos, 11 aristas) y camiones estándar 3t/5t/20t.
  2. **Pestaña 2 (*Ruteo Óptimo Dijkstra*):** calcular `ALM-01 → DOM-02` (560 km), editar peso en `FormMatrizAdyacencia` (o con clic en mapa) para recalcular en vivo, y probar *Agregar Nodo No Conexo* (`DOM-ISL`) mostrando la alerta roja de grafo no conexo.
  3. **Pestaña 3 (*Asignación de Carga*):** mostrar cálculo volumétrico `L×A×H/5000`, importar lote JSON con deduplicación parcial, elegir `PrioridadReparto` + filtro de ruta Dijkstra y ejecutar *Asignar Carga*.
  4. **Pestaña 4 (*Transportes y Recorridos*):** enviar camión a ruta (ruta por vértices sin retroceso), activar *Auto (1s)* observando rastro verde, descarga automática en destino e historiales de auditoría/asignación actualizándose en vivo, y completar viaje.
  5. **Pestaña 5 (*Ordenamiento y Benchmarks*) + Terminal:** ejecutar benchmark en modo `Todos (Binaria + ABB + Hash)` (10k/50k/100k), mostrar gráfica en escala `log10` y botones *Exportar CSV* / *Exportar PNG*; finalmente ejecutar `dotnet run --project Pruebas/Pruebas.csproj -c Release` verificando `101 aprobadas, 0 fallidas` y mostrar el repositorio en GitHub.

---

## Conclusiones y Referencias (APA 7.ª Edición)

- **Integrante A (Brayan Giovanni Tovar Romo — Matrícula `I25050387`):** Integrar la gestión de proyecto (viabilidad, matriz cuantitativa de riesgos, Gantt) con una arquitectura limpia SOLID/DRY, configuración externa JSON, estructuras dinámicas desde cero, edición interactiva del grafo y matriz de adyacencia, volumetría `L×A×H/5000`, rutas multidestino sin retroceso y el banco comparativo de 4 métodos de búsqueda permitió consolidar **101/101 pruebas aprobadas** y demostrar en vivo el desempeño $O(n \log n)$ de QuickSort (**59.22–82.22 ms** en 100k registros) y aceleraciones de **1,255.3×** (Binaria), **981.8×** (AVL) y **3,520.7×** (Tabla Hash).
- **Integrante B (Kenia Aide Martínez Vallesteros — Matrícula `I25050370`):** Construir desde cero la cola de prioridad con montículo binario y desempate FIFO, la pila LIFO de auditoría, el buffer circular de memoria fija, la tabla hash FNV-1a, el árbol auto-balanceado AVL, el reconstructor recursivo de rutas y la malla física 3D de almacén —respaldados por 72 pruebas base ampliadas a **101 pruebas aprobadas**— aseguró la confiabilidad transaccional y el control estricto de memoria en todos los casos límite del dominio logístico.
- **Conclusión Institucional:** El sistema cumple integralmente los criterios de evaluación de Estructura de Datos (`AED-1026`) e Ingeniería de Software (`IFE-1015`) del Tecnológico Nacional de México.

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
