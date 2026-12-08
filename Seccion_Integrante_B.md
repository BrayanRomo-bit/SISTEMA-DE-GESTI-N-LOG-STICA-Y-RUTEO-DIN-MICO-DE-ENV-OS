# Contribución del Integrante B: Despacho, Almacén y Paquetería

**Integrante B:** _(escribe tu nombre completo)_ — GitHub: kniaaide
**Asignaturas:** Estructura de Datos (AED-1026) e Ingeniería de Software (IFE-1015)
**Alcance:** levantamiento de requerimientos, casos de uso, cola de prioridad, pila de auditoría, índice de paquetería (tabla hash y ABB/AVL), reconstructor de ruta, buffer de recepción, TDAs de pedido y cliente, almacén y suite de pruebas.

---

## 1. Requerimientos y casos de uso

El catálogo completo (22 requerimientos funcionales, 8 no funcionales, ciclo de vida del pedido y especificación de escenarios) está en `Documentacion/Catalogo_Requerimientos_IEEE830.md`. El diagrama es la **Figura B1** (`Documentacion/Diagrama_Casos_de_Uso.png`): tres actores (Operador de recepción, Despachador y Supervisor) y quince casos de uso agrupados en recepción y almacén, despacho, paquetería e índice, y auditoría.

> Insertar aquí la imagen **Figura B1. Diagrama de casos de uso del sistema.**

## 2. Justificación técnica de las estructuras

| Estructura | Problema que resuelve | Por qué esta y no otra |
|---|---|---|
| **Cola de prioridad** (montículo binario mínimo) | Despachar Express antes que Prioritario y Estándar | Una lista ordenada cuesta O(n) por inserción; el montículo cuesta O(log n) por insertar y por extraer. Un número de secuencia desempata por orden de llegada, así que el despacho es estable (FIFO por nivel) |
| **Pila de auditoría** (nodos enlazados) | Revertir siempre la operación más reciente | La reversión es naturalmente LIFO; apilar y desapilar son O(1) sin redimensionar |
| **Tabla hash** con encadenamiento y hash FNV-1a | Localizar un paquete por guía casi en tiempo constante | Búsqueda, inserción y eliminación en O(1) promedio; se redimensiona al superar 75 % de carga |
| **ABB auto-balanceado (AVL)** | Alternativa ordenada del índice | Un ABB simple se degrada a O(n) si las guías llegan en orden creciente, algo habitual en guías consecutivas; el AVL garantiza O(log n) y permite recorrido en orden |
| **Reconstructor recursivo** | Armar la hoja de ruta desde el vector de predecesores | La ruta se define recursivamente (camino al predecesor + el nodo actual); detecta ciclos para no recursar sin fin |
| **Buffer circular** (arreglo de capacidad fija) | Absorber la llegada de paquetes con memoria predecible | Recibir y extraer en O(1); si se llena, rechaza en lugar de crecer sin límite (control de flujo) |
| **Malla de almacén** (zonas × pasillos × niveles) | Ubicar físicamente cada paquete | Dirección calculable a partir de la posición; el contenido de una ubicación se consulta en O(1) |

## 3. Complejidad temporal y espacial

| Estructura | Operación | Tiempo | Espacio |
|---|---|---|---|
| ColaPrioridadDespacho | Encolar | O(log n) amortizado | O(n) |
| | Desencolar | O(log n) | |
| | VerFrente | O(1) | |
| PilaAuditoria | Registrar, Deshacer, VerCima | O(1) | O(n) |
| | ObtenerHistorial | O(n) | |
| TablaHashPaquetes | Insertar, Buscar, Eliminar | O(1) promedio, O(n) peor caso | O(n) |
| | Redimensionar | O(n), O(1) amortizado por inserción | |
| ArbolBinarioBusquedaPaquetes (AVL) | Insertar, Buscar, Eliminar | O(log n) garantizado | O(n); pila de llamadas proporcional a la altura |
| | RecorridoInOrden | O(n) | |
| ReconstructorRutaRecursiva | ReconstruirCamino | O(k), k = nodos de la ruta | O(k) por la pila de recursión |
| BufferRecepcionCircular | Recibir, Extraer | O(1) | O(C), C = capacidad fija |
| InventarioAlmacen | Recibir, ObtenerUbicacion, RegistrarSalida | O(N), N = ubicaciones | O(N) |
| | ContenidoDe | O(1) | |
| Pedido | AgregarPaquete | O(1) amortizado | O(m), m = paquetes |

