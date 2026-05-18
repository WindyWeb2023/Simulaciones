namespace Simulacion.Modelo
{
    public class JuegoVidaLogica
    {
        public int Filas { get; }
        public int Columnas { get; }
        public bool[,] Tablero { get; private set; }

        public JuegoVidaLogica(int filas, int columnas)
        {
            Filas = filas;
            Columnas = columnas;
            Tablero = new bool[filas, columnas];
        }

        public void SiguienteGeneracion()
        {
            var nuevoTablero = new bool[Filas, Columnas];
            for (int f = 0; f < Filas; f++)
            {
                for (int c = 0; c < Columnas; c++)
                {
                    int vecinos = ContarVecinos(f, c);
                    // Reglas de Conway
                    if (Tablero[f, c])
                        nuevoTablero[f, c] = vecinos == 2 || vecinos == 3; // Supervivencia
                    else
                        nuevoTablero[f, c] = vecinos == 3; // Nacimiento
                }
            }
            Tablero = nuevoTablero;
        }

        private int ContarVecinos(int f, int c)
        {
            int conteo = 0;
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (i == 0 && j == 0) continue;
                    int nf = f + i, nc = c + j;
                    if (nf >= 0 && nf < Filas && nc >= 0 && nc < Columnas && Tablero[nf, nc])
                        conteo++;
                }
            }
            return conteo;
        }

    }
}
