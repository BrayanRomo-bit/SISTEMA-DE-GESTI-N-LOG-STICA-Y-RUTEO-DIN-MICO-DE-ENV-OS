# Sección 2 del Reporte Técnico: Arquitectura, Interfaces Abstractas y Modelado de TDAs (Fase 2)

**Proyecto Integrador:** Sistema de Gestión Logística y Ruteo Dinámico de Envíos  
**Institución:** Tecnológico Nacional de México — Ingeniería en Informática (III Semestre)  
**Asignaturas evaluadas:** Estructura de Datos (`AED-1026`) y Fundamentos / Ingeniería de Software (`IFE-1015`)  
**Integrante A (Lead de Arquitectura, Algoritmos de Ruteo & Gestión):** Brayan Giovanni Tovar Romo — Matrícula: `I25050387`  
**Integrante B (Lead de Gestión de Datos, Despacho & Aseguramiento de Calidad):** Kenia Aide Martínez Vallesteros — Matrícula: `I25050370`  
**Repositorio Central:** https://github.com/BrayanRomo-bit/SISTEMA-DE-GESTI-N-LOG-STICA-Y-RUTEO-DIN-MICO-DE-ENV-OS  
**Fecha:** Diciembre de 2026

---

## 1. Visión Arquitectónica y Diagrama de Paquetes (Actividades Integrante A)

La Fase 2 establece la estructura modular del **Sistema de Gestión Logística y Ruteo Dinámico de Envíos** bajo arquitectura orientada a objetos por capas, aplicando los principios **SOLID** (Responsabilidad Única, Segregación de Interfaces e Inversión de Dependencias) y la restricción estricta de implementar todos los contenedores y Tipos de Datos Abstractos (TDA) desde cero sin colecciones de caja negra.

![Diagrama de Paquetes Fase 2](diagramas/Diagrama_Paquetes_Fase2.svg)

| Paquete / Namespace | Responsable | Responsabilidad Arquitectónica (SRP) | Componentes Clave |
| :--- | :--- | :--- | :--- |
| `Nucleo.Contratos` | Int. A & Int. B | Define los 8 contratos abstractos (DIP/ISP) que desacoplan algoritmos, UI y servicios de las estructuras concretas. | `IGrafoPonderado`, `IColaPrioridadDespacho`, `IPilaAuditoria`, `IIndiceBusquedaPaquetes`, `IAlgoritmoRuteo`, `IReconstructorRuta`, `IOrdenadorPaquetes`, `IAsignadorCarga` |
| `Nucleo.Modelos` | Int. A & Int. B | Encapsula los TDAs del dominio logístico, enumeraciones de estado/prioridad y DTOs de resultados. | `NodoDistribucion`, `AristaVial`, `VehiculoFlota`, `PaqueteEnvio`, `Cliente`, `Pedido`, `TransicionesPedido`, `UbicacionAlmacen`, `RegistroAuditoria` |
| `Estructuras` | Int. A & Int. B | Implementa desde cero los contenedores de memoria dinámica y estática con ciclo de vida `IDisposable`. | `ListaDinamicaEnlazada<T>`, `ArregloDinamico<T>`, `ColaMinimaInterna`, `GrafoPonderadoLogistico`, `BufferRecepcionCircular`, `ColaPrioridadDespacho`, `PilaAuditoria`, `TablaHashPaquetes`, `ArbolBinarioBusquedaPaquetes`, `InventarioAlmacen` |
| `Algoritmos` | Int. A & Int. B | Aloja los motores algorítmicos puros (ruteo mínimo, reconstrucción recursiva, QuickSort y búsqueda). | `MotorDijkstra`, `OrdenadorQuickSort`, `BuscadorSecuencialYBinario`, `ReconstructorRutaRecursiva` |
| `Servicios` | Int. A | Coordina casos de uso de aplicación sobre los contratos: flota, asignación Best-Fit, rutas multidestino, persistencia JSON DRY y benchmarks 10k–100k. | `GestorFlotaVehicular`, `AsignadorCargaVehicular`, `PlanificadorViajesDespacho`, `ServicioPersistenciaJson`, `BancoPruebasRendimiento`, `ProveedorEscenarioLogistico` |
| `Visualizacion` y UI | Int. A & Int. B | Aísla el diseñador `Form [Design]` (`Form1.Designer.cs`, 5 pestañas), los eventos (`Form1.cs`), renderizadores GDI+ y matriz editable. | `Form1`, `FormMatrizAdyacencia`, `RenderizadorGrafo`, `RenderizadorGraficaBenchmark` |
| `Pruebas` | Int. B & Int. A | Suite autónoma de consola que valida invariantes, casos límite, estrés y flujo integrado entre módulos. | `ProgramaPruebas.cs` (**101 pruebas** unitarias, estrés e integración) |

