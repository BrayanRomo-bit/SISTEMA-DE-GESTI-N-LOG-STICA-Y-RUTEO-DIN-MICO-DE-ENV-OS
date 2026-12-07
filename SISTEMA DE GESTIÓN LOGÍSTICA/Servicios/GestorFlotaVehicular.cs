using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Servicios
{
    public sealed class GestorFlotaVehicular : IDisposable
    {
        private readonly ListaDinamicaEnlazada<VehiculoFlota> _vehiculos;
        private bool _liberado;

        public int CantidadVehiculos => _vehiculos.Cantidad;

        public GestorFlotaVehicular()
        {
            _vehiculos = new ListaDinamicaEnlazada<VehiculoFlota>();
        }

        public void RegistrarVehiculo(VehiculoFlota vehiculo)
        {
            ValidarNoLiberado();
            if (vehiculo == null)
            {
                throw new ArgumentNullException(nameof(vehiculo));
            }

            if (BuscarPorId(vehiculo.IdVehiculo) != null)
            {
                throw new InvalidOperationException($"Ya existe un vehiculo registrado con ID '{vehiculo.IdVehiculo}'.");
            }

            _vehiculos.AgregarAlFinal(vehiculo);
        }

        public bool EliminarVehiculo(string idVehiculo)
        {
            ValidarNoLiberado();
            VehiculoFlota? objetivo = BuscarPorId(idVehiculo);
            if (objetivo == null)
            {
                return false;
            }

            bool eliminado = _vehiculos.EliminarPrimeroQueCumpla(
                v => string.Equals(v.IdVehiculo, objetivo.IdVehiculo, StringComparison.OrdinalIgnoreCase));

            if (eliminado)
            {
                objetivo.Dispose();
            }

            return eliminado;
        }

        public VehiculoFlota? BuscarPorId(string idVehiculo)
        {
            ValidarNoLiberado();
            if (string.IsNullOrWhiteSpace(idVehiculo))
            {
                return null;
            }

            string normalizado = idVehiculo.Trim();
            return _vehiculos.Buscar(v => string.Equals(v.IdVehiculo, normalizado, StringComparison.OrdinalIgnoreCase));
        }

        public VehiculoFlota[] ObtenerFlota()
        {
            ValidarNoLiberado();
            return _vehiculos.CopiarAArreglo();
        }

        public void DescargarTodaLaFlota()
        {
            ValidarNoLiberado();
            _vehiculos.Recorrer(v => v.DescargarTodo());
        }

        public void Limpiar()
        {
            _vehiculos.Recorrer(v => v.Dispose());
            _vehiculos.Limpiar();
        }

        public void Dispose()
        {
            if (!_liberado)
            {
                Limpiar();
                _vehiculos.Dispose();
                _liberado = true;
            }
        }

        private void ValidarNoLiberado()
        {
            if (_liberado)
            {
                throw new ObjectDisposedException(nameof(GestorFlotaVehicular));
            }
        }
    }
}
