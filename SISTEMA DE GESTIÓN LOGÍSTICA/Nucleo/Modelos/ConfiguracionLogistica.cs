using System.Text.Json;
using System.Text.Json.Serialization;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    public sealed class ConfiguracionCamionJson
    {
        public string Tipo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public double CapacidadPesoKg { get; set; }
        public double CapacidadVolumenM3 { get; set; }
    }

    public sealed class ConfiguracionLogistica
    {
        private static ConfiguracionLogistica? _actual;

        public double PesoMaximoPaqueteKg { get; set; } = 1000.0;
        public double DimensionMaximaCm { get; set; } = 240.0;
        public double VolumenMaximoPaqueteM3 { get; set; } = 13.824;
        public double FactorDivisorVolumetrico { get; set; } = 5000.0;
        public double TarifaBaseMxnPorKg { get; set; } = 18.0;
        public double MultiplicadorExpress { get; set; } = 1.50;
        public double MultiplicadorPrioritario { get; set; } = 1.25;
        public double MultiplicadorEstandar { get; set; } = 1.00;
        public double FactorAprovechamientoVolumen { get; set; } = 0.85;
        public double FactorAprovechamientoMinimo { get; set; } = 0.50;
        public double TarifaPeajePorKm { get; set; } = 1.25;
        public int CodigoPostalMinimo { get; set; } = 1000;
        public int CodigoPostalMaximo { get; set; } = 99999;
        public double ToleranciaCapacidad { get; set; } = 0.0001;
        public string NodoOrigenPorDefecto { get; set; } = "ALM-01";
        public string NodoDestinoPorDefecto { get; set; } = "DOM-01";
        public int[] TamanosBenchmark { get; set; } = new[] { 10000, 50000, 100000 };
        public ConfiguracionCamionJson[] CamionesEstandar { get; set; } = new[]
        {
            new ConfiguracionCamionJson { Tipo = "Camion3Toneladas", Descripcion = "Camion 3 Toneladas", CapacidadPesoKg = 3000.0, CapacidadVolumenM3 = 18.0 },
            new ConfiguracionCamionJson { Tipo = "Camion5Toneladas", Descripcion = "Camion 5 Toneladas", CapacidadPesoKg = 5000.0, CapacidadVolumenM3 = 30.0 },
            new ConfiguracionCamionJson { Tipo = "Trailer20Toneladas", Descripcion = "Trailer 20 Toneladas", CapacidadPesoKg = 20000.0, CapacidadVolumenM3 = 75.0 }
        };

        public static ConfiguracionLogistica Actual
        {
            get
            {
                if (_actual == null)
                {
                    _actual = CargarDesdeRutaPorDefecto();
                }
                return _actual;
            }
        }

        public static ConfiguracionLogistica CargarDesdeArchivo(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo) || !File.Exists(rutaArchivo))
            {
                throw new FileNotFoundException("No se encontro el archivo de configuracion JSON.", rutaArchivo);
            }

            string contenido = File.ReadAllText(rutaArchivo);
            JsonSerializerOptions opciones = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };

            ConfiguracionLogistica? cargada = JsonSerializer.Deserialize<ConfiguracionLogistica>(contenido, opciones);
            if (cargada == null)
            {
                throw new InvalidDataException("El archivo de configuracion JSON esta vacio o mal formado.");
            }

            Validar(cargada);
            _actual = cargada;
            return _actual;
        }

        public static void RestaurarPorDefecto()
        {
            _actual = new ConfiguracionLogistica();
        }

        public double ObtenerMultiplicadorUrgencia(NivelUrgencia urgencia)
        {
            return urgencia switch
            {
                NivelUrgencia.Express => MultiplicadorExpress,
                NivelUrgencia.Prioritario => MultiplicadorPrioritario,
                _ => MultiplicadorEstandar
            };
        }

        private static ConfiguracionLogistica CargarDesdeRutaPorDefecto()
        {
            string ruta = Path.Combine(AppContext.BaseDirectory, "configuracion_logistica.json");
            if (File.Exists(ruta))
            {
                try
                {
                    return CargarDesdeArchivo(ruta);
                }
                catch
                {
                    return new ConfiguracionLogistica();
                }
            }
            return new ConfiguracionLogistica();
        }

        private static void Validar(ConfiguracionLogistica cfg)
        {
            if (cfg.PesoMaximoPaqueteKg <= 0 || cfg.DimensionMaximaCm <= 0 || cfg.FactorDivisorVolumetrico <= 0)
            {
                throw new InvalidDataException("Los limites de peso, dimension y factor volumetrico deben ser positivos.");
            }
            if (cfg.FactorAprovechamientoVolumen < cfg.FactorAprovechamientoMinimo || cfg.FactorAprovechamientoVolumen > 1.0)
            {
                throw new InvalidDataException("El factor de aprovechamiento volumetrico esta fuera de rango.");
            }
            if (cfg.TamanosBenchmark == null || cfg.TamanosBenchmark.Length == 0)
            {
                cfg.TamanosBenchmark = new[] { 10000, 50000, 100000 };
            }
        }
    }
}
