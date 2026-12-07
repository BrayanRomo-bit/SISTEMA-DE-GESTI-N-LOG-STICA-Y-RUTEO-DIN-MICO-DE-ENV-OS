namespace SISTEMA_DE_GESTIÓN_LOGÍSTICA.Estructuras
{
    public sealed class ColaMinimaInterna : IDisposable
    {
        private struct EntradaDistancia
        {
            public int IndiceVertice;
            public double Distancia;
        }

        private EntradaDistancia[] _monticulo;
        private int _cantidad;
        private bool _liberada;

        public int Cantidad => _cantidad;
        public bool EstaVacia => _cantidad == 0;

        public ColaMinimaInterna(int capacidadInicial = 16)
        {
            if (capacidadInicial <= 0)
            {
                capacidadInicial = 16;
            }

            _monticulo = new EntradaDistancia[capacidadInicial];
            _cantidad = 0;
        }

        public void Insertar(int indiceVertice, double distancia)
        {
            ValidarNoLiberada();
            if (_cantidad == _monticulo.Length)
            {
                AumentarCapacidad();
            }

            _monticulo[_cantidad] = new EntradaDistancia
            {
                IndiceVertice = indiceVertice,
                Distancia = distancia
            };

            Flotar(_cantidad);
            _cantidad++;
        }

        public void ExtraerMinimo(out int indiceVertice, out double distancia)
        {
            ValidarNoLiberada();
            if (_cantidad == 0)
            {
                throw new InvalidOperationException("La cola minima auxiliar esta vacia.");
            }

            indiceVertice = _monticulo[0].IndiceVertice;
            distancia = _monticulo[0].Distancia;

            _cantidad--;
            if (_cantidad > 0)
            {
                _monticulo[0] = _monticulo[_cantidad];
                Hundir(0);
            }
        }

        public void Limpiar()
        {
            Array.Clear(_monticulo, 0, _cantidad);
            _cantidad = 0;
        }

        public void Dispose()
        {
            if (!_liberada)
            {
                Limpiar();
                _monticulo = Array.Empty<EntradaDistancia>();
                _liberada = true;
            }
        }

        private void Flotar(int indice)
        {
            while (indice > 0)
            {
                int padre = (indice - 1) / 2;
                if (_monticulo[indice].Distancia >= _monticulo[padre].Distancia)
                {
                    break;
                }

                Intercambiar(indice, padre);
                indice = padre;
            }
        }

        private void Hundir(int indice)
        {
            while (true)
            {
                int izquierdo = (2 * indice) + 1;
                int derecho = (2 * indice) + 2;
                int menor = indice;

                if (izquierdo < _cantidad && _monticulo[izquierdo].Distancia < _monticulo[menor].Distancia)
                {
                    menor = izquierdo;
                }

                if (derecho < _cantidad && _monticulo[derecho].Distancia < _monticulo[menor].Distancia)
                {
                    menor = derecho;
                }

                if (menor == indice)
                {
                    break;
                }

                Intercambiar(indice, menor);
                indice = menor;
            }
        }

        private void Intercambiar(int a, int b)
        {
            EntradaDistancia temporal = _monticulo[a];
            _monticulo[a] = _monticulo[b];
            _monticulo[b] = temporal;
        }

        private void AumentarCapacidad()
        {
            EntradaDistancia[] nuevo = new EntradaDistancia[_monticulo.Length * 2];
            for (int i = 0; i < _cantidad; i++)
            {
                nuevo[i] = _monticulo[i];
            }

            _monticulo = nuevo;
        }

        private void ValidarNoLiberada()
        {
            if (_liberada)
            {
                throw new ObjectDisposedException(nameof(ColaMinimaInterna));
            }
        }
    }
}