`InventarioAlmacen` recorre la malla para buscar una guía o la primera ubicación libre. Es una decisión deliberada de simplicidad; como mejora futura se puede indexar las guías con `TablaHashPaquetes` para bajar esas operaciones a O(1).

## 4. Traza de la tabla hash

Se insertan las guías `ENV-1001` a `ENV-1020` en una tabla de capacidad inicial 16. El índice de cubeta es `hash FNV-1a % capacidad`. Los valores se calcularon con el mismo algoritmo del código.

| # | Guía | Hash (uint) | Capacidad | Cubeta | Evento |
|---|---|---|---|---|---|
| 1 | ENV-1001 | 1,864,205,037 | 16 | 13 | |
| 2 | ENV-1002 | 1,813,872,180 | 16 | 4 | |
| 3 | ENV-1003 | 1,830,649,799 | 16 | 7 | |
| 4 | ENV-1004 | 1,780,316,942 | 16 | 14 | |
| 5 | ENV-1005 | 1,797,094,561 | 16 | 1 | |
| 6 | ENV-1006 | 1,746,761,704 | 16 | 8 | |
| 7 | ENV-1007 | 1,763,539,323 | 16 | 11 | |
| 8 | ENV-1008 | 1,713,206,466 | 16 | 2 | |
| 9 | ENV-1009 | 1,729,984,085 | 16 | 5 | |
| 10 | ENV-1010 | 1,411,356,419 | 16 | 3 | |
| 11 | ENV-1011 | 1,394,578,800 | 16 | 0 | |
| 12 | ENV-1012 | 1,444,911,657 | 16 | 9 | Carga 12/16 = 75 % |
| 13 | ENV-1013 | 1,428,134,038 | 16 → 32 | 22 | **Redimensionado**: 12 + 1 > 16 × 0.75; los nodos se reenlazan con el nuevo módulo |
| 14 | ENV-1014 | 1,478,466,895 | 32 | 15 | |
| 15 | ENV-1015 | 1,461,689,276 | 32 | 28 | |
| 16 | ENV-1016 | 1,512,022,133 | 32 | 21 | **Colisión** con ENV-1009; se encadena al frente de la cubeta |
| 17 | ENV-1017 | 1,495,244,514 | 32 | 2 | **Colisión** con ENV-1008 |
| 18 | ENV-1018 | 1,545,577,371 | 32 | 27 | **Colisión** con ENV-1007 |
| 19 | ENV-1019 | 1,528,799,752 | 32 | 8 | **Colisión** con ENV-1006 |
| 20 | ENV-1020 | 3,793,233,864 | 32 | 8 | **Colisión**: cadena de tres (ENV-1020 → ENV-1019 → ENV-1006) |

Estado final (cubetas con cadenas): 2 = [ENV-1017, ENV-1008]; 8 = [ENV-1020, ENV-1019, ENV-1006]; 21 = [ENV-1016, ENV-1009]; 27 = [ENV-1018, ENV-1007].

**Traza del ABB (AVL).** Al insertar `ENV-1001`, `ENV-1002` y `ENV-1003` en ese orden, un ABB simple formaría una lista de altura 3. Tras la tercera inserción la raíz ENV-1001 queda con factor de balance −2, y una rotación a la izquierda deja a `ENV-1002` como raíz con `ENV-1001` a la izquierda y `ENV-1003` a la derecha (altura 2). La prueba ABB-06 repite esto con 10,000 guías ascendentes y comprueba que la altura y las comparaciones por búsqueda no superan 20.

## 5. Buffer de recepción: justificación de memoria

