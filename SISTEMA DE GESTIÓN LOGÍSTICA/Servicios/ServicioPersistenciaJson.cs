using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Servicios
{
    public sealed class PaqueteImportacionDto
    {
        public string NumeroGuia { get; set; } = string.Empty;
        public double PesoKg { get; set; }
        public double LargoCm { get; set; }
        public double AnchoCm { get; set; }
        public double AltoCm { get; set; }
        public double? VolumenM3 { get; set; }
        public int CodigoPostalDestino { get; set; }
        public string Urgencia { get; set; } = "Estandar";
        public string IdNodoOrigen { get; set; } = string.Empty;
        public string IdNodoDestino { get; set; } = string.Empty;
    }

    public sealed class ResultadoImportacionPaquetes
    {
        public int TotalLeidos { get; }
        public int Importados { get; }
        public int DuplicadosOmitidos { get; }
        public int InvalidosOmitidos { get; }
        public string[] Observaciones { get; }

        public ResultadoImportacionPaquetes(
            int totalLeidos,
            int importados,
            int duplicadosOmitidos,
            int invalidosOmitidos,
            string[] observaciones)
        {
            TotalLeidos = totalLeidos;
            Importados = importados;
            DuplicadosOmitidos = duplicadosOmitidos;
            InvalidosOmitidos = invalidosOmitidos;
            Observaciones = observaciones;
        }
    }

    public sealed class ServicioPersistenciaJson
    {
        private static readonly JsonSerializerOptions OpcionesJson = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public void ExportarJson<T>(string rutaArchivo, T datos)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
            {
                throw new ArgumentException("La ruta de archivo es obligatoria.", nameof(rutaArchivo));
            }
            if (datos == null)
            {
                throw new ArgumentNullException(nameof(datos));
            }

            string json = JsonSerializer.Serialize(datos, OpcionesJson);
            File.WriteAllText(rutaArchivo, json, Encoding.UTF8);
        }

        public T ImportarJson<T>(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo) || !File.Exists(rutaArchivo))
            {
                throw new FileNotFoundException("El archivo JSON no existe.", rutaArchivo);
            }

            string contenido = File.ReadAllText(rutaArchivo, Encoding.UTF8);
            T? resultado = JsonSerializer.Deserialize<T>(contenido, OpcionesJson);
            if (resultado == null)
            {
                throw new InvalidDataException("El archivo JSON no contiene datos validos.");
            }

            return resultado;
        }

        public ResultadoImportacionPaquetes ImportarPaquetes(
            string rutaArchivo,
            IColaPrioridadDespacho colaDestino,
            IIndiceBusquedaPaquetes indiceGuias,
            IGrafoPonderado grafo)
        {
            if (colaDestino == null)
            {
                throw new ArgumentNullException(nameof(colaDestino));
            }
            if (indiceGuias == null)
            {
                throw new ArgumentNullException(nameof(indiceGuias));
            }
            if (grafo == null)
            {
                throw new ArgumentNullException(nameof(grafo));
            }

            PaqueteImportacionDto[] registros = ImportarJson<PaqueteImportacionDto[]>(rutaArchivo);
            int importados = 0;
            int duplicados = 0;
            int invalidos = 0;
            using ArregloDinamico<string> notas = new ArregloDinamico<string>(Math.Max(4, registros.Length));

            for (int i = 0; i < registros.Length; i++)
            {
                PaqueteImportacionDto dto = registros[i];
                if (dto == null)
                {
                    invalidos++;
                    continue;
                }

                string guiaNormalizada = (dto.NumeroGuia ?? string.Empty).Trim().ToUpperInvariant();
                if (string.IsNullOrWhiteSpace(guiaNormalizada))
                {
                    invalidos++;
                    notas.Agregar($"Registro #{i + 1}: numero de guia vacio.");
                    continue;
                }

                if (indiceGuias.Buscar(guiaNormalizada, out _) != null)
                {
                    duplicados++;
                    notas.Agregar($"{guiaNormalizada}: omitido por guia duplicada.");
                    continue;
                }

                string origen = string.IsNullOrWhiteSpace(dto.IdNodoOrigen)
                    ? ConfiguracionLogistica.Actual.NodoOrigenPorDefecto
                    : dto.IdNodoOrigen.Trim().ToUpperInvariant();
                string destino = (dto.IdNodoDestino ?? string.Empty).Trim().ToUpperInvariant();

                if (grafo.BuscarNodo(origen) == null || grafo.BuscarNodo(destino) == null)
                {
                    invalidos++;
                    notas.Agregar($"{guiaNormalizada}: origen '{origen}' o destino '{destino}' no existe en la red.");
                    continue;
                }

                if (!Enum.TryParse(dto.Urgencia, true, out NivelUrgencia urgencia))
                {
                    urgencia = NivelUrgencia.Estandar;
                }

                try
                {
                    PaqueteEnvio paquete = dto.LargoCm > 0 && dto.AnchoCm > 0 && dto.AltoCm > 0
                        ? new PaqueteEnvio(guiaNormalizada, dto.PesoKg, dto.LargoCm, dto.AnchoCm, dto.AltoCm, dto.CodigoPostalDestino, urgencia, destino, origen)
                        : new PaqueteEnvio(guiaNormalizada, dto.PesoKg, dto.VolumenM3 ?? 0, dto.CodigoPostalDestino, urgencia, destino, origen);

                    indiceGuias.Insertar(paquete);
                    colaDestino.Encolar(paquete);
                    importados++;
                }
                catch (Exception ex)
                {
                    invalidos++;
                    notas.Agregar($"{guiaNormalizada}: {ex.Message}");
                }
            }

            return new ResultadoImportacionPaquetes(
                registros.Length,
                importados,
                duplicados,
                invalidos,
                notas.CopiarAArreglo());
        }
    }
}
