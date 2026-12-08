# Especificación de Requerimientos de Software (formato IEEE 830)

**Proyecto:** Sistema de Gestión Logística y Ruteo Dinámico de Envíos
**Alcance de este documento:** módulos de despacho, almacén y paquetería (Integrante B)
**Asignaturas:** Estructura de Datos (AED-1026) e Ingeniería de Software (IFE-1015) — TecNM, Informática III Semestre
**Fecha:** diciembre de 2026

---

## 1. Introducción

### 1.1 Propósito
Este documento especifica los requerimientos funcionales y no funcionales de los módulos de recepción, almacén, despacho prioritario, auditoría e indexación de paquetería del sistema. Está dirigido al equipo de desarrollo, al docente evaluador y a quien dé mantenimiento al sistema.

### 1.2 Alcance
El sistema administra el flujo de un paquete desde que llega al almacén hasta que se asigna a un vehículo: recepción en un buffer, ubicación física en el almacén, indexación por número de guía, puesta en cola de despacho según urgencia, asignación de carga, y registro de auditoría con posibilidad de revertir. El cálculo de rutas (Dijkstra), QuickSort y el benchmark pertenecen al Integrante A; aquí solo se especifica la reconstrucción de la hoja de ruta.

### 1.3 Definiciones
| Término | Significado |
|---|---|
| Guía | Número único que identifica un paquete (se normaliza a mayúsculas y sin espacios en los extremos) |
| Urgencia | Nivel del paquete: Express, Prioritario o Estándar |
| Pedido | Conjunto de paquetes de un cliente con un estado del ciclo de vida |
| Auditoría | Registro inmutable de operaciones con su estado anterior, para poder revertir |
| FIFO / LIFO | Primero en entrar, primero en salir / último en entrar, primero en salir |
| AVL | Árbol binario de búsqueda auto-balanceado |

### 1.4 Referencias
IEEE Std 830-1998, *IEEE Recommended Practice for Software Requirements Specifications*; Guía oficial del proyecto integrador.

---

## 2. Descripción general

### 2.1 Perspectiva del producto
Aplicación de escritorio Windows Forms en C# (.NET 10). El núcleo expone contratos (`IColaPrioridadDespacho`, `IPilaAuditoria`, `IIndiceBusquedaPaquetes`, `IReconstructorRuta`) que implementan las estructuras de datos propias, sin colecciones de la biblioteca estándar.

### 2.2 Actores
| Actor | Responsabilidad |
|---|---|
| Operador de recepción | Recibe paquetes, los ubica en el almacén, los indexa y los consulta |
| Despachador | Encola, asigna carga, gestiona el estado del pedido y la hoja de ruta, da salida de almacén |
| Supervisor | Consulta inventario y antigüedad, elimina guías, revierte operaciones y revisa el historial |

### 2.3 Restricciones
- Estructuras de datos implementadas desde cero (sin `List`, `Dictionary`, `Queue`, `Stack` ni `PriorityQueue` en el código de producción de estos módulos).
- Windows 10/11 x64 y .NET 10.
- Sin base de datos: todo en memoria durante la ejecución.

### 2.4 Suposiciones
Los datos del cliente se limitan a identificador, nombre y código postal. Un pedido sigue un único ciclo de vida lineal con cancelación posible desde los estados no finales.

---

## 3. Requerimientos funcionales

Cada requerimiento indica su criterio de aceptación, la clase que lo implementa y las pruebas que lo verifican (suite de `Pruebas/`, 72 pruebas).

### 3.1 Cola de despacho
| ID | Requerimiento | Criterio de aceptación | Clase | Pruebas |
|---|---|---|---|---|
| RF-01 | El sistema debe permitir encolar un paquete con su nivel de urgencia | Tras encolar, `Cantidad` aumenta en 1 y `EstaVacia` es falso | `ColaPrioridadDespacho.Encolar` | COL-01 |
| RF-02 | El sistema debe despachar primero Express, luego Prioritario y luego Estándar | Con E1 Estándar, X1 Express, P1 Prioritario, X2 Express la salida es X1, X2, P1, E1 | `ColaPrioridadDespacho.Desencolar` | COL-02, COL-05 |
| RF-03 | Dentro de un mismo nivel de urgencia, el despacho debe respetar el orden de llegada | A, B, C Express salen en ese orden, incluso con 20,000 paquetes mezclados | `ColaPrioridadDespacho` (número de secuencia) | COL-03, COL-10 |
| RF-04 | El sistema debe consultar el siguiente paquete y listar los pendientes sin retirarlos | `VerFrente` no cambia `Cantidad` y coincide con lo que `Desencolar` devuelve | `VerFrente`, `ObtenerElementosPendientes` | COL-04, COL-05, COL-09 |
| RF-05 | El sistema debe rechazar con un error controlado extraer de una cola vacía y permitir vaciarla | `Desencolar` y `VerFrente` lanzan `InvalidOperationException`; `Limpiar` deja `Cantidad` en 0 | `ColaPrioridadDespacho` | COL-06, COL-07, COL-08 |
| RF-06 | La interfaz debe mostrar los paquetes pendientes (tabla y contador) | El título del grupo muestra el número de pendientes y la tabla lista guía, urgencia, peso y destino | `Form1.RefrescarVistaColaPendiente` | Verificación visual |