---

## 2. Repositorio Base con Interfaces Abstractas (`Nucleo.Contratos`)

Para mitigar el acoplamiento entre módulos de ambos integrantes, se definieron **ocho interfaces abstractas** en `SISTEMA DE GESTIÓN LOGÍSTICA/Nucleo/Contratos/`:

| Contrato (Interfaz) | Operaciones Principales | Implementación Concreta | Consumidor(es) |
| :--- | :--- | :--- | :--- |
| `IGrafoPonderado : IDisposable` | `AgregarNodo`, `EliminarNodo`, `AgregarArista`, `ObtenerAdyacentesPorIndice`, `ObtenerMatrizAdyacencia` | `GrafoPonderadoLogistico` (Int. A) | `MotorDijkstra`, `RenderizadorGrafo`, `Form1` |
| `IAlgoritmoRuteo` | `CalcularRutaOptima(grafo, idOrigen, idDestino, reconstructorExterno?)` | `MotorDijkstra` (Int. A) | `Form1.EjecutarCalculoDijkstra` |
| `IReconstructorRuta` | `ReconstruirCamino(origen, destino, predecesores, etiquetas)` | `ReconstructorRutaRecursiva` (Int. B) | `MotorDijkstra` (inyectado desde `Form1`) |
| `IColaPrioridadDespacho` | `Encolar`, `Desencolar`, `VerFrente`, `Limpiar`, `Cantidad`, `EstaVacia` | `ColaPrioridadDespacho` (Int. B) y `AdaptadorColaEntrada` (Int. A) | `AsignadorCargaVehicular`, `ProveedorEscenarioLogistico`, `Form1` |
| `IAsignadorCarga` | `ProcesarColaDespacho(cola, pilaAuditoria?)`, `AsignarPaqueteIndividual` | `AsignadorCargaVehicular` (Int. A) | `Form1.btnProcesarCola_Click` |
| `IPilaAuditoria : IDisposable` | `Registrar(RegistroAuditoria)`, `Deshacer()`, `VerCima()`, `ObtenerHistorial()` | `PilaAuditoria` (Int. B) | `AsignadorCargaVehicular`, `InventarioAlmacen`, `Form1` |
| `IIndiceBusquedaPaquetes` | `Insertar`, `Eliminar`, `Buscar(guia, out comparaciones)`, `Limpiar` | `TablaHashPaquetes` y `ArbolBinarioBusquedaPaquetes` (Int. B) | `BancoPruebasRendimiento.EjecutarSuiteBusqueda`, `Form1` |
| `IOrdenadorPaquetes` | `Ordenar(paquetes, criterio, out comp, out interc)`, `EstaOrdenado` | `OrdenadorQuickSort` (Int. A) | `BancoPruebasRendimiento` |

> **Evidencia real de integración (Principio DIP):** `AsignadorCargaVehicular` del Integrante A se probó inicialmente con `AdaptadorColaEntrada` y luego se conectó directamente a `ColaPrioridadDespacho` y `PilaAuditoria` del Integrante B cambiando únicamente la instancia inyectada en `Form1.cs`.

---

## 3. Diagrama de Clases UML del Dominio Logístico y Estructuras

![Diagrama de Clases UML Fase 2](diagramas/Diagrama_Clases_Dominio_Fase2.svg)

---

## 4. Modelado e Implementación de TDAs con Memoria Dinámica (Actividades Integrante A)

