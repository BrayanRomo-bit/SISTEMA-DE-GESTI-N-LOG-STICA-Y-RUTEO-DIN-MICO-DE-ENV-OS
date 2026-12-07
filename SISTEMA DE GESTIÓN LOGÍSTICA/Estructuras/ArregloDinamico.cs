namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras
{
    public sealed class ArregloDinamico<T> : IDisposable
    {
        private const int CapacidadInicialPorDefecto = 8;
        private T[] _elementos;
        private int _cantidad;
        private bool _liberado;

        public int Cantidad => _cantidad;
        public int Capacidad => _elementos.Length;
        public bool EstaVacio => _cantidad == 0;

        public ArregloDinamico(int capacidadInicial = CapacidadInicialPorDefecto)
        {
            if (capacidadInicial <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacidadInicial), "La capacidad inicial debe ser mayor que cero.");
            }

            _elementos = new T[capacidadInicial];
            _cantidad = 0;
        }

        public T this[int indice]
        {
            get
            {
                ValidarNoLiberado();
                ValidarIndice(indice);
                return _elementos[indice];
            }
            set
            {
                ValidarNoLiberado();
                ValidarIndice(indice);
                _elementos[indice] = value;
            }
        }

        public void Agregar(T elemento)
        {
            ValidarNoLiberado();
            if (_cantidad == _elementos.Length)
            {
                Redimensionar(_elementos.Length * 2);
            }

            _elementos[_cantidad] = elemento;
            _cantidad++;
        }

        public void EliminarEn(int indice)
        {
            ValidarNoLiberado();
            ValidarIndice(indice);

            for (int i = indice; i < _cantidad - 1; i++)
            {
                _elementos[i] = _elementos[i + 1];
            }

            _cantidad--;
            _elementos[_cantidad] = default!;

            if (_elementos.Length > CapacidadInicialPorDefecto && _cantidad > 0 && _cantidad <= _elementos.Length / 4)
            {
                Redimensionar(Math.Max(CapacidadInicialPorDefecto, _elementos.Length / 2));
            }
        }

        public T[] CopiarAArreglo()
        {
            ValidarNoLiberado();
            T[] copia = new T[_cantidad];
            for (int i = 0; i < _cantidad; i++)
            {
                copia[i] = _elementos[i];
            }

            return copia;
        }

        public void Limpiar()
        {
            if (_cantidad > 0)
            {
                Array.Clear(_elementos, 0, _cantidad);
                _cantidad = 0;
            }
        }

        public void Dispose()
        {
            if (!_liberado)
            {
                Limpiar();
                _elementos = Array.Empty<T>();
                _liberado = true;
            }
        }

        private void Redimensionar(int nuevaCapacidad)
        {
            T[] nuevoArreglo = new T[nuevaCapacidad];
            for (int i = 0; i < _cantidad; i++)
            {
                nuevoArreglo[i] = _elementos[i];
            }

            Array.Clear(_elementos, 0, _cantidad);
            _elementos = nuevoArreglo;
        }

        private void ValidarIndice(int indice)
        {
            if (indice < 0 || indice >= _cantidad)
            {
                throw new ArgumentOutOfRangeException(nameof(indice), "Indice fuera de rango en el arreglo dinamico.");
            }
        }

        private void ValidarNoLiberado()
        {
            if (_liberado)
            {
                throw new ObjectDisposedException(nameof(ArregloDinamico<T>));
            }
        }
    }
}
