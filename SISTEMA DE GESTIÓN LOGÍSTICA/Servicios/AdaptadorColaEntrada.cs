using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Contratos;
using SISTEMA_DE_GESTIÓN_LOGÍSTICA.Nucleo.Modelos;

namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Servicios
{
    public sealed class AdaptadorColaEntrada : IColaPrioridadDespacho, IDisposable
    {
        private readonly ListaDinamicaEnlazada<PaqueteEnvio> _colaTemporal;
        private bool _liberado;

        public int Cantidad => _colaTemporal.Cantidad;
        public bool EstaVacia => _colaTemporal.EstaVacia;

        public AdaptadorColaEntrada()
        {
            _colaTemporal = new ListaDinamicaEnlazada<PaqueteEnvio>();
        }

        public void Encolar(PaqueteEnvio paquete)
        {
            ValidarNoLiberado();
            if (paquete == null)
            {
                throw new ArgumentNullException(nameof(paquete));
            }

            _colaTemporal.AgregarAlFinal(paquete);
        }

        public PaqueteEnvio Desencolar()
        {
            ValidarNoLiberado();
            return _colaTemporal.ExtraerPrimero();
        }

        public PaqueteEnvio VerFrente()
        {
            ValidarNoLiberado();
            return _colaTemporal.VerPrimero();
        }

        public PaqueteEnvio[] ObtenerElementosPendientes()
        {
            ValidarNoLiberado();
            return _colaTemporal.CopiarAArreglo();
        }

        public void Limpiar()
        {
            _colaTemporal.Limpiar();
        }

        public void Dispose()
        {
            if (!_liberado)
            {
                _colaTemporal.Dispose();
                _liberado = true;
            }
        }

        private void ValidarNoLiberado()
        {
            if (_liberado)
            {
                throw new ObjectDisposedException(nameof(AdaptadorColaEntrada));
            }
        }
    }
}