El buffer circular reserva un arreglo de referencias una sola vez. En una arquitectura x64 cada referencia ocupa 8 bytes y el arreglo suma unos 24 bytes de encabezado; los objetos `PaqueteEnvio` no se copian, solo se apuntan. Las cifras son **estimaciones teóricas**, no mediciones.

| Capacidad (C) | Buffer circular (8·C + 24 B) | Arreglo dinámico que crece al doble, pico al redimensionar |
|---|---|---|
| 64 | 536 B | 536 B + 280 B (arreglo previo de 32) |
| 1,024 | 8,216 B | 8,216 B + 4,120 B (arreglo previo de 512) |
| 16,384 | 131,096 B | 131,096 B + 65,560 B (arreglo previo de 8,192) |

El buffer de capacidad fija consume siempre lo mismo y nunca tiene el pico de copia de un arreglo dinámico. A cambio, cuando se llena rechaza paquetes (`Recibir` devuelve falso), y el llamador debe vaciarlo hacia la cola de prioridad. Esa es la política de control de flujo elegida.

## 6. Plan de pruebas y resultados

La suite está en `Pruebas/` (proyecto de consola, `dotnet run`). Cada prueba imprime la entrada, el resultado esperado, el obtenido y PASA o FALLA.

**Tabla B3. Resumen de resultados.**

| Grupo | Módulo | Pruebas | Aprobadas | Fallidas | Tipo |
|---|---|---|---|---|---|
| COL-01 a COL-10 | Cola de prioridad | 10 | 10 | 0 | Unitarias y estrés (20,000 paquetes) |
| PIL-01 a PIL-10 | Pila de auditoría | 10 | 10 | 0 | Unitarias y estrés (10,000 registros) |
| IDX-01 a IDX-10 | Tabla hash | 10 | 10 | 0 | Unitarias y estrés (1,000 guías) |
| ABB-01 a ABB-07 | ABB / AVL | 7 | 7 | 0 | Unitarias y estrés (10,000 guías ordenadas) |
| REC-01 a REC-06 | Reconstructor de ruta | 6 | 6 | 0 | Unitarias y casos límite |
| PED-01 a PED-11 | Pedido, cliente, transiciones | 11 | 11 | 0 | Unitarias |
| BUF-01 a BUF-08 | Buffer circular | 8 | 8 | 0 | Unitarias y casos límite |
| ALM-01 a ALM-07 | Almacén | 7 | 7 | 0 | Unitarias |
| INT-01 a INT-03 | Flujos entre módulos | 3 | 3 | 0 | Integración |
| **Total** | | **72** | **72** | **0** | |

Casos límite cubiertos: colas y pilas vacías, buffer lleno, almacén lleno, claves duplicadas en el índice, índices inexistentes, grafo no conexo, ciclo en predecesores, uso posterior a `Dispose` y transiciones de pedido inválidas.

_Nota sobre la ejecución:_ estos resultados se obtuvieron con `dotnet run -c Release` en .NET 10.0.115 (Linux), el 7 de diciembre de 2026. Vuelve a ejecutar la suite en tu equipo con Windows y anota la fecha y el resultado si difiere.

## 7. Conclusiones individuales

_(Escríbelas con tus propias palabras. Algunas preguntas guía:)_
- ¿Qué ventaja concreta viste de implementar tú mismo el montículo, la pila y los índices frente a usar colecciones de la biblioteca?
- ¿Qué problema encontraste al integrar tus módulos con los contratos del Integrante A, y cómo lo resolviste?
- ¿Qué estructura elegirías para el índice en un caso real y por qué (hash o AVL)?
- ¿Qué aprendiste sobre pruebas de casos límite y estrés que no habrías cubierto probando solo el caso normal?

## 8. Referencias (APA 7)

Cormen, T. H., Leiserson, C. E., Rivest, R. L., & Stein, C. (2022). *Introduction to algorithms* (4th ed.). The MIT Press.

IEEE. (1998). *IEEE recommended practice for software requirements specifications* (IEEE Std 830-1998). IEEE Computer Society.

Martin, R. C. (2017). *Clean architecture: A craftsman's guide to software structure and design*. Prentice Hall.

Sommerville, I. (2016). *Software engineering* (10th ed.). Pearson.
