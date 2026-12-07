namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras
{
    public sealed class ListaDinamicaEnlazada<T> : IDisposable
    {
        private NodoListaDinamica<T>? _cabeza;
        private NodoListaDinamica<T>? _cola;
        private int _cantidad;
        private bool _liberada;

        public int Cantidad => _cantidad;
        public bool EstaVacia => _cantidad == 0;

        public void AgregarAlFinal(T elemento)
        {
            ValidarNoLiberada();
            NodoListaDinamica<T> nuevoNodo = new NodoListaDinamica<T>(elemento);

            if (_cabeza == null)
            {
                _cabeza = nuevoNodo;
                _cola = nuevoNodo;
            }
            else
            {
                _cola!.Siguiente = nuevoNodo;
                _cola = nuevoNodo;
            }

            _cantidad++;
        }

        public void AgregarAlInicio(T elemento)
        {
            ValidarNoLiberada();
            NodoListaDinamica<T> nuevoNodo = new NodoListaDinamica<T>(elemento);
            nuevoNodo.Siguiente = _cabeza;
            _cabeza = nuevoNodo;

            if (_cola == null)
            {
                _cola = nuevoNodo;
            }

            _cantidad++;
        }

        public T ExtraerPrimero()
        {
            ValidarNoLiberada();
            if (_cabeza == null)
            {
                throw new InvalidOperationException("La lista dinamica se encuentra vacia.");
            }

            NodoListaDinamica<T> nodoExtraido = _cabeza;
            T dato = nodoExtraido.Dato;
            _cabeza = nodoExtraido.Siguiente;

            if (_cabeza == null)
            {
                _cola = null;
            }

            nodoExtraido.Siguiente = null;
            nodoExtraido.Dato = default!;
            _cantidad--;
            return dato;
        }

        public T VerPrimero()
        {
            ValidarNoLiberada();
            if (_cabeza == null)
            {
                throw new InvalidOperationException("La lista dinamica se encuentra vacia.");
            }

            return _cabeza.Dato;
        }

        public T ObtenerEn(int indice)
        {
            ValidarNoLiberada();
            if (indice < 0 || indice >= _cantidad)
            {
                throw new ArgumentOutOfRangeException(nameof(indice), "Indice fuera de los limites de la lista dinamica.");
            }

            NodoListaDinamica<T>? actual = _cabeza;
            for (int i = 0; i < indice; i++)
            {
                actual = actual!.Siguiente;
            }

            return actual!.Dato;
        }

        public T? Buscar(Predicate<T> predicado)
        {
            ValidarNoLiberada();
            if (predicado == null)
            {
                throw new ArgumentNullException(nameof(predicado));
            }

            NodoListaDinamica<T>? actual = _cabeza;
            while (actual != null)
            {
                if (predicado(actual.Dato))
                {
                    return actual.Dato;
                }
                actual = actual.Siguiente;
            }

            return default;
        }

        public bool EliminarPrimeroQueCumpla(Predicate<T> predicado)
        {
            ValidarNoLiberada();
            if (predicado == null)
            {
                throw new ArgumentNullException(nameof(predicado));
            }

            NodoListaDinamica<T>? anterior = null;
            NodoListaDinamica<T>? actual = _cabeza;

            while (actual != null)
            {
                if (predicado(actual.Dato))
                {
                    if (anterior == null)
                    {
                        _cabeza = actual.Siguiente;
                    }
                    else
                    {
                        anterior.Siguiente = actual.Siguiente;
                    }

                    if (actual == _cola)
                    {
                        _cola = anterior;
                    }

                    actual.Siguiente = null;
                    actual.Dato = default!;
                    _cantidad--;
                    return true;
                }

                anterior = actual;
                actual = actual.Siguiente;
            }

            return false;
        }

        public int EliminarTodosLosQueCumplan(Predicate<T> predicado)
        {
            ValidarNoLiberada();
            if (predicado == null)
            {
                throw new ArgumentNullException(nameof(predicado));
            }

            int eliminados = 0;
            NodoListaDinamica<T>? anterior = null;
            NodoListaDinamica<T>? actual = _cabeza;

            while (actual != null)
            {
                NodoListaDinamica<T>? siguiente = actual.Siguiente;
                if (predicado(actual.Dato))
                {
                    if (anterior == null)
                    {
                        _cabeza = siguiente;
                    }
                    else
                    {
                        anterior.Siguiente = siguiente;
                    }

                    if (actual == _cola)
                    {
                        _cola = anterior;
                    }

                    actual.Siguiente = null;
                    actual.Dato = default!;
                    _cantidad--;
                    eliminados++;
                }
                else
                {
                    anterior = actual;
                }

                actual = siguiente;
            }

            return eliminados;
        }

        public T[] CopiarAArreglo()
        {
            ValidarNoLiberada();
            T[] resultado = new T[_cantidad];
            NodoListaDinamica<T>? actual = _cabeza;
            int indice = 0;

            while (actual != null)
            {
                resultado[indice] = actual.Dato;
                actual = actual.Siguiente;
                indice++;
            }

            return resultado;
        }

        public void Recorrer(Action<T> accion)
        {
            ValidarNoLiberada();
            if (accion == null)
            {
                throw new ArgumentNullException(nameof(accion));
            }

            NodoListaDinamica<T>? actual = _cabeza;
            while (actual != null)
            {
                accion(actual.Dato);
                actual = actual.Siguiente;
            }
        }

        public void Limpiar()
        {
            NodoListaDinamica<T>? actual = _cabeza;
            while (actual != null)
            {
                NodoListaDinamica<T>? siguiente = actual.Siguiente;
                actual.Siguiente = null;
                actual.Dato = default!;
                actual = siguiente;
            }

            _cabeza = null;
            _cola = null;
            _cantidad = 0;
        }

        public void Dispose()
        {
            if (!_liberada)
            {
                Limpiar();
                _liberada = true;
            }
        }

        private void ValidarNoLiberada()
        {
            if (_liberada)
            {
                throw new ObjectDisposedException(nameof(ListaDinamicaEnlazada<T>));
            }
        }
    }
}