### 3.2 Auditoría y reversión
| ID | Requerimiento | Criterio de aceptación | Clase | Pruebas |
|---|---|---|---|---|
| RF-07 | El sistema debe registrar en una pila de auditoría cada asignación y salida de almacén | Cada operación apila un `RegistroAuditoria` con tipo, guía, estado anterior, estado nuevo y hora UTC | `PilaAuditoria.Registrar`, `AsignadorCargaVehicular`, `InventarioAlmacen.RegistrarSalida` | PIL-01, PIL-08, ALM-05 |
| RF-08 | El sistema debe revertir la última operación devolviendo el estado anterior | `Deshacer` entrega el registro más reciente (LIFO); en pila vacía lanza `InvalidOperationException`; el pedido se restaura con `RevertirEstado` | `PilaAuditoria.Deshacer`, `Pedido.RevertirEstado` | PIL-01, PIL-02, PIL-05, INT-01, INT-03 |
| RF-09 | El sistema debe mostrar el historial de auditoría sin alterarlo | `ObtenerHistorial` devuelve los registros del más reciente al más antiguo y la pila conserva su `Cantidad` | `PilaAuditoria.ObtenerHistorial`, `FormHistorialAuditoria` | PIL-03, PIL-09, PIL-10 |

### 3.3 Pedidos y clientes
| ID | Requerimiento | Criterio de aceptación | Clase | Pruebas |
|---|---|---|---|---|
| RF-10 | Un pedido debe agrupar un número variable de paquetes de un cliente | Se pueden agregar 50 paquetes y `CantidadPaquetes` es 50 | `Pedido`, `ArregloDinamico` | PED-09 |
| RF-11 | El cliente solo debe guardar identificador, nombre y código postal, y validarlos | Identificador vacío o código postal 0 lanzan excepción | `Cliente` | PED-10, PED-11 |
| RF-15 | El estado del pedido debe cambiar solo por transiciones válidas; un pedido entregado no se revierte | Ver la sección 5. Saltar estados o salir de un estado final lanza `InvalidOperationException` | `TransicionesPedido`, `Pedido.CambiarEstado` | PED-01 a PED-08 |

### 3.4 Índice de paquetería
| ID | Requerimiento | Criterio de aceptación | Clase | Pruebas |
|---|---|---|---|---|
| RF-12 | El sistema debe indexar paquetes por guía y rechazar guías duplicadas | La segunda inserción de la misma guía lanza `ArgumentException` y `Cantidad` no cambia | `TablaHashPaquetes`, `ArbolBinarioBusquedaPaquetes` | IDX-03, IDX-04, ABB-03 |
| RF-13 | El sistema debe buscar y eliminar por guía sin distinguir mayúsculas ni espacios en los extremos | Buscar una guía inexistente devuelve `null`; eliminar una inexistente devuelve falso; ambas estructuras conservan los demás elementos | Ambas implementaciones de `IIndiceBusquedaPaquetes` | IDX-01, IDX-02, IDX-05, IDX-06, IDX-08, ABB-01, ABB-02, ABB-04, ABB-05 |
| RF-14 | El índice debe mantener su desempeño con 10,000 guías o más | La tabla hash se redimensiona y conserva todas las guías; el ABB ordenado crece con altura y comparaciones de a lo sumo 20 | Ambas | IDX-07, ABB-06 |

### 3.5 Ruta
| ID | Requerimiento | Criterio de aceptación | Clase | Pruebas |
|---|---|---|---|---|
| RF-16 | El sistema debe reconstruir la hoja de ruta de origen a destino a partir del vector de predecesores | Para la red del reporte la ruta es ALM-01 → ACO-03 → DOM-02; con origen igual a destino la ruta es el propio nodo | `ReconstructorRutaRecursiva` | REC-01, REC-02, REC-06 |
| RF-17 | El sistema debe informar destino inalcanzable y rechazar entradas inválidas | Sin predecesor la ruta es vacía; índice fuera de rango lanza `ArgumentOutOfRangeException`; un ciclo en predecesores lanza `InvalidOperationException` | `ReconstructorRutaRecursiva` | REC-03, REC-04, REC-05 |