### 4.1 Contenedores de Memoria Dinámica Desde Cero
- **`ListaDinamicaEnlazada<T>` + `NodoListaDinamica<T>`:** Lista enlazada simple con punteros explícitos `_cabeza` y `_cola`. Inserción al final/inicio y extracción del frente en $O(1)$. Implementa `IDisposable` recorriendo cada nodo en `Limpiar()` para anular `Siguiente = null` y `Dato = default!`, evitando referencias colgantes.
- **`ArregloDinamico<T>`:** Arreglo contiguo indexado en $O(1)$ con capacidad inicial configurable (8 por defecto). Duplica su capacidad al llenarse ($O(1)$ amortizado), se contrae a la mitad al bajar al 25% de uso (mínimo 8) y ejecuta `Array.Clear()` al redimensionar o liberar.
- **`ColaMinimaInterna`:** Montículo binario mínimo sobre un arreglo de estructuras por valor (`struct EntradaDistancia`) para evitar *boxing* y soportar extracción mínima en $O(\log V)$ dentro de `MotorDijkstra`.
- **`GrafoPonderadoLogistico`:** Combina `ArregloDinamico<NodoDistribucion>` con `ArregloDinamico<ListaDinamicaEnlazada<AristaVial>>` (listas de adyacencia de espacio $O(V + E)$) y proyección matricial bajo demanda mediante `ObtenerMatrizAdyacencia()`.

### 4.2 TDAs del Dominio Logístico (Nodos, Aristas y Flota Vehicular)

| TDA Implementado | Atributos y Estructura Interna | Invariantes y Validaciones | Uso de Memoria Dinámica |
| :--- | :--- | :--- | :--- |
| `NodoDistribucion` | `Id` (mayúsculas), `Nombre`, `Tipo` (`AlmacenCentral`, `CentroAcopio`, `DomicilioEntrega`), `CodigoPostal`, `CoordenadaX/Y`. | ID y nombre obligatorios; CP en rango `1000..99999`; actualización vía `ActualizarDatos()`. | Almacenado en `ArregloDinamico<NodoDistribucion>` dentro de `GrafoPonderadoLogistico`. |
| `AristaVial` | `IdOrigen`, `IdDestino`, `DistanciaKm`, `TiempoEstimadoMin`, `CostoPeaje`, `PesoCompuesto`. | Prohíbe lazos (`origen == destino`); distancia > 0 no NaN/Infinito; tiempo y peaje ≥ 0. | Encadenado en `ListaDinamicaEnlazada<AristaVial>` por vértice origen. |
| `VehiculoFlota` | `IdVehiculo`, `Modelo`, `Placa`, `CapacidadPesoKg`, `CapacidadVolumenM3`, `PesoActualKg`, `VolumenActualM3`, `_paquetesAsignados`. | Capacidades > 0; `PuedeCargar()` valida simultáneamente kg y m³ antes de `CargarPaquete()`. | Carga interna gestionada con `ListaDinamicaEnlazada<PaqueteEnvio>` propia (`IDisposable`). |
| `GestorFlotaVehicular` | Contenedor privado `_vehiculos` (`ListaDinamicaEnlazada<VehiculoFlota>`). | Impide duplicados de `IdVehiculo`; al eliminar invoca `vehiculo.Dispose()`. | Lista enlazada dinámica de unidades; libera toda la flota en `Limpiar()` y `Dispose()`. |

---

## 5. TDAs de Paquetería, Clientes, Pedidos y Buffers de Recepción (Actividades Integrante B)

### 5.1 Especificación de TDAs (Paquetes, Clientes, Pedidos y Entidades Auxiliares)

| TDA / Clase | Estado Encapsulado | Reglas de Negocio e Invariantes | Contenedor / Pruebas |
| :--- | :--- | :--- | :--- |
| `PaqueteEnvio` | `NumeroGuia` (normalizado), `PesoKg`, `VolumenM3`, `CodigoPostalDestino`, `Urgencia`, `IdNodoDestino`. | Guía obligatoria; peso y volumen > 0; CP `1000..99999`; destino por defecto `DOM-01`. | Referenciado en buffers, índices, cola, flota y pedidos. |
| `Cliente` | `IdCliente`, `NombreCompleto`, `CodigoPostal` (solo lectura). | ID y nombre obligatorios; CP `1000..99999`. Minimización de datos (LFPDPPP) sin teléfono, correo ni domicilio completo. | Asociado a `Pedido` (`PED-10`, `PED-11`). |
| `Pedido` + `TransicionesPedido` | `IdPedido`, `Cliente`, `Estado` (`EstadoPedido`), `_paquetes` (`ArregloDinamico<PaqueteEnvio>`). | Inicia en `Registrado`; flujo lineal `Registrado → EnCola → Asignado → EnRuta → Entregado` o `Cancelado`; `Entregado` es irreversible. | `ArregloDinamico<PaqueteEnvio>` con `IDisposable` (`PED-01..11`). |
| `UbicacionAlmacen` y `RegistroAuditoria` | `Zona-Pasillo-Nivel` (ej. `A-01-2`); evento inmutable con `Operacion`, `NumeroGuia`, estados previo/nuevo e `InstanteUtc`. | Zona A–Z, pasillo 1–99, nivel 1–9; `Parsear()` valida formato; registro inmutable soporta reversión LIFO. | Usados en `InventarioAlmacen` y `PilaAuditoria` (`ALM-04`, `PIL-01..10`). |

