using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Algoritmos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Pruebas
{
    internal static class Program
    {
        private static int _aprobadas;
        private static int _fallidas;

        private static int Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Suite de pruebas: Integrante B ===");
            Console.WriteLine();

            PruebasCola();
            PruebasPila();
            PruebasIndice();
            PruebasReconstructor();
            PruebasPedidos();
            PruebasBuffer();
            PruebasIntegracion();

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
            List<string> guias = new List<string>();
            while (!cola.EstaVacia)
                guias.Add(cola.Desencolar().NumeroGuia);

            return string.Join(" ", guias);
        }

        private static string Unir(string[] ruta) =>
            ruta.Length == 0 ? "VACÍA" : string.Join(" -> ", ruta);

        // ---------- Cola de prioridad de despacho ----------

        private static void PruebasCola()
        {
            Console.WriteLine("--- Cola de prioridad de despacho ---");

            Verificar("COL-01", "Entrada: 1 paquete Estándar. Cantidad y EstaVacia.",
                "1|False", () =>
                {
                    ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("E1", NivelUrgencia.Estandar));
                    return $"{cola.Cantidad}|{cola.EstaVacia}";
                });

            Verificar("COL-02", "Entrada: E1 Estándar, X1 Express, P1 Prioritario, X2 Express. Salida por urgencia.",
                "X1 X2 P1 E1", () =>
                {
                    ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("E1", NivelUrgencia.Estandar));
                    cola.Encolar(Paquete("X1", NivelUrgencia.Express));
                    cola.Encolar(Paquete("P1", NivelUrgencia.Prioritario));
                    cola.Encolar(Paquete("X2", NivelUrgencia.Express));
                    return Vaciar(cola);
                });

            Verificar("COL-03", "Entrada: A, B, C Express. Dentro del mismo nivel sale en orden de llegada (FIFO).",
                "A B C", () =>
                {
                    ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("A", NivelUrgencia.Express));
                    cola.Encolar(Paquete("B", NivelUrgencia.Express));
                    cola.Encolar(Paquete("C", NivelUrgencia.Express));
                    return Vaciar(cola);
                });

            Verificar("COL-04", "Entrada: X1 Express, P1 Prioritario. VerFrente no cambia la Cantidad.",
                "X1|2", () =>
                {
                    ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("X1", NivelUrgencia.Express));
                    cola.Encolar(Paquete("P1", NivelUrgencia.Prioritario));
                    return $"{cola.VerFrente().NumeroGuia}|{cola.Cantidad}";
                });

            Verificar("COL-05", "Entrada: X1 Express, P1 Prioritario. VerFrente coincide con lo que Desencolar devuelve.",
                "X1|X1", () =>
                {
                    ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("X1", NivelUrgencia.Express));
                    cola.Encolar(Paquete("P1", NivelUrgencia.Prioritario));
                    string visto = cola.VerFrente().NumeroGuia;
                    string extraido = cola.Desencolar().NumeroGuia;
                    return $"{visto}|{extraido}";
                });

            Verificar("COL-06", "Entrada: cola vacía. Desencolar debe lanzar excepción controlada.",
                "EXCEPCIÓN InvalidOperationException", () =>
                {
                    ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Desencolar();
                    return "sin excepción";
                });

            Verificar("COL-07", "Entrada: cola vacía. VerFrente debe lanzar excepción controlada.",
                "EXCEPCIÓN InvalidOperationException", () =>
                {
                    ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.VerFrente();
                    return "sin excepción";
                });

            Verificar("COL-08", "Entrada: 3 paquetes, luego Limpiar. Cantidad y EstaVacia.",
                "0|True", () =>
                {
                    ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("A", NivelUrgencia.Estandar));
                    cola.Encolar(Paquete("B", NivelUrgencia.Express));
                    cola.Encolar(Paquete("C", NivelUrgencia.Prioritario));
                    cola.Limpiar();
                    return $"{cola.Cantidad}|{cola.EstaVacia}";
                });

            Verificar("COL-09", "Entrada: E1, X1, P1. ObtenerElementosPendientes muestra el orden de despacho sin modificar la cola.",
                "X1 P1 E1|3", () =>
                {
                    ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    cola.Encolar(Paquete("E1", NivelUrgencia.Estandar));
                    cola.Encolar(Paquete("X1", NivelUrgencia.Express));
                    cola.Encolar(Paquete("P1", NivelUrgencia.Prioritario));
                    IEnumerable<string> guias = cola.ObtenerElementosPendientes().Select(p => p.NumeroGuia);
                    return string.Join(" ", guias) + "|" + cola.Cantidad;
                });

            Verificar("COL-10", "Estrés: 20,000 paquetes con urgencias mezcladas. Orden por urgencia y FIFO en cada nivel.",
                "OK|20000", () =>
                {
                    const int total = 20000;
                    ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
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
                    PilaAuditoria pila = new PilaAuditoria();
                    pila.Registrar(Registro("G1"));
                    pila.Registrar(Registro("G2"));
                    string primero = pila.Deshacer().NumeroGuia;
                    string segundo = pila.Deshacer().NumeroGuia;
                    return $"{primero}|{segundo}";
                });

            Verificar("PIL-02", "Entrada: pila vacía. Deshacer debe lanzar excepción controlada.",
                "EXCEPCIÓN InvalidOperationException", () =>
                {
                    PilaAuditoria pila = new PilaAuditoria();
                    pila.Deshacer();
                    return "sin excepción";
                });

            Verificar("PIL-03", "Entrada: registro G1. VerCima no retira el registro.",
                "G1|1", () =>
                {
                    PilaAuditoria pila = new PilaAuditoria();
                    pila.Registrar(Registro("G1"));
                    string cima = pila.VerCima().NumeroGuia;
                    return $"{cima}|{pila.Cantidad}";
                });

            Verificar("PIL-04", "Entrada: registro nulo. Registrar debe lanzar ArgumentNullException.",
                "EXCEPCIÓN ArgumentNullException", () =>
                {
                    PilaAuditoria pila = new PilaAuditoria();
                    pila.Registrar(null!);
                    return "sin excepción";
                });

            Verificar("PIL-05", "Entrada: registro EnCola→Asignado. Deshacer entrega el estado anterior para revertir.",
                "EnCola", () =>
                {
                    PilaAuditoria pila = new PilaAuditoria();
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
                    PilaAuditoria pila = new PilaAuditoria();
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
        }

        // ---------- Índice de paquetería (tabla hash) ----------

        private static void PruebasIndice()
        {
            Console.WriteLine();
            Console.WriteLine("--- Índice de paquetería (tabla hash) ---");

            Verificar("IDX-01", "Entrada: insertar ENV-1001. Buscar la misma guía.",
                "ENV-1001", () =>
                {
                    TablaHashPaquetes indice = new TablaHashPaquetes();
                    indice.Insertar(Paquete("ENV-1001", NivelUrgencia.Express));
                    return indice.Buscar("ENV-1001", out _)?.NumeroGuia ?? "NULL";
                });

            Verificar("IDX-02", "Entrada: índice vacío. Buscar ENV-9999 devuelve null sin excepción.",
                "NULL", () =>
                {
                    TablaHashPaquetes indice = new TablaHashPaquetes();
                    return indice.Buscar("ENV-9999", out _)?.NumeroGuia ?? "NULL";
                });

            Verificar("IDX-03", "Entrada: insertar ENV-1001 dos veces. La segunda debe lanzar ArgumentException.",
                "EXCEPCIÓN ArgumentException", () =>
                {
                    TablaHashPaquetes indice = new TablaHashPaquetes();
                    indice.Insertar(Paquete("ENV-1001", NivelUrgencia.Express));
                    indice.Insertar(Paquete("ENV-1001", NivelUrgencia.Estandar));
                    return "sin excepción";
                });

            Verificar("IDX-04", "Entrada: insertar ENV-1001 dos veces (la segunda se rechaza). Cantidad debe seguir en 1.",
                "1", () =>
                {
                    TablaHashPaquetes indice = new TablaHashPaquetes();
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
                    TablaHashPaquetes indice = new TablaHashPaquetes();
                    indice.Insertar(Paquete("ENV-1001", NivelUrgencia.Express));
                    bool eliminado = indice.Eliminar("ENV-1001");
                    string despues = indice.Buscar("ENV-1001", out _)?.NumeroGuia ?? "NULL";
                    return $"{eliminado}|{despues}";
                });

            Verificar("IDX-06", "Entrada: índice vacío. Eliminar ENV-9999 devuelve False.",
                "False", () =>
                {
                    TablaHashPaquetes indice = new TablaHashPaquetes();
                    return indice.Eliminar("ENV-9999").ToString();
                });

            Verificar("IDX-07", "Entrada: 1,000 guías (fuerza varios redimensionados). Todas deben encontrarse.",
                "1000|1000", () =>
                {
                    TablaHashPaquetes indice = new TablaHashPaquetes();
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
                    TablaHashPaquetes indice = new TablaHashPaquetes();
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
                    TablaHashPaquetes indice = new TablaHashPaquetes();
                    indice.Insertar(Paquete("ENV-00001", NivelUrgencia.Express));
                    indice.Buscar("ENV-00001", out long comparaciones);
                    return (comparaciones >= 1).ToString();
                });

            Verificar("IDX-10", "Entrada: 5 guías y luego Limpiar. La Cantidad queda en 0.",
                "0", () =>
                {
                    TablaHashPaquetes indice = new TablaHashPaquetes();
                    for (int i = 0; i < 5; i++)
                        indice.Insertar(Paquete(GuiaIndice(i), NivelUrgencia.Estandar));
                    indice.Limpiar();
                    return indice.Cantidad.ToString();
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

        private static void IrA(Pedido pedido, params EstadoPedido[] pasos)
        {
            foreach (EstadoPedido paso in pasos)
                pedido.CambiarEstado(paso);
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
        }

        // ---------- Pruebas de integración entre módulos ----------

        private static void PruebasIntegracion()
        {
            Console.WriteLine();
            Console.WriteLine("--- Integración entre módulos ---");

            Verificar("INT-01",
                "Entrada: ENV-1001 Estándar, ENV-1002 Express, ENV-1003 Prioritario. Flujo: indexar, crear pedidos, encolar, " +
                "desencolar el más urgente, registrar en auditoría, revertir y consultar el índice.",
                "ENV-1002|EnCola|True", () =>
                {
                    Cliente cliente = new Cliente("CLI-01", "Cliente de prueba", 44100);
                    TablaHashPaquetes indice = new TablaHashPaquetes();
                    ColaPrioridadDespacho cola = new ColaPrioridadDespacho();
                    PilaAuditoria pila = new PilaAuditoria();
                    List<Pedido> pedidos = new List<Pedido>();

                    PaqueteEnvio[] lote =
                    {
                        Paquete("ENV-1001", NivelUrgencia.Estandar),
                        Paquete("ENV-1002", NivelUrgencia.Express),
                        Paquete("ENV-1003", NivelUrgencia.Prioritario)
                    };

                    foreach (PaqueteEnvio p in lote)
                    {
                        indice.Insertar(p);
                        Pedido pedido = new Pedido("P-" + p.NumeroGuia, cliente);
                        pedido.CambiarEstado(EstadoPedido.EnCola);
                        pila.Registrar(Registro(p.NumeroGuia, EstadoPedido.Registrado, EstadoPedido.EnCola));
                        cola.Encolar(p);
                        pedidos.Add(pedido);
                    }

                    PaqueteEnvio extraido = cola.Desencolar();
                    Pedido pedidoExtraido = pedidos.Find(x => x.IdPedido == "P-" + extraido.NumeroGuia)!;
                    pedidoExtraido.CambiarEstado(EstadoPedido.Asignado);
                    pila.Registrar(Registro(extraido.NumeroGuia, EstadoPedido.EnCola, EstadoPedido.Asignado));

                    RegistroAuditoria ultimo = pila.Deshacer();
                    pedidoExtraido.RevertirEstado(ultimo.EstadoAnterior);
                    bool encontrado = indice.Buscar(extraido.NumeroGuia, out _) is not null;

                    string resultado = $"{extraido.NumeroGuia}|{pedidoExtraido.Estado}|{encontrado}";

                    foreach (Pedido pedido in pedidos)
                        pedido.Dispose();
                    pila.Dispose();
                    indice.Dispose();
                    return resultado;
                });

            Verificar("INT-02",
                "Entrada: buffer de capacidad 2 con E1 Estándar, X1 Express y P1 Prioritario. P1 se rechaza por buffer lleno; " +
                "luego el buffer se vacía en la cola de prioridad.",
                "False|X1 E1", () =>
                {
                    BufferRecepcionCircular buffer = new BufferRecepcionCircular(2);
                    ColaPrioridadDespacho cola = new ColaPrioridadDespacho();

                    buffer.Recibir(Paquete("E1", NivelUrgencia.Estandar));
                    buffer.Recibir(Paquete("X1", NivelUrgencia.Express));
                    bool rechazado = !buffer.Recibir(Paquete("P1", NivelUrgencia.Prioritario));

                    while (!buffer.EstaVacio)
                        cola.Encolar(buffer.Extraer());

                    string orden = Vaciar(cola);
                    buffer.Dispose();
                    return $"{rechazado}|{orden}";
                });
        }
    }
}