### 3.6 Recepción y almacén
| ID | Requerimiento | Criterio de aceptación | Clase | Pruebas |
|---|---|---|---|---|
| RF-18 | El sistema debe recibir paquetes en un buffer circular de capacidad fija con control de flujo | Con capacidad 3, la cuarta recepción devuelve falso; la extracción es FIFO y reutiliza posiciones | `BufferRecepcionCircular` | BUF-01 a BUF-08 |
| RF-19 | El sistema debe asignar a cada paquete recibido una ubicación zona-pasillo-nivel libre | En un almacén 2×2×2 los dos primeros paquetes ocupan A-01-1 y A-01-2; con el almacén lleno se rechaza | `InventarioAlmacen.Recibir`, `UbicacionAlmacen` | ALM-01, ALM-02 |
| RF-20 | El sistema debe consultar la ubicación de una guía y el contenido de una ubicación | Guía inexistente devuelve `null`; el formato de ubicación inválido se rechaza | `ObtenerUbicacion`, `ContenidoDe`, `UbicacionAlmacen.Parsear` | ALM-03, ALM-04 |
| RF-21 | El sistema debe registrar la salida de almacén, liberar la ubicación y auditarla | Tras la salida la posición queda libre y se apila un registro de auditoría | `InventarioAlmacen.RegistrarSalida` | ALM-05 |
| RF-22 | El sistema debe señalar los paquetes cuya antigüedad en almacén supera un umbral | Con umbral de 60 min, un paquete de 120 min se reporta y uno de 10 min no | `PaquetesConAntiguedadMayorA` | ALM-06 |

### 3.7 Flujo integrado
| Prueba | Flujo verificado |
|---|---|
| INT-01 | Indexar (hash y ABB), crear pedidos, encolar, desencolar el más urgente, auditar, revertir y consultar índices |
| INT-02 | Buffer lleno rechaza un paquete y el resto pasa a la cola de prioridad en el orden correcto |
| INT-03 | Buffer → almacén → ABB → cola → salida con auditoría → reversión |

---

## 4. Requerimientos no funcionales

| ID | Categoría | Requerimiento | Verificación |
|---|---|---|---|
| RNF-01 | Restricción de diseño | Las estructuras de datos se implementan desde cero, sin colecciones de caja negra | Revisión de código de `Estructuras/` y `Algoritmos/` |
| RNF-02 | Rendimiento | La cola de prioridad opera en O(log n) para encolar y desencolar, y O(1) para consultar el frente | COL-10 (20,000 paquetes) |
| RNF-03 | Rendimiento | El índice opera en O(1) promedio (hash) u O(log n) garantizado (AVL), aun con guías ordenadas | IDX-07, ABB-06 |
| RNF-04 | Gestión de memoria | Toda estructura dinámica implementa `IDisposable`, desvincula sus referencias y rechaza el uso posterior con `ObjectDisposedException` | PIL-06, PIL-07, BUF-07, ABB-07, ALM-07 |
| RNF-05 | Robustez | Las entradas inválidas y los estados imposibles producen excepciones con mensaje claro, no corrupción de datos | COL-06, PIL-02, BUF-04, PED-03, PED-04 |
| RNF-06 | Mantenibilidad | Los módulos dependen de interfaces (DIP), de modo que cada implementación se reemplaza sin tocar a sus consumidores | Revisión de `Nucleo/Contratos` |
| RNF-07 | Portabilidad | Funciona en Windows 10/11 x64 con .NET 10 | README |
| RNF-08 | Privacidad | Del cliente solo se almacenan los datos necesarios para el despacho (minimización de datos, LFPDPPP) | Revisión de `Cliente` |

---

## 5. Ciclo de vida del pedido (RF-15)

```
Registrado → EnCola → Asignado → EnRuta → Entregado
     └────────┴──────────┴──────────┴────→ Cancelado
```

| Estado actual | Transiciones permitidas |
|---|---|
| Registrado | EnCola, Cancelado |
| EnCola | Asignado, Cancelado |
| Asignado | EnRuta, Cancelado |
| EnRuta | Entregado, Cancelado |
| Entregado, Cancelado | Ninguna (estados finales) |

Un pedido en estado Entregado no puede revertirse con `RevertirEstado`.

---

## 6. Especificación de casos de uso

El diagrama está en `Documentacion/Diagrama_Casos_de_Uso.png` (fuente: `Casos_de_Uso.puml`).

