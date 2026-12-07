using System;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos
{
    /// <summary>
    /// Ubicación física en el almacén con formato zona-pasillo-nivel (ej. "A-01-2").
    /// </summary>
    public sealed class UbicacionAlmacen
    {
        public UbicacionAlmacen(char zona, int pasillo, int nivel)
        {
            if (!char.IsLetter(zona))
                throw new ArgumentException("La zona debe ser una letra.", nameof(zona));

            if (pasillo < 1 || pasillo > 99)
                throw new ArgumentOutOfRangeException(nameof(pasillo), pasillo, "El pasillo debe estar entre 1 y 99.");

            if (nivel < 1 || nivel > 9)
                throw new ArgumentOutOfRangeException(nameof(nivel), nivel, "El nivel debe estar entre 1 y 9.");

            Zona = char.ToUpperInvariant(zona);
            Pasillo = pasillo;
            Nivel = nivel;
        }

        public char Zona { get; }
        public int Pasillo { get; }
        public int Nivel { get; }

        /// <summary>Convierte texto como "A-01-2" en una ubicación. Lanza ArgumentException si el formato no es válido.</summary>
        public static UbicacionAlmacen Parsear(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                throw new ArgumentException("La ubicación es obligatoria.", nameof(texto));

            string[] partes = texto.Trim().Split('-');
            if (partes.Length != 3 ||
                partes[0].Length != 1 ||
                !int.TryParse(partes[1], out int pasillo) ||
                !int.TryParse(partes[2], out int nivel))
            {
                throw new ArgumentException(
                    $"Formato de ubicación no válido: '{texto}'. Use zona-pasillo-nivel, por ejemplo A-01-2.",
                    nameof(texto));
            }

            return new UbicacionAlmacen(partes[0][0], pasillo, nivel);
        }

        public override string ToString() => $"{Zona}-{Pasillo:D2}-{Nivel}";
    }
}