### 5.2 Diseño de Buffers Estáticos vs. Dinámicos y Justificación de Memoria Principal

![Organización de memoria de buffers y contenedores](diagramas/Diagrama_Memoria_Buffers_Fase2.svg)

En el CLR de 64 bits (.NET 10 x64), cada referencia a `PaqueteEnvio` ocupa **8 bytes** y un arreglo administrado agrega **24 bytes** de encabezado. Los objetos `PaqueteEnvio` no se duplican entre estructuras: solo se almacenan sus referencias.

| Capacidad ($C$) | Buffer Estático Circular ($8 \cdot C + 24\text{ B}$) | Arreglo Dinámico (Pico al Redimensionar) | Lista Enlazada Dinámica (~$32\text{ B} \times C$) |
| ---: | ---: | ---: | ---: |
| 64 | **536 B** | 536 B + 280 B = **816 B** (+52.2%) | ~**2,048 B** (3.8× más) |
| 1,024 | **8,216 B** | 8,216 B + 4,120 B = **12,336 B** (+50.1%) | ~**32,768 B** (4.0× más) |
| 16,384 | **131,096 B** | 131,096 B + 65,560 B = **196,656 B** (+50.0%) | ~**524,288 B** (4.0× más) |

**Justificación arquitectónica:**
- **Recepción (`BufferRecepcionCircular`, estático):** Reserva memoria una única vez, opera `Recibir` y `Extraer` en $O(1)$ mediante índices circulares `(_cabeza + _cantidad) % Capacidad`, elimina el pico de +50% al redimensionar y ejerce control de flujo (*backpressure*) devolviendo `false` cuando alcanza su límite.
- **Pedidos y trazas (`ArregloDinamico<T>`, dinámico):** Adecuado cuando el número de paquetes por pedido es variable e impredecible y se requiere acceso por índice en $O(1)$ con limpieza explícita `Array.Clear()`.
- **Flota y adyacencias (`ListaDinamicaEnlazada<T>`, dinámica):** Aunque consume ~32 bytes por nodo en x64, evita desplazamientos contiguos ante altas y bajas frecuentes de unidades o aristas viales.

---

## 6. Verificación de Entregables de Fase 2 y Referencias

- **Contratos abstractos:** 8 interfaces completas en `Nucleo/Contratos/`.
- **Cero cajas negras y control de memoria:** Todas las estructuras implementan `IDisposable` y rechazan uso posterior con `ObjectDisposedException`.
- **Suite de pruebas asociada a Fase 2 (`Pruebas/ProgramaPruebas.cs`):** **11/11** en pedidos/clientes (`PED-01..11`), **8/8** en buffer circular (`BUF-01..08`) y **7/7** en almacén (`ALM-01..07`), dentro de **101/101 pruebas aprobadas** en el proyecto integrado.

### Referencias
- Cormen, T. H., Leiserson, C. E., Rivest, R. L., & Stein, C. (2022). *Introduction to algorithms* (4th ed.). The MIT Press.
- Gamma, E., Helm, R., Johnson, R., & Vlissides, J. (1994). *Design patterns: Elements of reusable object-oriented software*. Addison-Wesley.
- Martin, R. C. (2017). *Clean architecture: A craftsman's guide to software structure and design*. Prentice Hall.
- Sedgewick, R., & Wayne, K. (2011). *Algorithms* (4th ed.). Addison-Wesley Professional.