| ID | Caso de uso | Actor | Requerimientos | Clase principal | En interfaz |
|---|---|---|---|---|---|
| UC-01 | Recibir paquete en buffer | Operador de recepción | RF-18 | `BufferRecepcionCircular` | No (suite) |
| UC-02 | Ubicar paquete en almacén | Operador de recepción | RF-19 | `InventarioAlmacen` | No (suite) |
| UC-03 | Consultar ubicación e inventario | Operador, Supervisor | RF-20 | `InventarioAlmacen` | No (suite) |
| UC-04 | Registrar salida de almacén | Despachador | RF-21 | `InventarioAlmacen` | No (suite) |
| UC-05 | Alertar antigüedad en almacén | Supervisor | RF-22 | `InventarioAlmacen` | No (suite) |
| UC-06 | Encolar paquete para despacho | Despachador | RF-01 a RF-06 | `ColaPrioridadDespacho` | Sí |
| UC-07 | Asignar carga a vehículos | Despachador | RF-02, RF-07 | `AsignadorCargaVehicular` | Sí |
| UC-08 | Gestionar estado del pedido | Despachador | RF-10, RF-11, RF-15 | `Pedido`, `TransicionesPedido` | No (suite) |
| UC-09 | Reconstruir hoja de ruta | Despachador | RF-16, RF-17 | `ReconstructorRutaRecursiva` | Sí (con Dijkstra) |
| UC-10 | Indexar paquete por guía | Operador de recepción | RF-12, RF-14 | `TablaHashPaquetes`, `ArbolBinarioBusquedaPaquetes` | Solo benchmark |
| UC-11 | Buscar paquete por guía | Operador, Despachador | RF-13 | Ambos índices | Solo benchmark |
| UC-12 | Eliminar guía del índice | Supervisor | RF-13 | Ambos índices | No (suite) |
| UC-13 | Registrar operación en auditoría | (incluido por otros) | RF-07 | `PilaAuditoria` | Indirecto |
| UC-14 | Revertir última operación | Supervisor | RF-08 | `PilaAuditoria`, `Pedido` | No (suite) |
| UC-15 | Consultar historial de auditoría | Supervisor | RF-09 | `FormHistorialAuditoria` | Sí |

### Escenarios formales

**UC-06 Encolar paquete para despacho**
- *Precondición:* los datos del paquete son válidos.
- *Flujo principal:* 1) el despachador captura guía, peso, volumen, código postal, urgencia y destino; 2) el sistema valida y crea el paquete; 3) el sistema lo encola según su urgencia; 4) la tabla y el contador de pendientes se actualizan.
- *Flujos alternos:* 2a) un dato es inválido (peso ≤ 0, guía vacía): se muestra un mensaje y no se encola.
- *Postcondición:* el paquete queda en la cola en su posición de prioridad.

**UC-07 Asignar carga a vehículos**
- *Precondición:* hay paquetes en cola y vehículos en la flota.
- *Flujo principal:* 1) el despachador pide asignar; 2) el sistema desencola en orden de prioridad; 3) asigna cada paquete al vehículo con capacidad; 4) registra cada asignación en la auditoría; 5) muestra los resultados.
- *Flujos alternos:* 1a) cola vacía: se informa que no hay paquetes. 3a) ningún vehículo tiene capacidad: el paquete se marca como rechazado.
- *Postcondición:* los vehículos reflejan su nueva carga y la pila de auditoría tiene un registro por asignación.

**UC-14 Revertir última operación**
- *Precondición:* la pila de auditoría tiene al menos un registro y el pedido no está Entregado.
- *Flujo principal:* 1) el supervisor solicita revertir; 2) el sistema desapila el registro más reciente; 3) el pedido recupera el estado anterior del registro.
- *Flujos alternos:* 2a) pila vacía: error controlado. 3a) pedido Entregado: se rechaza la reversión.
- *Postcondición:* el estado del pedido coincide con el anterior a la operación.

**UC-02 Ubicar paquete en almacén**
- *Precondición:* hay al menos una ubicación libre.
- *Flujo principal:* 1) el operador entrega el paquete recibido; 2) el sistema asigna la primera ubicación libre; 3) registra la hora de recepción; 4) indexa la guía (UC-10).
- *Flujos alternos:* 2a) guía ya existente en el almacén: se rechaza. 2b) almacén lleno: se informa que no hay ubicación libre.
- *Postcondición:* el paquete tiene una ubicación zona-pasillo-nivel y es localizable por guía.

**UC-09 Reconstruir hoja de ruta**
- *Precondición:* Dijkstra ya produjo el vector de predecesores.
- *Flujo principal:* 1) el sistema recibe origen, destino, predecesores y etiquetas; 2) reconstruye recursivamente el camino desde el destino; 3) entrega la ruta en orden origen → destino.
- *Flujos alternos:* 2a) destino sin predecesor: ruta vacía y mensaje de destino inalcanzable. 2b) predecesores con ciclo o índice fuera de rango: error controlado.
- *Postcondición:* la hoja de ruta se muestra o se informa que no existe.

Los demás casos de uso (UC-01, 03, 04, 05, 08, 10, 11, 12, 13, 15) siguen el patrón actor → solicitud → validación → operación sobre la estructura → resultado, con el error controlado correspondiente descrito en los criterios de aceptación de la sección 3.
