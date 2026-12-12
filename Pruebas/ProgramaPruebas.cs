using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Algoritmos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Servicios;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Pruebas
{
    internal static class Program
    {
        private static int _aprobadas;
        private static int _fallidas;

        private static int Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Suite unificada de pruebas del proyecto integrado ===");
            Console.WriteLine();

            PruebasCola();
            PruebasPila();
            PruebasIndiceHash();
            PruebasIndiceAbb();
            PruebasReconstructor();
            PruebasPedidos();
            PruebasBuffer();
            PruebasAlmacen();
            PruebasIntegracion();
            PruebasGrafo();
            PruebasDijkstra();
            PruebasAsignacion();
            PruebasQuickSort();
            PruebasVolumetriaYViajes();
            PruebasConfiguracionDryYEstados();
            PruebasMatrizYPrioridadReparto();

            Console.WriteLine();
            Console.WriteLine($"Resumen: {_aprobadas} aprobadas, {_fallidas} fallidas, {_aprobadas + _fallidas} en total.");
            return _fallidas == 0 ? 0 : 1;
        }

        // ---------- Motor de verificación ----------

        /// <summary>
        /// Ejecuta la prueba y compara el texto obtenido contra el esperado.
        /// Si la prueba lanza una excepción, el resultado obtenido es "EXCEPCIÓN <tipo>".
        /// </summary>
        private static void Verificar(string id, string descripcion, string esperado, Func<string> prueba)
        {
            string obtenido;
            try
            {
                obtenido = prueba();
            }
            catch (Exception ex)
            {
                obtenido = "EXCEPCIÓN " + ex.GetType().Name;
            }

            bool ok = obtenido == esperado;
            if (ok) _aprobadas++; else _fallidas++;

            Console.WriteLine($"[{(ok ? "PASA " : "FALLA")}] {id}  {descripcion}");
            Console.WriteLine($"        esperado: {esperado}");
            Console.WriteLine($"        obtenido: {obtenido}");
        }

        // ---------- Fábricas de datos de prueba ----------

        private static PaqueteEnvio Paquete(string guia, NivelUrgencia urgencia) =>
            new PaqueteEnvio(guia, 10.0, 1.0, 1000, urgencia, "N");

        private static RegistroAuditoria Registro(
            string guia,
            EstadoPedido anterior = EstadoPedido.Registrado,
            EstadoPedido nuevo = EstadoPedido.EnCola) =>
            new RegistroAuditoria(TipoOperacionAuditoria.CambioEstado, guia, anterior, nuevo, "prueba");

        private static string GuiaIndice(int i) => $"ENV-{i:D5}";

        private static NivelUrgencia UrgenciaDe(int i) => (i % 3) switch
        {
            0 => NivelUrgencia.Express,
            1 => NivelUrgencia.Prioritario,
            _ => NivelUrgencia.Estandar
        };

        private static int Rango(NivelUrgencia urgencia) => urgencia switch
        {
            NivelUrgencia.Express => 0,
            NivelUrgencia.Prioritario => 1,
            _ => 2
        };

        private static string Vaciar(ColaPrioridadDespacho cola)
        {
            using ArregloDinamico<string> guias = new ArregloDinamico<string>(Math.Max(4, cola.Cantidad));
            while (!cola.EstaVacia)
                guias.Agregar(cola.Desencolar().NumeroGuia);

            return string.Join(" ", guias.CopiarAArreglo());
        }

        private static string Unir(string[] ruta) =>
            ruta.Length == 0 ? "VACÍA" : string.Join(" -> ", ruta);

        private static void IrA(Pedido pedido, params EstadoPedido[] pasos)
        {
            foreach (EstadoPedido paso in pasos)
                pedido.CambiarEstado(paso);
        }

        // ---------- Cola de prioridad de despacho ----------

        private static void PruebasCola()
        {
            Console.WriteLine("--- Cola de prioridad de despacho ---");

            Verificar("COL-01", "Entrada: 1 paquete Estándar. Cantidad y EstaVacia.",
                "1|False", () =>
                {
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("E1", NivelUrgencia.Estandar));
                    return $"{cola.Cantidad}|{cola.EstaVacia}";
                });

            Verificar("COL-02", "Entrada: E1 Estándar, X1 Express, P1 Prioritario, X2 Express. Salida por urgencia.",
                "X1 X2 P1 E1", () =>
                {
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("E1", NivelUrgencia.Estandar));
                    cola.Encolar(Paquete("X1", NivelUrgencia.Express));
                    cola.Encolar(Paquete("P1", NivelUrgencia.Prioritario));
                    cola.Encolar(Paquete("X2", NivelUrgencia.Express));
                    return Vaciar(cola);
                });

            Verificar("COL-03", "Entrada: A, B, C Express. Dentro del mismo nivel sale en orden de llegada (FIFO).",
                "A B C", () =>
                {
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("A", NivelUrgencia.Express));
                    cola.Encolar(Paquete("B", NivelUrgencia.Express));
                    cola.Encolar(Paquete("C", NivelUrgencia.Express));
                    return Vaciar(cola);
                });

            Verificar("COL-04", "Entrada: X1 Express, P1 Prioritario. VerFrente no cambia la Cantidad.",
                "X1|2", () =>
                {
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("X1", NivelUrgencia.Express));
                    cola.Encolar(Paquete("P1", NivelUrgencia.Prioritario));
                    return $"{cola.VerFrente().NumeroGuia}|{cola.Cantidad}";
                });

            Verificar("COL-05", "Entrada: X1 Express, P1 Prioritario. VerFrente coincide con lo que Desencolar devuelve.",
                "X1|X1", () =>
                {
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("X1", NivelUrgencia.Express));
                    cola.Encolar(Paquete("P1", NivelUrgencia.Prioritario));
                    string visto = cola.VerFrente().NumeroGuia;
                    string extraido = cola.Desencolar().NumeroGuia;
                    return $"{visto}|{extraido}";
                });

            Verificar("COL-06", "Entrada: cola vacía. Desencolar debe lanzar excepción controlada.",
                "EXCEPCIÓN InvalidOperationException", () =>
                {
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Desencolar();
                    return "sin excepción";
                });

            Verificar("COL-07", "Entrada: cola vacía. VerFrente debe lanzar excepción controlada.",
                "EXCEPCIÓN InvalidOperationException", () =>
                {
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.VerFrente();
                    return "sin excepción";
                });

            Verificar("COL-08", "Entrada: 3 paquetes, luego Limpiar. Cantidad y EstaVacia.",
                "0|True", () =>
                {
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("A", NivelUrgencia.Estandar));
                    cola.Encolar(Paquete("B", NivelUrgencia.Express));
                    cola.Encolar(Paquete("C", NivelUrgencia.Prioritario));
                    cola.Limpiar();
                    return $"{cola.Cantidad}|{cola.EstaVacia}";
                });

            Verificar("COL-09", "Entrada: E1, X1, P1. ObtenerElementosPendientes muestra el orden de despacho sin modificar la cola.",
                "X1 P1 E1|3", () =>
                {
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("E1", NivelUrgencia.Estandar));
                    cola.Encolar(Paquete("X1", NivelUrgencia.Express));
                    cola.Encolar(Paquete("P1", NivelUrgencia.Prioritario));
                    PaqueteEnvio[] pendientes = cola.ObtenerElementosPendientes();
                    string[] guias = new string[pendientes.Length];
                    for (int i = 0; i < pendientes.Length; i++)
                        guias[i] = pendientes[i].NumeroGuia;
                    return string.Join(" ", guias) + "|" + cola.Cantidad;
                });

            Verificar("COL-10", "Estrés: 20,000 paquetes con urgencias mezcladas. Orden por urgencia y FIFO en cada nivel.",
                "OK|20000", () =>
                {
                    const int total = 20000;
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    for (int i = 0; i < total; i++)
                        cola.Encolar(Paquete(GuiaIndice(i), UrgenciaDe(i)));

                    int extraidos = 0;
                    int rangoAnterior = -1;
                    int indiceAnterior = -1;
                    bool ordenCorrecto = true;

                    while (!cola.EstaVacia)
                    {
                        PaqueteEnvio p = cola.Desencolar();
                        int indice = int.Parse(p.NumeroGuia.Substring(4));
                        int rango = Rango(p.Urgencia);

                        if (rango < rangoAnterior || (rango == rangoAnterior && indice < indiceAnterior))
                            ordenCorrecto = false;

                        rangoAnterior = rango;
                        indiceAnterior = indice;
                        extraidos++;
                    }

                    return ordenCorrecto && extraidos == total ? $"OK|{extraidos}" : $"ERROR|{extraidos}";
                });
        }

        // ---------- Pila de auditoría ----------

        private static void PruebasPila()
        {
            Console.WriteLine();
            Console.WriteLine("--- Pila de auditoría ---");

            Verificar("PIL-01", "Entrada: registros G1 y G2. Deshacer devuelve primero el último (LIFO).",
                "G2|G1", () =>
                {
                    using PilaAuditoria pila = new PilaAuditoria();
                    pila.Registrar(Registro("G1"));
                    pila.Registrar(Registro("G2"));
                    string primero = pila.Deshacer().NumeroGuia;
                    string segundo = pila.Deshacer().NumeroGuia;
                    return $"{primero}|{segundo}";
                });

            Verificar("PIL-02", "Entrada: pila vacía. Deshacer debe lanzar excepción controlada.",
                "EXCEPCIÓN InvalidOperationException", () =>
                {
                    using PilaAuditoria pila = new PilaAuditoria();
                    pila.Deshacer();
                    return "sin excepción";
                });

            Verificar("PIL-03", "Entrada: registro G1. VerCima no retira el registro.",
                "G1|1", () =>
                {
                    using PilaAuditoria pila = new PilaAuditoria();
                    pila.Registrar(Registro("G1"));
                    string cima = pila.VerCima().NumeroGuia;
                    return $"{cima}|{pila.Cantidad}";
                });

            Verificar("PIL-04", "Entrada: registro nulo. Registrar debe lanzar ArgumentNullException.",
                "EXCEPCIÓN ArgumentNullException", () =>
                {
                    using PilaAuditoria pila = new PilaAuditoria();
                    pila.Registrar(null!);
                    return "sin excepción";
                });

            Verificar("PIL-05", "Entrada: registro EnCola→Asignado. Deshacer entrega el estado anterior para revertir.",
                "EnCola", () =>
                {
                    using PilaAuditoria pila = new PilaAuditoria();
                    pila.Registrar(Registro("G1", EstadoPedido.EnCola, EstadoPedido.Asignado));
                    return pila.Deshacer().EstadoAnterior.ToString();
                });

            Verificar("PIL-06", "Entrada: 1 registro y luego Dispose. La Cantidad queda en 0.",
                "0", () =>
                {
                    PilaAuditoria pila = new PilaAuditoria();
                    pila.Registrar(Registro("G1"));
                    pila.Dispose();
                    return pila.Cantidad.ToString();
                });

            Verificar("PIL-07", "Entrada: pila disposed. Registrar debe lanzar ObjectDisposedException.",
                "EXCEPCIÓN ObjectDisposedException", () =>
                {
                    PilaAuditoria pila = new PilaAuditoria();
                    pila.Dispose();
                    pila.Registrar(Registro("G1"));
                    return "sin excepción";
                });

            Verificar("PIL-08", "Entrada: 10,000 registros. Deshacer todos deja la pila vacía.",
                "0|10000", () =>
                {
                    using PilaAuditoria pila = new PilaAuditoria();
                    for (int i = 0; i < 10000; i++)
                        pila.Registrar(Registro(GuiaIndice(i)));

                    int retirados = 0;
                    while (!pila.EstaVacia)
                    {
                        pila.Deshacer();
                        retirados++;
                    }

                    return $"{pila.Cantidad}|{retirados}";
                });

            Verificar("PIL-09", "Entrada: G1, G2, G3. ObtenerHistorial los devuelve del más reciente al más antiguo sin retirarlos.",
                "G3 G2 G1|3", () =>
                {
                    using PilaAuditoria pila = new PilaAuditoria();
                    pila.Registrar(Registro("G1"));
                    pila.Registrar(Registro("G2"));
                    pila.Registrar(Registro("G3"));
                    RegistroAuditoria[] historial = pila.ObtenerHistorial();
                    string[] guias = new string[historial.Length];
                    for (int i = 0; i < historial.Length; i++)
                        guias[i] = historial[i].NumeroGuia;
                    return string.Join(" ", guias) + "|" + pila.Cantidad;
                });

            Verificar("PIL-10", "Entrada: 2 registros, luego Limpiar y nuevo registro G3.",
                "0|1|G3", () =>
                {
                    using PilaAuditoria pila = new PilaAuditoria();
                    pila.Registrar(Registro("G1"));
                    pila.Registrar(Registro("G2"));
                    pila.Limpiar();
                    int trasLimpiar = pila.Cantidad;
                    pila.Registrar(Registro("G3"));
                    return $"{trasLimpiar}|{pila.Cantidad}|{pila.VerCima().NumeroGuia}";
                });
        }

        // ---------- Índice de paquetería (tabla hash) ----------

        private static void PruebasIndiceHash()
        {
            Console.WriteLine();
            Console.WriteLine("--- Índice de paquetería (tabla hash) ---");

            Verificar("IDX-01", "Entrada: insertar ENV-1001. Buscar la misma guía.",
                "ENV-1001", () =>
                {
                    using TablaHashPaquetes indice = new TablaHashPaquetes();
                    indice.Insertar(Paquete("ENV-1001", NivelUrgencia.Express));
                    return indice.Buscar("ENV-1001", out _)?.NumeroGuia ?? "NULL";
                });

            Verificar("IDX-02", "Entrada: índice vacío. Buscar ENV-9999 devuelve null sin excepción.",
                "NULL", () =>
                {
                    using TablaHashPaquetes indice = new TablaHashPaquetes();
                    return indice.Buscar("ENV-9999", out _)?.NumeroGuia ?? "NULL";
                });

            Verificar("IDX-03", "Entrada: insertar ENV-1001 dos veces. La segunda debe lanzar ArgumentException.",
                "EXCEPCIÓN ArgumentException", () =>
                {
                    using TablaHashPaquetes indice = new TablaHashPaquetes();
                    indice.Insertar(Paquete("ENV-1001", NivelUrgencia.Express));
                    indice.Insertar(Paquete("ENV-1001", NivelUrgencia.Estandar));
                    return "sin excepción";
                });

            Verificar("IDX-04", "Entrada: insertar ENV-1001 dos veces (la segunda se rechaza). Cantidad debe seguir en 1.",
                "1", () =>
                {
                    using TablaHashPaquetes indice = new TablaHashPaquetes();
                    indice.Insertar(Paquete("ENV-1001", NivelUrgencia.Express));
                    try
                    {
                        indice.Insertar(Paquete("ENV-1001", NivelUrgencia.Estandar));
                    }
                    catch (ArgumentException)
                    {
                        // Esperado: el duplicado se rechaza y el índice conserva el original.
                    }
                    return indice.Cantidad.ToString();
                });

            Verificar("IDX-05", "Entrada: insertar ENV-1001 y eliminarlo. Eliminar devuelve True y Buscar ya no lo encuentra.",
                "True|NULL", () =>
                {
                    using TablaHashPaquetes indice = new TablaHashPaquetes();
                    indice.Insertar(Paquete("ENV-1001", NivelUrgencia.Express));
                    bool eliminado = indice.Eliminar("ENV-1001");
                    string despues = indice.Buscar("ENV-1001", out _)?.NumeroGuia ?? "NULL";
                    return $"{eliminado}|{despues}";
                });

            Verificar("IDX-06", "Entrada: índice vacío. Eliminar ENV-9999 devuelve False.",
                "False", () =>
                {
                    using TablaHashPaquetes indice = new TablaHashPaquetes();
                    return indice.Eliminar("ENV-9999").ToString();
                });

            Verificar("IDX-07", "Entrada: 1,000 guías (fuerza varios redimensionados). Todas deben encontrarse.",
                "1000|1000", () =>
                {
                    using TablaHashPaquetes indice = new TablaHashPaquetes();
                    for (int i = 0; i < 1000; i++)
                        indice.Insertar(Paquete(GuiaIndice(i), NivelUrgencia.Estandar));

                    int encontrados = 0;
                    for (int i = 0; i < 1000; i++)
                    {
                        if (indice.Buscar(GuiaIndice(i), out _) is not null)
                            encontrados++;
                    }

                    return $"{indice.Cantidad}|{encontrados}";
                });

            Verificar("IDX-08", "Entrada: 1,000 guías, se eliminan las pares. Quedan 500 y todas las impares siguen.",
                "500|500", () =>
                {
                    using TablaHashPaquetes indice = new TablaHashPaquetes();
                    for (int i = 0; i < 1000; i++)
                        indice.Insertar(Paquete(GuiaIndice(i), NivelUrgencia.Estandar));

                    for (int i = 0; i < 1000; i += 2)
                        indice.Eliminar(GuiaIndice(i));

                    int imparesEncontrados = 0;
                    for (int i = 1; i < 1000; i += 2)
                    {
                        if (indice.Buscar(GuiaIndice(i), out _) is not null)
                            imparesEncontrados++;
                    }

                    return $"{indice.Cantidad}|{imparesEncontrados}";
                });

            Verificar("IDX-09", "Entrada: buscar una guía existente. Las comparaciones contadas deben ser al menos 1.",
                "True", () =>
                {
                    using TablaHashPaquetes indice = new TablaHashPaquetes();
                    indice.Insertar(Paquete("ENV-00001", NivelUrgencia.Express));
                    indice.Buscar("ENV-00001", out long comparaciones);
                    return (comparaciones >= 1).ToString();
                });

            Verificar("IDX-10", "Entrada: 5 guías y luego Limpiar. La Cantidad queda en 0.",
                "0", () =>
                {
                    using TablaHashPaquetes indice = new TablaHashPaquetes();
                    for (int i = 0; i < 5; i++)
                        indice.Insertar(Paquete(GuiaIndice(i), NivelUrgencia.Estandar));
                    indice.Limpiar();
                    return indice.Cantidad.ToString();
                });
        }

        // ---------- Índice de paquetería (Árbol Binario de Búsqueda - ABB) ----------

        private static void PruebasIndiceAbb()
        {
            Console.WriteLine();
            Console.WriteLine("--- Índice de paquetería (Árbol Binario de Búsqueda - ABB) ---");

            Verificar("ABB-01", "Entrada: insertar ENV-1001. Buscar con normalización de minúsculas.",
                "ENV-1001|True", () =>
                {
                    using ArbolBinarioBusquedaPaquetes abb = new ArbolBinarioBusquedaPaquetes();
                    abb.Insertar(Paquete("ENV-1001", NivelUrgencia.Express));
                    PaqueteEnvio? encontrado = abb.Buscar(" env-1001 ", out long comparaciones);
                    return $"{encontrado?.NumeroGuia ?? "NULL"}|{comparaciones >= 1}";
                });

            Verificar("ABB-02", "Entrada: árbol vacío. Buscar ENV-9999 devuelve null sin excepción.",
                "NULL|0", () =>
                {
                    using ArbolBinarioBusquedaPaquetes abb = new ArbolBinarioBusquedaPaquetes();
                    PaqueteEnvio? encontrado = abb.Buscar("ENV-9999", out long comparaciones);
                    return $"{encontrado?.NumeroGuia ?? "NULL"}|{comparaciones}";
                });

            Verificar("ABB-03", "Entrada: insertar ENV-1001 dos veces. La segunda debe lanzar ArgumentException y Cantidad queda en 1.",
                "EXCEPCIÓN ArgumentException", () =>
                {
                    using ArbolBinarioBusquedaPaquetes abb = new ArbolBinarioBusquedaPaquetes();
                    abb.Insertar(Paquete("ENV-1001", NivelUrgencia.Express));
                    abb.Insertar(Paquete("ENV-1001", NivelUrgencia.Estandar));
                    return "sin excepción";
                });

            Verificar("ABB-04", "Entrada: D, B, F, A, C. RecorridoInOrden entrega las guías ordenadas ascendentemente.",
                "A B C D F", () =>
                {
                    using ArbolBinarioBusquedaPaquetes abb = new ArbolBinarioBusquedaPaquetes();
                    string[] entrada = { "D", "B", "F", "A", "C" };
                    foreach (string g in entrada)
                        abb.Insertar(Paquete(g, NivelUrgencia.Estandar));

                    PaqueteEnvio[] ordenados = abb.RecorridoInOrden();
                    string[] guias = new string[ordenados.Length];
                    for (int i = 0; i < ordenados.Length; i++)
                        guias[i] = ordenados[i].NumeroGuia;
                    return string.Join(" ", guias);
                });

            Verificar("ABB-05", "Entrada: eliminar hoja, nodo con 1 hijo y raíz con 2 hijos. Conserva orden y restantes.",
                "True|True|True|B E F|3", () =>
                {
                    using ArbolBinarioBusquedaPaquetes abb = new ArbolBinarioBusquedaPaquetes();
                    string[] entrada = { "D", "B", "F", "A", "E", "G" };
                    foreach (string g in entrada)
                        abb.Insertar(Paquete(g, NivelUrgencia.Estandar));

                    bool delA = abb.Eliminar("A");
                    bool delG = abb.Eliminar("G");
                    bool delD = abb.Eliminar("D");

                    PaqueteEnvio[] restantes = abb.RecorridoInOrden();
                    string[] guias = new string[restantes.Length];
                    for (int i = 0; i < restantes.Length; i++)
                        guias[i] = restantes[i].NumeroGuia;

                    return $"{delA}|{delG}|{delD}|{string.Join(" ", guias)}|{abb.Cantidad}";
                });

            Verificar("ABB-06", "Estrés: 10,000 guías insertadas en orden ascendente (verifica balance AVL O(log n)).",
                "10000|10000|True|True", () =>
                {
                    const int total = 10000;
                    using ArbolBinarioBusquedaPaquetes abb = new ArbolBinarioBusquedaPaquetes();
                    for (int i = 0; i < total; i++)
                        abb.Insertar(Paquete(GuiaIndice(i), UrgenciaDe(i)));

                    int encontrados = 0;
                    long maxComparaciones = 0;
                    for (int i = 0; i < total; i++)
                    {
                        if (abb.Buscar(GuiaIndice(i), out long comp) is not null)
                            encontrados++;
                        if (comp > maxComparaciones)
                            maxComparaciones = comp;
                    }

                    bool alturaLog = abb.Altura <= 20;
                    bool compLog = maxComparaciones <= 20;
                    return $"{abb.Cantidad}|{encontrados}|{alturaLog}|{compLog}";
                });

            Verificar("ABB-07", "Entrada: árbol con datos, Limpiar, Dispose. Operaciones tras Dispose lanzan ObjectDisposedException.",
                "0|EXCEPCIÓN ObjectDisposedException", () =>
                {
                    ArbolBinarioBusquedaPaquetes abb = new ArbolBinarioBusquedaPaquetes();
                    abb.Insertar(Paquete("ENV-1", NivelUrgencia.Estandar));
                    abb.Limpiar();
                    int trasLimpiar = abb.Cantidad;
                    abb.Dispose();
                    try
                    {
                        abb.Insertar(Paquete("ENV-2", NivelUrgencia.Estandar));
                        return $"{trasLimpiar}|sin excepción";
                    }
                    catch (ObjectDisposedException ex)
                    {
                        return $"{trasLimpiar}|EXCEPCIÓN {ex.GetType().Name}";
                    }
                });
        }

        // ---------- Reconstructor de ruta ----------

        private static void PruebasReconstructor()
        {
            Console.WriteLine();
            Console.WriteLine("--- Reconstructor recursivo de ruta ---");

            // Red del reporte: ALM-01 (0), ACO-01 (1), ACO-03 (2), DOM-02 (3), DOM-ISL (4, aislado).
            string[] etiquetas = { "ALM-01", "ACO-01", "ACO-03", "DOM-02", "DOM-ISL" };
            int[] predecesores = { -1, 0, 0, 2, -1 };

            Verificar("REC-01", "Entrada: origen ALM-01, destino DOM-02, predecesores de Dijkstra del reporte.",
                "ALM-01 -> ACO-03 -> DOM-02", () =>
                {
                    ReconstructorRutaRecursiva rec = new ReconstructorRutaRecursiva();
                    return Unir(rec.ReconstruirCamino(0, 3, predecesores, etiquetas));
                });

            Verificar("REC-02", "Entrada: origen y destino iguales (ALM-01). La ruta es el propio nodo.",
                "ALM-01", () =>
                {
                    ReconstructorRutaRecursiva rec = new ReconstructorRutaRecursiva();
                    return Unir(rec.ReconstruirCamino(0, 0, predecesores, etiquetas));
                });

            Verificar("REC-03", "Entrada: destino DOM-ISL sin predecesor (grafo no conexo). La ruta debe ser vacía (RF-17).",
                "VACÍA", () =>
                {
                    ReconstructorRutaRecursiva rec = new ReconstructorRutaRecursiva();
                    return Unir(rec.ReconstruirCamino(0, 4, predecesores, etiquetas));
                });

            Verificar("REC-04", "Entrada: índice de origen 5 (fuera de rango). Debe lanzar ArgumentOutOfRangeException.",
                "EXCEPCIÓN ArgumentOutOfRangeException", () =>
                {
                    ReconstructorRutaRecursiva rec = new ReconstructorRutaRecursiva();
                    return Unir(rec.ReconstruirCamino(5, 3, predecesores, etiquetas));
                });

            Verificar("REC-05", "Entrada: predecesores con ciclo (1→2→1). Debe lanzar InvalidOperationException.",
                "EXCEPCIÓN InvalidOperationException", () =>
                {
                    ReconstructorRutaRecursiva rec = new ReconstructorRutaRecursiva();
                    string[] ciclo = { "A", "B", "C" };
                    int[] predCiclo = { -1, 2, 1 };
                    return Unir(rec.ReconstruirCamino(0, 1, predCiclo, ciclo));
                });

            Verificar("REC-06", "Entrada: ruta de un salto (A → B). Resultado con dos nodos.",
                "A -> B", () =>
                {
                    ReconstructorRutaRecursiva rec = new ReconstructorRutaRecursiva();
                    string[] dos = { "A", "B" };
                    int[] predDos = { -1, 0 };
                    return Unir(rec.ReconstruirCamino(0, 1, predDos, dos));
                });
        }

        // ---------- Pedido, cliente y transiciones (RF-15) ----------

        private static void PruebasPedidos()
        {
            Console.WriteLine();
            Console.WriteLine("--- Pedido, cliente y transiciones de estado ---");

            Cliente cliente = new Cliente("CLI-01", "Cliente de prueba", 44100);

            Verificar("PED-01", "Entrada: pedido nuevo. Estado inicial.",
                "Registrado", () =>
                {
                    using Pedido pedido = new Pedido("PED-1", cliente);
                    return pedido.Estado.ToString();
                });

            Verificar("PED-02", "Entrada: Registrado → EnCola (transición válida).",
                "EnCola", () =>
                {
                    using Pedido pedido = new Pedido("PED-1", cliente);
                    pedido.CambiarEstado(EstadoPedido.EnCola);
                    return pedido.Estado.ToString();
                });

            Verificar("PED-03", "Entrada: Registrado → Entregado (salta estados). Debe rechazarse.",
                "EXCEPCIÓN InvalidOperationException", () =>
                {
                    using Pedido pedido = new Pedido("PED-1", cliente);
                    pedido.CambiarEstado(EstadoPedido.Entregado);
                    return "sin excepción";
                });

            Verificar("PED-04", "Entrada: pedido Entregado → Cancelado (estado final). Debe rechazarse.",
                "EXCEPCIÓN InvalidOperationException", () =>
                {
                    using Pedido pedido = new Pedido("PED-1", cliente);
                    IrA(pedido, EstadoPedido.EnCola, EstadoPedido.Asignado, EstadoPedido.EnRuta, EstadoPedido.Entregado);
                    pedido.CambiarEstado(EstadoPedido.Cancelado);
                    return "sin excepción";
                });

            Verificar("PED-05", "Entrada: secuencia completa EnCola → Asignado → EnRuta → Entregado.",
                "Entregado", () =>
                {
                    using Pedido pedido = new Pedido("PED-1", cliente);
                    IrA(pedido, EstadoPedido.EnCola, EstadoPedido.Asignado, EstadoPedido.EnRuta, EstadoPedido.Entregado);
                    return pedido.Estado.ToString();
                });

            Verificar("PED-06", "Entrada: cancelar un pedido en EnRuta (cancelación válida desde cualquier estado no final).",
                "Cancelado", () =>
                {
                    using Pedido pedido = new Pedido("PED-1", cliente);
                    IrA(pedido, EstadoPedido.EnCola, EstadoPedido.Asignado, EstadoPedido.EnRuta, EstadoPedido.Cancelado);
                    return pedido.Estado.ToString();
                });

            Verificar("PED-07", "Entrada: revertir un pedido Entregado. Debe rechazarse.",
                "EXCEPCIÓN InvalidOperationException", () =>
                {
                    using Pedido pedido = new Pedido("PED-1", cliente);
                    IrA(pedido, EstadoPedido.EnCola, EstadoPedido.Asignado, EstadoPedido.EnRuta, EstadoPedido.Entregado);
                    pedido.RevertirEstado(EstadoPedido.EnRuta);
                    return "sin excepción";
                });

            Verificar("PED-08", "Entrada: EnCola revertido a Registrado.",
                "Registrado", () =>
                {
                    using Pedido pedido = new Pedido("PED-1", cliente);
                    IrA(pedido, EstadoPedido.EnCola);
                    pedido.RevertirEstado(EstadoPedido.Registrado);
                    return pedido.Estado.ToString();
                });

            Verificar("PED-09", "Entrada: 50 paquetes agregados al pedido (crecimiento del arreglo dinámico).",
                "50", () =>
                {
                    using Pedido pedido = new Pedido("PED-1", cliente, 2);
                    for (int i = 0; i < 50; i++)
                        pedido.AgregarPaquete(Paquete(GuiaIndice(i), NivelUrgencia.Estandar));
                    return pedido.CantidadPaquetes.ToString();
                });

            Verificar("PED-10", "Entrada: cliente con código postal 0. Debe rechazarse.",
                "EXCEPCIÓN ArgumentOutOfRangeException", () =>
                {
                    new Cliente("CLI-02", "Cliente inválido", 0);
                    return "sin excepción";
                });

            Verificar("PED-11", "Entrada: cliente sin identificador. Debe rechazarse.",
                "EXCEPCIÓN ArgumentException", () =>
                {
                    new Cliente("  ", "Cliente inválido", 44100);
                    return "sin excepción";
                });
        }

        // ---------- Buffer de recepción (arreglo circular) ----------

        private static void PruebasBuffer()
        {
            Console.WriteLine();
            Console.WriteLine("--- Buffer de recepción circular ---");

            Verificar("BUF-01", "Entrada: capacidad 3, se intentan 4 recepciones. El cuarto debe rechazarse.",
                "True|True|True|False", () =>
                {
                    using BufferRecepcionCircular buffer = new BufferRecepcionCircular(3);
                    bool r1 = buffer.Recibir(Paquete("A", NivelUrgencia.Estandar));
                    bool r2 = buffer.Recibir(Paquete("B", NivelUrgencia.Estandar));
                    bool r3 = buffer.Recibir(Paquete("C", NivelUrgencia.Estandar));
                    bool r4 = buffer.Recibir(Paquete("D", NivelUrgencia.Estandar));
                    return $"{r1}|{r2}|{r3}|{r4}";
                });

            Verificar("BUF-02", "Entrada: A y B recibidos. Extracción en orden de llegada (FIFO).",
                "A|B", () =>
                {
                    using BufferRecepcionCircular buffer = new BufferRecepcionCircular(3);
                    buffer.Recibir(Paquete("A", NivelUrgencia.Estandar));
                    buffer.Recibir(Paquete("B", NivelUrgencia.Estandar));
                    string primero = buffer.Extraer().NumeroGuia;
                    string segundo = buffer.Extraer().NumeroGuia;
                    return $"{primero}|{segundo}";
                });

            Verificar("BUF-03", "Entrada: capacidad 2. Recibir A, B; extraer A; recibir C. La posición se reutiliza (wrap-around).",
                "B|C", () =>
                {
                    using BufferRecepcionCircular buffer = new BufferRecepcionCircular(2);
                    buffer.Recibir(Paquete("A", NivelUrgencia.Estandar));
                    buffer.Recibir(Paquete("B", NivelUrgencia.Estandar));
                    buffer.Extraer();
                    buffer.Recibir(Paquete("C", NivelUrgencia.Estandar));
                    string primero = buffer.Extraer().NumeroGuia;
                    string segundo = buffer.Extraer().NumeroGuia;
                    return $"{primero}|{segundo}";
                });

            Verificar("BUF-04", "Entrada: buffer vacío. Extraer debe lanzar excepción controlada.",
                "EXCEPCIÓN InvalidOperationException", () =>
                {
                    using BufferRecepcionCircular buffer = new BufferRecepcionCircular(2);
                    buffer.Extraer();
                    return "sin excepción";
                });

            Verificar("BUF-05", "Entrada: capacidad 0. Debe rechazarse.",
                "EXCEPCIÓN ArgumentOutOfRangeException", () =>
                {
                    using BufferRecepcionCircular buffer = new BufferRecepcionCircular(0);
                    return "sin excepción";
                });

            Verificar("BUF-06", "Entrada: paquete nulo. Recibir debe lanzar ArgumentNullException.",
                "EXCEPCIÓN ArgumentNullException", () =>
                {
                    using BufferRecepcionCircular buffer = new BufferRecepcionCircular(2);
                    buffer.Recibir(null!);
                    return "sin excepción";
                });

            Verificar("BUF-07", "Entrada: buffer con 2 paquetes y Dispose. La cantidad queda en 0.",
                "0", () =>
                {
                    BufferRecepcionCircular buffer = new BufferRecepcionCircular(4);
                    buffer.Recibir(Paquete("A", NivelUrgencia.Estandar));
                    buffer.Recibir(Paquete("B", NivelUrgencia.Estandar));
                    buffer.Dispose();
                    return buffer.Cantidad.ToString();
                });

            Verificar("BUF-08", "Entrada: buffer circular con wrap-around. ObtenerElementos devuelve FIFO sin extraer y Limpiar vacía.",
                "B C|2|0", () =>
                {
                    using BufferRecepcionCircular buffer = new BufferRecepcionCircular(2);
                    buffer.Recibir(Paquete("A", NivelUrgencia.Estandar));
                    buffer.Recibir(Paquete("B", NivelUrgencia.Estandar));
                    buffer.Extraer();
                    buffer.Recibir(Paquete("C", NivelUrgencia.Estandar));

                    PaqueteEnvio[] vista = buffer.ObtenerElementos();
                    string[] guias = { vista[0].NumeroGuia, vista[1].NumeroGuia };
                    int cantAntes = buffer.Cantidad;
                    buffer.Limpiar();
                    return $"{string.Join(" ", guias)}|{cantAntes}|{buffer.Cantidad}";
                });
        }

        // ---------- Inventario de almacén (RF-19 a RF-22) ----------

        private static void PruebasAlmacen()
        {
            Console.WriteLine();
            Console.WriteLine("--- Inventario de almacén (RF-19 a RF-22) ---");

            Verificar("ALM-01", "Entrada: almacén 2x2x2. Recibir 2 paquetes asigna A-01-1 y A-01-2.",
                "A-01-1|A-01-2|2|6", () =>
                {
                    using InventarioAlmacen almacen = new InventarioAlmacen(2, 2, 2);
                    UbicacionAlmacen u1 = almacen.Recibir(Paquete("G1", NivelUrgencia.Estandar));
                    UbicacionAlmacen u2 = almacen.Recibir(Paquete("G2", NivelUrgencia.Express));
                    return $"{u1}|{u2}|{almacen.Ocupadas}|{almacen.Libres}";
                });

            Verificar("ALM-02", "Entrada: almacén 1x1x1 lleno. Recibir segundo paquete lanza InvalidOperationException.",
                "EXCEPCIÓN InvalidOperationException", () =>
                {
                    using InventarioAlmacen almacen = new InventarioAlmacen(1, 1, 1);
                    almacen.Recibir(Paquete("G1", NivelUrgencia.Estandar));
                    almacen.Recibir(Paquete("G2", NivelUrgencia.Estandar));
                    return "sin excepción";
                });

            Verificar("ALM-03", "Entrada: consultar ubicación por guía y contenido O(1) por ubicación.",
                "A-01-1|G1|Libre", () =>
                {
                    using InventarioAlmacen almacen = new InventarioAlmacen(2, 2, 2);
                    UbicacionAlmacen u1 = almacen.Recibir(Paquete("G1", NivelUrgencia.Estandar));
                    UbicacionAlmacen? hallada = almacen.ObtenerUbicacion("G1");
                    string contenidoOcupado = almacen.ContenidoDe(u1);
                    string contenidoLibre = almacen.ContenidoDe(new UbicacionAlmacen('A', 1, 2));
                    return $"{hallada}|{contenidoOcupado}|{contenidoLibre}";
                });

            Verificar("ALM-04", "Entrada: parseo de UbicacionAlmacen ('a-02-3') y rechazo de formato inválido.",
                "A-02-3|EXCEPCIÓN ArgumentException", () =>
                {
                    UbicacionAlmacen u = UbicacionAlmacen.Parsear(" a-02-3 ");
                    try
                    {
                        UbicacionAlmacen.Parsear("INVALIDA");
                        return $"{u}|sin excepción";
                    }
                    catch (ArgumentException ex)
                    {
                        return $"{u}|EXCEPCIÓN {ex.GetType().Name}";
                    }
                });

            Verificar("ALM-05", "Entrada: salida de almacén con pila de auditoría libera posición y registra evento.",
                "True|Libre|1|Asignado", () =>
                {
                    using InventarioAlmacen almacen = new InventarioAlmacen(1, 1, 2);
                    using PilaAuditoria pila = new PilaAuditoria();
                    UbicacionAlmacen u1 = almacen.Recibir(Paquete("G1", NivelUrgencia.Express));
                    bool salio = almacen.RegistrarSalida("G1", pila);
                    string contenido = almacen.ContenidoDe(u1);
                    return $"{salio}|{contenido}|{pila.Cantidad}|{pila.VerCima().EstadoNuevo}";
                });

            Verificar("ALM-06", "Entrada: paquetes con antigüedad de 120 min y 10 min; umbral de 60 min (RF-22).",
                "G-VIEJO", () =>
                {
                    using InventarioAlmacen almacen = new InventarioAlmacen(1, 2, 2);
                    DateTime ahora = new DateTime(2026, 12, 7, 12, 0, 0, DateTimeKind.Utc);
                    almacen.Recibir(Paquete("G-VIEJO", NivelUrgencia.Estandar), ahora.AddMinutes(-120));
                    almacen.Recibir(Paquete("G-NUEVO", NivelUrgencia.Express), ahora.AddMinutes(-10));
                    string[] vencidos = almacen.PaquetesConAntiguedadMayorA(TimeSpan.FromMinutes(60), ahora);
                    return string.Join(",", vencidos);
                });

            Verificar("ALM-07", "Entrada: Dispose sobre almacén. Ocupadas queda en 0 y operaciones posteriores lanzan ObjectDisposedException.",
                "0|EXCEPCIÓN ObjectDisposedException", () =>
                {
                    InventarioAlmacen almacen = new InventarioAlmacen(1, 1, 2);
                    almacen.Recibir(Paquete("G1", NivelUrgencia.Estandar));
                    almacen.Dispose();
                    int ocupadas = almacen.Ocupadas;
                    try
                    {
                        almacen.Recibir(Paquete("G2", NivelUrgencia.Estandar));
                        return $"{ocupadas}|sin excepción";
                    }
                    catch (ObjectDisposedException ex)
                    {
                        return $"{ocupadas}|EXCEPCIÓN {ex.GetType().Name}";
                    }
                });
        }

        // ---------- Pruebas de integración entre módulos ----------

        private static void PruebasIntegracion()
        {
            Console.WriteLine();
            Console.WriteLine("--- Integración entre módulos ---");

            Verificar("INT-01",
                "Entrada: ENV-1001 Estándar, ENV-1002 Express, ENV-1003 Prioritario. Flujo: indexar (Hash y ABB), crear pedidos, encolar, " +
                "desencolar el más urgente, registrar en auditoría, revertir y consultar índices.",
                "ENV-1002|EnCola|True|True", () =>
                {
                    Cliente cliente = new Cliente("CLI-01", "Cliente de prueba", 44100);
                    using TablaHashPaquetes hash = new TablaHashPaquetes();
                    using ArbolBinarioBusquedaPaquetes abb = new ArbolBinarioBusquedaPaquetes();
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    using PilaAuditoria pila = new PilaAuditoria();
                    using ArregloDinamico<Pedido> pedidos = new ArregloDinamico<Pedido>(4);

                    PaqueteEnvio[] lote =
                    {
                        Paquete("ENV-1001", NivelUrgencia.Estandar),
                        Paquete("ENV-1002", NivelUrgencia.Express),
                        Paquete("ENV-1003", NivelUrgencia.Prioritario)
                    };

                    foreach (PaqueteEnvio p in lote)
                    {
                        hash.Insertar(p);
                        abb.Insertar(p);
                        Pedido pedido = new Pedido("P-" + p.NumeroGuia, cliente);
                        pedido.CambiarEstado(EstadoPedido.EnCola);
                        pila.Registrar(Registro(p.NumeroGuia, EstadoPedido.Registrado, EstadoPedido.EnCola));
                        cola.Encolar(p);
                        pedidos.Agregar(pedido);
                    }

                    PaqueteEnvio extraido = cola.Desencolar();
                    Pedido pedidoExtraido = pedidos[0];
                    for (int i = 0; i < pedidos.Cantidad; i++)
                    {
                        if (pedidos[i].IdPedido == "P-" + extraido.NumeroGuia)
                        {
                            pedidoExtraido = pedidos[i];
                            break;
                        }
                    }

                    pedidoExtraido.CambiarEstado(EstadoPedido.Asignado);
                    pila.Registrar(Registro(extraido.NumeroGuia, EstadoPedido.EnCola, EstadoPedido.Asignado));

                    RegistroAuditoria ultimo = pila.Deshacer();
                    pedidoExtraido.RevertirEstado(ultimo.EstadoAnterior);

                    bool encontradoHash = hash.Buscar(extraido.NumeroGuia, out _) is not null;
                    bool encontradoAbb = abb.Buscar(extraido.NumeroGuia, out _) is not null;

                    string resultado = $"{extraido.NumeroGuia}|{pedidoExtraido.Estado}|{encontradoHash}|{encontradoAbb}";

                    for (int i = 0; i < pedidos.Cantidad; i++)
                        pedidos[i].Dispose();

                    return resultado;
                });

            Verificar("INT-02",
                "Entrada: buffer de capacidad 2 con E1 Estándar, X1 Express y P1 Prioritario. P1 se rechaza por buffer lleno; " +
                "luego el buffer se vacía en la cola de prioridad.",
                "True|X1 E1", () =>
                {
                    using BufferRecepcionCircular buffer = new BufferRecepcionCircular(2);
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();

                    buffer.Recibir(Paquete("E1", NivelUrgencia.Estandar));
                    buffer.Recibir(Paquete("X1", NivelUrgencia.Express));
                    bool rechazado = !buffer.Recibir(Paquete("P1", NivelUrgencia.Prioritario));

                    while (!buffer.EstaVacio)
                        cola.Encolar(buffer.Extraer());

                    string orden = Vaciar(cola);
                    return $"{rechazado}|{orden}";
                });

            Verificar("INT-03",
                "Flujo completo Integrante B: Buffer -> Almacén -> ABB -> Cola -> Salida con Auditoría -> Reversión.",
                "A-01-1|X1|0|EnCola", () =>
                {
                    Cliente cliente = new Cliente("CLI-02", "Cliente Flujo", 44100);
                    using BufferRecepcionCircular buffer = new BufferRecepcionCircular(2);
                    using InventarioAlmacen almacen = new InventarioAlmacen(1, 2, 2);
                    using ArbolBinarioBusquedaPaquetes abb = new ArbolBinarioBusquedaPaquetes();
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    using PilaAuditoria pila = new PilaAuditoria();
                    using Pedido pedido = new Pedido("PED-X1", cliente);

                    buffer.Recibir(Paquete("X1", NivelUrgencia.Express));
                    PaqueteEnvio recibido = buffer.Extraer();
                    UbicacionAlmacen ubicacion = almacen.Recibir(recibido);
                    abb.Insertar(recibido);
                    pedido.AgregarPaquete(recibido);
                    pedido.CambiarEstado(EstadoPedido.EnCola);
                    cola.Encolar(recibido);

                    PaqueteEnvio despachado = cola.Desencolar();
                    almacen.RegistrarSalida(despachado.NumeroGuia, pila);
                    pedido.CambiarEstado(EstadoPedido.Asignado);

                    RegistroAuditoria evento = pila.Deshacer();
                    pedido.RevertirEstado(evento.EstadoAnterior);

                    return $"{ubicacion}|{abb.Buscar("X1", out _)?.NumeroGuia}|{almacen.Ocupadas}|{pedido.Estado}";
                });
        }

        private static void PruebasGrafo()
        {
            Console.WriteLine();
            Console.WriteLine("--- Grafo ponderado logístico ---");

            Verificar("GRA-01", "Rechazo de lazo y peso negativo o cero en arista vial.",
                "EXCEPCIÓN ArgumentException|EXCEPCIÓN ArgumentOutOfRangeException", () =>
                {
                    using GrafoPonderadoLogistico grafo = new GrafoPonderadoLogistico();
                    grafo.AgregarNodo(new NodoDistribucion("A", "Nodo A", TipoNodoLogistico.AlmacenCentral, 11000, 0.1f, 0.1f));
                    grafo.AgregarNodo(new NodoDistribucion("B", "Nodo B", TipoNodoLogistico.CentroAcopio, 20000, 0.5f, 0.5f));

                    string resLazo = "sin excepción";
                    try
                    {
                        grafo.AgregarArista(new AristaVial("A", "A", 10, 10, 0), true);
                    }
                    catch (Exception ex)
                    {
                        resLazo = "EXCEPCIÓN " + ex.GetType().Name;
                    }

                    string resPeso = "sin excepción";
                    try
                    {
                        grafo.AgregarArista(new AristaVial("A", "B", -5, 10, 0), true);
                    }
                    catch (Exception ex)
                    {
                        resPeso = "EXCEPCIÓN " + ex.GetType().Name;
                    }

                    return $"{resLazo}|{resPeso}";
                });

            Verificar("GRA-02", "EliminarNodo purga aristas incidentes y Dispose bloquea operaciones posteriores.",
                "True|1|0|EXCEPCIÓN ObjectDisposedException", () =>
                {
                    GrafoPonderadoLogistico grafo = new GrafoPonderadoLogistico();
                    grafo.AgregarNodo(new NodoDistribucion("A", "Nodo A", TipoNodoLogistico.AlmacenCentral, 11000, 0.1f, 0.1f));
                    grafo.AgregarNodo(new NodoDistribucion("B", "Nodo B", TipoNodoLogistico.DomicilioEntrega, 44100, 0.5f, 0.5f));
                    grafo.AgregarArista(new AristaVial("A", "B", 100, 60, 10), true);
                    bool eliminado = grafo.EliminarNodo("B");
                    int nodos = grafo.CantidadNodos;
                    int aristas = grafo.CantidadAristas;
                    grafo.Dispose();

                    try
                    {
                        grafo.ObtenerTodosLosNodos();
                        return $"{eliminado}|{nodos}|{aristas}|sin excepción";
                    }
                    catch (ObjectDisposedException ex)
                    {
                        return $"{eliminado}|{nodos}|{aristas}|EXCEPCIÓN {ex.GetType().Name}";
                    }
                });
        }

        private static void PruebasDijkstra()
        {
            Console.WriteLine();
            Console.WriteLine("--- Motor Dijkstra ---");

            Verificar("DIJ-01", "Ruta óptima ALM-01 -> DOM-02 sobre red base (7 nodos, 11 aristas).",
                "True|560.0|ALM-01 -> ACO-03 -> DOM-02", () =>
                {
                    using GrafoPonderadoLogistico grafo = new GrafoPonderadoLogistico();
                    new ProveedorEscenarioLogistico().CargarRedInicial(grafo);
                    ResultadoDijkstra res = new MotorDijkstra().CalcularRutaOptima(grafo, "ALM-01", "DOM-02", new ReconstructorRutaRecursiva());
                    return $"{res.EsAlcanzable}|{res.DistanciaTotalKm.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)}|{res.ObtenerRutaFormateada()}";
                });

            Verificar("DIJ-02", "Grafo no conexo con nodo aislado DOM-ISL retorna destino inalcanzable.",
                "False|True", () =>
                {
                    using GrafoPonderadoLogistico grafo = new GrafoPonderadoLogistico();
                    new ProveedorEscenarioLogistico().CargarRedInicial(grafo);
                    grafo.AgregarNodo(new NodoDistribucion("DOM-ISL", "Zona Aislada", TipoNodoLogistico.DomicilioEntrega, 23000, 0.2f, 0.8f));
                    ResultadoDijkstra res = new MotorDijkstra().CalcularRutaOptima(grafo, "ALM-01", "DOM-ISL", new ReconstructorRutaRecursiva());
                    return $"{res.EsAlcanzable}|{double.IsPositiveInfinity(res.DistanciaTotalKm)}";
                });

            Verificar("DIJ-03", "Grafo vacío lanza InvalidOperationException y nodo inexistente KeyNotFoundException.",
                "EXCEPCIÓN InvalidOperationException|EXCEPCIÓN KeyNotFoundException", () =>
                {
                    MotorDijkstra motor = new MotorDijkstra();
                    string resVacio = "sin excepción";
                    using (GrafoPonderadoLogistico vacio = new GrafoPonderadoLogistico())
                    {
                        try
                        {
                            motor.CalcularRutaOptima(vacio, "A", "B");
                        }
                        catch (Exception ex)
                        {
                            resVacio = "EXCEPCIÓN " + ex.GetType().Name;
                        }
                    }

                    string resInexistente = "sin excepción";
                    using (GrafoPonderadoLogistico grafo = new GrafoPonderadoLogistico())
                    {
                        grafo.AgregarNodo(new NodoDistribucion("A", "Nodo A", TipoNodoLogistico.AlmacenCentral, 11000, 0.1f, 0.1f));
                        try
                        {
                            motor.CalcularRutaOptima(grafo, "A", "NO-EXISTE");
                        }
                        catch (Exception ex)
                        {
                            resInexistente = "EXCEPCIÓN " + ex.GetType().Name;
                        }
                    }

                    return $"{resVacio}|{resInexistente}";
                });
        }

        private static void PruebasAsignacion()
        {
            Console.WriteLine();
            Console.WriteLine("--- Asignación de carga vehicular ---");

            Verificar("ASI-01", "Paquete excedente de peso/volumen es rechazado sin corromper la carga previa.",
                "True|False|PENDIENTE|1|80.0", () =>
                {
                    using GestorFlotaVehicular flota = new GestorFlotaVehicular();
                    flota.RegistrarVehiculo(new VehiculoFlota("V1", "Van", "ABC-123", 100.0, 2.0, "ALM-01"));
                    AsignadorCargaVehicular asignador = new AsignadorCargaVehicular(flota);
                    ResultadoAsignacion r1 = asignador.AsignarPaqueteIndividual(new PaqueteEnvio("P-OK", 80.0, 1.5, 44100, NivelUrgencia.Express, "DOM-01"));
                    ResultadoAsignacion r2 = asignador.AsignarPaqueteIndividual(new PaqueteEnvio("P-EX", 30.0, 0.5, 44100, NivelUrgencia.Estandar, "DOM-01"));
                    VehiculoFlota? v1 = flota.BuscarPorId("V1");
                    return $"{r1.Asignado}|{r2.Asignado}|{r2.IdVehiculoAsignado}|{v1?.CantidadPaquetes}|{v1?.PesoActualKg.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)}";
                });

            Verificar("ASI-02", "Flota vacía rechaza paquete con SIN-VEHICULO sin registrar evento en auditoría.",
                "False|SIN-VEHICULO|True", () =>
                {
                    using GestorFlotaVehicular flota = new GestorFlotaVehicular();
                    using PilaAuditoria pila = new PilaAuditoria();
                    AsignadorCargaVehicular asignador = new AsignadorCargaVehicular(flota);
                    ResultadoAsignacion res = asignador.AsignarPaqueteIndividual(new PaqueteEnvio("P-1", 10.0, 0.5, 11000, NivelUrgencia.Express, "DOM-01"), pila);
                    return $"{res.Asignado}|{res.IdVehiculoAsignado}|{pila.EstaVacia}";
                });
        }

        private static void PruebasQuickSort()
        {
            Console.WriteLine();
            Console.WriteLine("--- Ordenamiento QuickSort ---");

            Verificar("QKS-01", "QuickSort sobre arreglo vacío (0 elementos).",
                "True|0", () =>
                {
                    OrdenadorQuickSort ordenador = new OrdenadorQuickSort();
                    PaqueteEnvio[] vacio = Array.Empty<PaqueteEnvio>();
                    ordenador.Ordenar(vacio, CriterioOrdenamiento.PesoKg, out long comp, out _);
                    return $"{ordenador.EstaOrdenado(vacio, CriterioOrdenamiento.PesoKg)}|{comp}";
                });

            Verificar("QKS-02", "QuickSort sobre arreglo de 1 elemento.",
                "True|0", () =>
                {
                    OrdenadorQuickSort ordenador = new OrdenadorQuickSort();
                    PaqueteEnvio[] uno = { Paquete("U-1", NivelUrgencia.Express) };
                    ordenador.Ordenar(uno, CriterioOrdenamiento.PesoKg, out long comp, out _);
                    return $"{ordenador.EstaOrdenado(uno, CriterioOrdenamiento.PesoKg)}|{comp}";
                });

            Verificar("QKS-03", "QuickSort sobre 500 elementos en orden inverso por PesoKg y CodigoPostal.",
                "True|1.0|500.0|True", () =>
                {
                    OrdenadorQuickSort ordenador = new OrdenadorQuickSort();
                    PaqueteEnvio[] inverso = new PaqueteEnvio[500];
                    for (int i = 0; i < 500; i++)
                        inverso[i] = new PaqueteEnvio($"INV-{i:D3}", 500.0 - i, 0.5, 50000 - i, NivelUrgencia.Estandar, "DOM-01");
                    ordenador.Ordenar(inverso, CriterioOrdenamiento.PesoKg, out _, out _);
                    bool okPeso = ordenador.EstaOrdenado(inverso, CriterioOrdenamiento.PesoKg);
                    string minP = inverso[0].PesoKg.ToString("F1", System.Globalization.CultureInfo.InvariantCulture);
                    string maxP = inverso[499].PesoKg.ToString("F1", System.Globalization.CultureInfo.InvariantCulture);
                    ordenador.Ordenar(inverso, CriterioOrdenamiento.CodigoPostal, out _, out _);
                    bool okCp = ordenador.EstaOrdenado(inverso, CriterioOrdenamiento.CodigoPostal);
                    return $"{okPeso}|{minP}|{maxP}|{okCp}";
                });

            Verificar("QKS-04", "QuickSort sobre 500 elementos con 100% claves duplicadas (PesoKg, CodigoPostal y Urgencia).",
                "True|True|True", () =>
                {
                    OrdenadorQuickSort ordenador = new OrdenadorQuickSort();
                    PaqueteEnvio[] duplicados = new PaqueteEnvio[500];
                    for (int i = 0; i < 500; i++)
                        duplicados[i] = new PaqueteEnvio($"DUP-{i:D3}", 15.0, 0.4, 44100, NivelUrgencia.Prioritario, "DOM-01");
                    ordenador.Ordenar(duplicados, CriterioOrdenamiento.PesoKg, out _, out _);
                    bool okPeso = ordenador.EstaOrdenado(duplicados, CriterioOrdenamiento.PesoKg);
                    ordenador.Ordenar(duplicados, CriterioOrdenamiento.CodigoPostal, out _, out _);
                    bool okCp = ordenador.EstaOrdenado(duplicados, CriterioOrdenamiento.CodigoPostal);
                    ordenador.Ordenar(duplicados, CriterioOrdenamiento.Urgencia, out _, out _);
                    bool okUrg = ordenador.EstaOrdenado(duplicados, CriterioOrdenamiento.Urgencia);
                    return $"{okPeso}|{okCp}|{okUrg}";
                });
        }

        private static void PruebasVolumetriaYViajes()
        {
            Console.WriteLine();
            Console.WriteLine("--- Volumetría, restricciones máximas y planificación multi-viaje ---");

            Verificar("VOL-01", "Peso volumétrico (L*A*H/5000): cobra el mayor entre peso real y volumétrico.",
                "Peso Real|200.0|Volumetrico|300.0", () =>
                {
                    PaqueteEnvio pesado = new PaqueteEnvio("P-PES", 200.0, 60.0, 50.0, 50.0, 44100, NivelUrgencia.Estandar, "DOM-01");
                    PaqueteEnvio voluminoso = new PaqueteEnvio("P-VOL", 20.0, 150.0, 100.0, 100.0, 44100, NivelUrgencia.Estandar, "DOM-01");
                    return $"{pesado.BaseCobro}|{pesado.PesoFacturableKg.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)}|{voluminoso.BaseCobro}|{voluminoso.PesoFacturableKg.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)}";
                });

            Verificar("VOL-02", "Restricciones máximas de paquete rechazan peso > 1000 kg o lado > 240 cm.",
                "EXCEPCIÓN ArgumentOutOfRangeException|EXCEPCIÓN ArgumentOutOfRangeException", () =>
                {
                    string resPeso = "sin excepción";
                    try
                    {
                        _ = new PaqueteEnvio("P-MAX1", 1200.0, 80.0, 80.0, 80.0, 44100, NivelUrgencia.Estandar, "DOM-01");
                    }
                    catch (Exception ex)
                    {
                        resPeso = "EXCEPCIÓN " + ex.GetType().Name;
                    }

                    string resDim = "sin excepción";
                    try
                    {
                        _ = new PaqueteEnvio("P-MAX2", 50.0, 260.0, 80.0, 80.0, 44100, NivelUrgencia.Estandar, "DOM-01");
                    }
                    catch (Exception ex)
                    {
                        resDim = "EXCEPCIÓN " + ex.GetType().Name;
                    }

                    return $"{resPeso}|{resDim}";
                });

            Verificar("VOL-03", "Camión estándar 3t aplica 85% de volumen útil (15.3 m3) y limita exceso de volumen.",
                "3000.0|15.3|False", () =>
                {
                    using VehiculoFlota camion3t = VehiculoFlota.CrearDesdeEstandar("V-3T", "MX-300", TipoCamionEstandar.Camion3Toneladas, "ALM-01", 0.85);
                    camion3t.CargarPaquete(new PaqueteEnvio("C1", 100.0, 200.0, 200.0, 200.0, 44100, NivelUrgencia.Estandar, "DOM-01"));
                    bool cabeSegundo = camion3t.PuedeCargar(new PaqueteEnvio("C2", 100.0, 200.0, 200.0, 200.0, 44100, NivelUrgencia.Estandar, "DOM-01"));
                    return $"{camion3t.CapacidadPesoKg.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)}|{camion3t.CapacidadVolumenUtilM3.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)}|{cabeSegundo}";
                });

            Verificar("VOL-04", "PlanificadorViajesDespacho reparte lote en múltiples viajes sin exceder camión de 3t.",
                "2|5|0|True", () =>
                {
                    PaqueteEnvio[] lote =
                    {
                        new PaqueteEnvio("V1", 900.0, 120.0, 100.0, 100.0, 44100, NivelUrgencia.Express, "DOM-02"),
                        new PaqueteEnvio("V2", 900.0, 120.0, 100.0, 100.0, 44100, NivelUrgencia.Express, "DOM-02"),
                        new PaqueteEnvio("V3", 900.0, 120.0, 100.0, 100.0, 44100, NivelUrgencia.Prioritario, "DOM-02"),
                        new PaqueteEnvio("V4", 900.0, 120.0, 100.0, 100.0, 44100, NivelUrgencia.Prioritario, "DOM-02"),
                        new PaqueteEnvio("V5", 900.0, 120.0, 100.0, 100.0, 44100, NivelUrgencia.Estandar, "DOM-02")
                    };

                    PlanificadorViajesDespacho planificador = new PlanificadorViajesDespacho();
                    PlanViajesResultado plan = planificador.PlanificarLoteHomogeneo(lote, TipoCamionEstandar.Camion3Toneladas, "ALM-01 -> ACO-03 -> DOM-02", 0.85);
                    bool todosEnLimite = true;
                    for (int i = 0; i < plan.Viajes.Length; i++)
                    {
                        if (plan.Viajes[i].PesoRealTotalKg > 3000.0 || plan.Viajes[i].VolumenTotalM3 > 15.3)
                            todosEnLimite = false;
                    }

                    return $"{plan.Viajes.Length}|{plan.TotalPaquetesPlanificados}|{plan.TotalPaquetesExcedentes}|{todosEnLimite}";
                });

            Verificar("VOL-05", "Escalabilidad multi-viaje: 5,000 cajas sobre camiones homogéneos de 5 toneladas.",
                "5000|0|True", () =>
                {
                    BancoPruebasRendimiento banco = new BancoPruebasRendimiento(new OrdenadorQuickSort(), new BuscadorSecuencialYBinario());
                    PaqueteEnvio[] lote = banco.GenerarLoteAleatorio(5000, 2026);
                    PlanificadorViajesDespacho planificador = new PlanificadorViajesDespacho();
                    PlanViajesResultado plan = planificador.PlanificarLoteHomogeneo(lote, TipoCamionEstandar.Camion5Toneladas, "ALM-01 -> ACO-03 -> DOM-02", 0.85);
                    int sumaCajas = 0;
                    for (int i = 0; i < plan.Viajes.Length; i++)
                        sumaCajas += plan.Viajes[i].CantidadPaquetes;
                    return $"{sumaCajas}|{plan.TotalPaquetesExcedentes}|{plan.Viajes.Length > 10}";
                });
        }

        private static void PruebasConfiguracionDryYEstados()
        {
            Console.WriteLine();
            Console.WriteLine("--- Configuración JSON, DRY, Estados de Vehículo y Filtro por Ruta ---");

            Verificar("DRY-01", "Configuración cargada desde configuracion_logistica.json sin magic numbers.",
                "5000|3000|0.85", () =>
                {
                    string rutaCfg = Path.Combine(AppContext.BaseDirectory, "configuracion_logistica.json");
                    ConfiguracionLogistica cfg = ConfiguracionLogistica.CargarDesdeArchivo(rutaCfg);
                    EspecificacionCamion c3 = EspecificacionCamion.Obtener(TipoCamionEstandar.Camion3Toneladas);
                    return $"{cfg.FactorDivisorVolumetrico:F0}|{c3.CapacidadPesoKg:F0}|{cfg.FactorAprovechamientoVolumen.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)}";
                });

            Verificar("DRY-02", "Importación JSON con deduplicación parcial: inserta solo nuevos y omite repetidos e inválidos.",
                "2|2|1|4", () =>
                {
                    using GrafoPonderadoLogistico grafo = new GrafoPonderadoLogistico();
                    new ProveedorEscenarioLogistico().CargarRedInicial(grafo);
                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    using TablaHashPaquetes indice = new TablaHashPaquetes();

                    PaqueteEnvio p1 = new PaqueteEnvio("DUP-01", 50, 60, 50, 50, 44100, NivelUrgencia.Express, "DOM-02", "ALM-01");
                    PaqueteEnvio p2 = new PaqueteEnvio("DUP-02", 40, 60, 50, 50, 76000, NivelUrgencia.Estandar, "ACO-03", "ALM-01");
                    indice.Insertar(p1);
                    indice.Insertar(p2);
                    cola.Encolar(p1);
                    cola.Encolar(p2);

                    PaqueteImportacionDto[] entrada =
                    {
                        new PaqueteImportacionDto { NumeroGuia = "DUP-01", PesoKg = 50, LargoCm = 60, AnchoCm = 50, AltoCm = 50, CodigoPostalDestino = 44100, Urgencia = "Express", IdNodoOrigen = "ALM-01", IdNodoDestino = "DOM-02" },
                        new PaqueteImportacionDto { NumeroGuia = "DUP-02", PesoKg = 40, LargoCm = 60, AnchoCm = 50, AltoCm = 50, CodigoPostalDestino = 76000, Urgencia = "Estandar", IdNodoOrigen = "ALM-01", IdNodoDestino = "ACO-03" },
                        new PaqueteImportacionDto { NumeroGuia = "NEW-01", PesoKg = 80, LargoCm = 70, AnchoCm = 60, AltoCm = 50, CodigoPostalDestino = 44100, Urgencia = "Express", IdNodoOrigen = "ALM-01", IdNodoDestino = "DOM-02" },
                        new PaqueteImportacionDto { NumeroGuia = "NEW-02", PesoKg = 90, LargoCm = 80, AnchoCm = 60, AltoCm = 50, CodigoPostalDestino = 37000, Urgencia = "Prioritario", IdNodoOrigen = "ALM-01", IdNodoDestino = "DOM-01" },
                        new PaqueteImportacionDto { NumeroGuia = "BAD-01", PesoKg = 25, LargoCm = 50, AnchoCm = 50, AltoCm = 50, CodigoPostalDestino = 44100, Urgencia = "Estandar", IdNodoOrigen = "ALM-01", IdNodoDestino = "NO-EXISTE" }
                    };

                    string rutaTmp = Path.Combine(Path.GetTempPath(), $"test_import_{Guid.NewGuid():N}.json");
                    try
                    {
                        ServicioPersistenciaJson servicio = new ServicioPersistenciaJson();
                        servicio.ExportarJson(rutaTmp, entrada);
                        ResultadoImportacionPaquetes res = servicio.ImportarPaquetes(rutaTmp, cola, indice, grafo);
                        return $"{res.Importados}|{res.DuplicadosOmitidos}|{res.InvalidosOmitidos}|{cola.Cantidad}";
                    }
                    finally
                    {
                        if (File.Exists(rutaTmp)) File.Delete(rutaTmp);
                    }
                });

            Verificar("DRY-03", "ExportarJson<T> e ImportarJson<T> genéricos preservan datos sin duplicar lógica.",
                "2|ENV-A", () =>
                {
                    string rutaTmp = Path.Combine(Path.GetTempPath(), $"test_generic_{Guid.NewGuid():N}.json");
                    try
                    {
                        ServicioPersistenciaJson servicio = new ServicioPersistenciaJson();
                        string[] guias = { "ENV-A", "ENV-B" };
                        servicio.ExportarJson(rutaTmp, guias);
                        string[] leidas = servicio.ImportarJson<string[]>(rutaTmp);
                        return $"{leidas.Length}|{leidas[0]}";
                    }
                    finally
                    {
                        if (File.Exists(rutaTmp)) File.Delete(rutaTmp);
                    }
                });

            Verificar("DRY-04", "EstadoVehiculo: EnRuta y EnReparacion impiden nuevas cargas hasta volver a Disponible.",
                "EnRuta|False|Disponible|EnReparacion|False", () =>
                {
                    using VehiculoFlota v = VehiculoFlota.CrearDesdeEstandar("V-EST", "MX-901", TipoCamionEstandar.Camion3Toneladas, "ALM-01");
                    PaqueteEnvio p1 = Paquete("E-1", NivelUrgencia.Express);
                    v.CargarPaquete(p1);
                    v.EnviarARuta();
                    EstadoVehiculo estRuta = v.Estado;
                    bool cargaEnRuta = v.PuedeCargar(Paquete("E-2", NivelUrgencia.Estandar));
                    v.CompletarRutaYRegresar("ALM-01");
                    EstadoVehiculo estRegreso = v.Estado;
                    v.EstablecerEnReparacion(true);
                    EstadoVehiculo estRep = v.Estado;
                    bool cargaEnRep = v.PuedeCargar(Paquete("E-3", NivelUrgencia.Estandar));
                    return $"{estRuta}|{cargaEnRuta}|{estRegreso}|{estRep}|{cargaEnRep}";
                });

            Verificar("DRY-05", "Filtro por origen y paradas de ruta Dijkstra: despacha solo paquetes de la ruta y vehículos en ese origen.",
                "2|2|2|True", () =>
                {
                    using GrafoPonderadoLogistico grafo = new GrafoPonderadoLogistico();
                    ProveedorEscenarioLogistico prov = new ProveedorEscenarioLogistico();
                    prov.CargarRedInicial(grafo);
                    ResultadoDijkstra ruta = new MotorDijkstra().CalcularRutaOptima(grafo, "ALM-01", "DOM-02", new ReconstructorRutaRecursiva());

                    using GestorFlotaVehicular flota = new GestorFlotaVehicular();
                    VehiculoFlota vAlm = VehiculoFlota.CrearDesdeEstandar("V-ALM", "MX-1", TipoCamionEstandar.Camion3Toneladas, "ALM-01");
                    VehiculoFlota vAco = VehiculoFlota.CrearDesdeEstandar("V-ACO", "MX-2", TipoCamionEstandar.Camion5Toneladas, "ACO-03");
                    flota.RegistrarVehiculo(vAlm);
                    flota.RegistrarVehiculo(vAco);

                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(new PaqueteEnvio("R-PARADA", 100, 80, 60, 60, 76000, NivelUrgencia.Express, "ACO-03", "ALM-01"));
                    cola.Encolar(new PaqueteEnvio("R-FINAL", 120, 80, 60, 60, 44100, NivelUrgencia.Express, "DOM-02", "ALM-01"));
                    cola.Encolar(new PaqueteEnvio("OTRO-DEST", 90, 80, 60, 60, 91700, NivelUrgencia.Express, "DOM-03", "ALM-01"));
                    cola.Encolar(new PaqueteEnvio("OTRO-ORIG", 90, 80, 60, 60, 44100, NivelUrgencia.Express, "DOM-02", "ACO-03"));

                    AsignadorCargaVehicular asignador = new AsignadorCargaVehicular(flota);
                    ResultadoAsignacion[] res = asignador.ProcesarDespachoPorRuta(cola, ruta);
                    bool soloVehiculoOrigen = vAlm.CantidadPaquetes == 2 && vAco.CantidadPaquetes == 0;
                    return $"{res.Length}|{vAlm.CantidadPaquetes}|{cola.Cantidad}|{soloVehiculoOrigen}";
                });

            Verificar("DRY-06", "Cotización volumétrica única DRY coincide con la instancia PaqueteEnvio.",
                "True|True", () =>
                {
                    CotizacionVolumetrica cot = PaqueteEnvio.CalcularCotizacion(40.0, 180.0, 120.0, 100.0, NivelUrgencia.Express);
                    PaqueteEnvio p = new PaqueteEnvio("DRY-COT", 40.0, 180.0, 120.0, 100.0, 44100, NivelUrgencia.Express, "DOM-02");
                    return $"{Math.Abs(cot.PesoFacturableKg - p.PesoFacturableKg) < 0.001}|{Math.Abs(cot.CostoEnvioMxn - p.CostoEnvioMxn) < 0.01}";
                });
        }

        private static void PruebasMatrizYPrioridadReparto()
        {
            Console.WriteLine();
            Console.WriteLine("--- Matriz de Adyacencia Editable y Prioridad de Reparto (Peso/Volumen) ---");

            Verificar("MAT-01", "Modificar peso en matriz de adyacencia (ALM-01 <-> DOM-02 = 200 km) recalcula Dijkstra inmediatamente.",
                "True|200.0|ALM-01 -> DOM-02", () =>
                {
                    using GrafoPonderadoLogistico grafo = new GrafoPonderadoLogistico();
                    new ProveedorEscenarioLogistico().CargarRedInicial(grafo);
                    double[,] matriz = grafo.ObtenerMatrizAdyacencia();
                    int idxOrigen = grafo.ObtenerIndiceNodo("ALM-01");
                    int idxDestino = grafo.ObtenerIndiceNodo("DOM-02");
                    matriz[idxOrigen, idxDestino] = 200.0;
                    matriz[idxDestino, idxOrigen] = 200.0;
                    grafo.AplicarMatrizAdyacencia(matriz, true);
                    ResultadoDijkstra res = new MotorDijkstra().CalcularRutaOptima(grafo, "ALM-01", "DOM-02", new ReconstructorRutaRecursiva());
                    return $"{res.EsAlcanzable}|{res.DistanciaTotalKm.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)}|{res.ObtenerRutaFormateada()}";
                });

            Verificar("MAT-02", "Desconectar arista en matriz de adyacencia (ACO-03 <-> DOM-02 = ∞) fuerza ruta alterna de Dijkstra.",
                "True|595.0|ALM-01 -> ACO-01 -> DOM-01 -> DOM-02", () =>
                {
                    using GrafoPonderadoLogistico grafo = new GrafoPonderadoLogistico();
                    new ProveedorEscenarioLogistico().CargarRedInicial(grafo);
                    double[,] matriz = grafo.ObtenerMatrizAdyacencia();
                    int idxAco3 = grafo.ObtenerIndiceNodo("ACO-03");
                    int idxDom2 = grafo.ObtenerIndiceNodo("DOM-02");
                    matriz[idxAco3, idxDom2] = double.PositiveInfinity;
                    matriz[idxDom2, idxAco3] = double.PositiveInfinity;
                    grafo.AplicarMatrizAdyacencia(matriz, true);
                    ResultadoDijkstra res = new MotorDijkstra().CalcularRutaOptima(grafo, "ALM-01", "DOM-02", new ReconstructorRutaRecursiva());
                    return $"{res.EsAlcanzable}|{res.DistanciaTotalKm.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)}|{res.ObtenerRutaFormateada()}";
                });

            Verificar("PRI-01", "Prioridad UrgenciaYMayorPeso y UrgenciaYMayorVolumen ordenan por peso o volumen dentro de la misma urgencia.",
                "P-PESADO,P-VOL|P-VOL,P-PESADO", () =>
                {
                    using GestorFlotaVehicular flota = new GestorFlotaVehicular();
                    flota.RegistrarVehiculo(VehiculoFlota.CrearDesdeEstandar("V-5T", "MX-500", TipoCamionEstandar.Camion5Toneladas, "ALM-01"));
                    AsignadorCargaVehicular asignador = new AsignadorCargaVehicular(flota);

                    using ColaPrioridadDespacho colaPeso = new ColaPrioridadDespacho();
                    colaPeso.Encolar(new PaqueteEnvio("P-VOL", 30.0, 150.0, 120.0, 100.0, 44100, NivelUrgencia.Express, "DOM-02"));
                    colaPeso.Encolar(new PaqueteEnvio("P-PESADO", 350.0, 60.0, 50.0, 50.0, 44100, NivelUrgencia.Express, "DOM-02"));
                    ResultadoAsignacion[] resPeso = asignador.ProcesarColaDespacho(colaPeso, PrioridadReparto.UrgenciaYMayorPeso);

                    flota.DescargarTodaLaFlota();
                    using ColaPrioridadDespacho colaVol = new ColaPrioridadDespacho();
                    colaVol.Encolar(new PaqueteEnvio("P-PESADO", 350.0, 60.0, 50.0, 50.0, 44100, NivelUrgencia.Express, "DOM-02"));
                    colaVol.Encolar(new PaqueteEnvio("P-VOL", 30.0, 150.0, 120.0, 100.0, 44100, NivelUrgencia.Express, "DOM-02"));
                    ResultadoAsignacion[] resVol = asignador.ProcesarColaDespacho(colaVol, PrioridadReparto.UrgenciaYMayorVolumen);

                    return $"{resPeso[0].NumeroGuia},{resPeso[1].NumeroGuia}|{resVol[0].NumeroGuia},{resVol[1].NumeroGuia}";
                });

            Verificar("PRI-02", "Prioridad PesoYVolumenCombinado prioriza mayor peso facturable y Best-Fit combinado elige el vehículo más ajustado.",
                "P-GRANDE,P-CHICO|V-CHICO", () =>
                {
                    using GestorFlotaVehicular flota = new GestorFlotaVehicular();
                    flota.RegistrarVehiculo(new VehiculoFlota("V-GRANDE", "Camion 20t", "MX-20", 20000.0, 68.0, "ALM-01"));
                    flota.RegistrarVehiculo(new VehiculoFlota("V-CHICO", "Camion 3t", "MX-03", 3000.0, 15.3, "ALM-01"));
                    AsignadorCargaVehicular asignador = new AsignadorCargaVehicular(flota);

                    using ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(new PaqueteEnvio("P-CHICO", 50.0, 60.0, 50.0, 50.0, 44100, NivelUrgencia.Express, "DOM-02"));
                    cola.Encolar(new PaqueteEnvio("P-GRANDE", 40.0, 180.0, 120.0, 120.0, 44100, NivelUrgencia.Estandar, "DOM-02"));
                    ResultadoAsignacion[] res = asignador.ProcesarColaDespacho(cola, PrioridadReparto.PesoYVolumenCombinado);

                    return $"{res[0].NumeroGuia},{res[1].NumeroGuia}|{res[0].IdVehiculoAsignado}";
                });

            Verificar("RUT-01", "ConstruirRutaVertices elimina destinos ya visitados de paso (DOM-02 y ACO-03 desde ALM-01 sin regresar a ACO-03).",
                "ALM-01 -> ACO-03 -> DOM-02", () =>
                {
                    using GrafoPonderadoLogistico grafo = new GrafoPonderadoLogistico();
                    new ProveedorEscenarioLogistico().CargarRedInicial(grafo);
                    PlanificadorViajesDespacho planificador = new PlanificadorViajesDespacho();
                    string[] ruta = planificador.ConstruirRutaVertices(
                        grafo,
                        new MotorDijkstra(),
                        new ReconstructorRutaRecursiva(),
                        "ALM-01",
                        new[] { "DOM-02", "ACO-03" });
                    return Unir(ruta);
                });

            Verificar("RUT-02", "ConstruirRutaVertices en lote multidestino evita retroceder inmediatamente al vértice anterior.",
                "False|ALM-01 -> ACO-01 -> DOM-01 -> DOM-02 -> ACO-03 -> ACO-02 -> DOM-03", () =>
                {
                    using GrafoPonderadoLogistico grafo = new GrafoPonderadoLogistico();
                    new ProveedorEscenarioLogistico().CargarRedInicial(grafo);
                    PlanificadorViajesDespacho planificador = new PlanificadorViajesDespacho();
                    string[] ruta = planificador.ConstruirRutaVertices(
                        grafo,
                        new MotorDijkstra(),
                        new ReconstructorRutaRecursiva(),
                        "ALM-01",
                        new[] { "DOM-01", "DOM-02", "DOM-03", "ACO-01", "ACO-02" });

                    bool tieneRetrocesoInmediato = false;
                    for (int i = 2; i < ruta.Length; i++)
                    {
                        if (string.Equals(ruta[i], ruta[i - 2], StringComparison.OrdinalIgnoreCase))
                        {
                            tieneRetrocesoInmediato = true;
                            break;
                        }
                    }

                    return $"{tieneRetrocesoInmediato}|{Unir(ruta)}";
                });

            Verificar("BMK-01", "EjecutarSuiteBusquedaCompleta compara Binaria, ABB y Tabla Hash contra Secuencial y genera resumen/CSV.",
                "6|True|True|True", () =>
                {
                    BancoPruebasRendimiento banco = new BancoPruebasRendimiento(new OrdenadorQuickSort(), new BuscadorSecuencialYBinario());
                    int[] tamanos = new[] { 500, 1500 };
                    ResultadoBenchmarkOrdenamiento[] ord = banco.EjecutarSuiteOrdenamiento(CriterioOrdenamiento.PesoKg, tamanos);
                    ResultadoBenchmarkBusqueda[] bus = banco.EjecutarSuiteBusquedaCompleta(50, tamanos);
                    string resumen = banco.GenerarResumenEjecutivo(ord, bus);
                    string csv = banco.GenerarReporteCsv(ord, bus);

                    bool todosOrdenados = ord.Length == 2 && ord[0].OrdenVerificado && ord[1].OrdenVerificado;
                    bool resumenValido = resumen.Contains("QuickSort") && resumen.Contains("Mejor busqueda");
                    bool csvValido = csv.Contains("MEMORIA_KB_O_RATIO") && csv.Contains("Busqueda Binaria") && csv.Contains("Tabla hash");
                    return $"{bus.Length}|{todosOrdenados}|{resumenValido}|{csvValido}";
                });
        }
    }
}
