namespace Simulacion.Modelo
{
    public class SimulacionModels
    {
        public class Cliente
        {
              public int Id { get; set; }
              public double TiempoLlegada { get; set; }

        }

        public class Cajero
        {
            public int Id { get; set; }
            public bool EstaOcupado { get; set; }
             
        }

        public class GeneradorAleatorio
        {
            private Random _rng = new Random();
            public double ProximoTiempo(double tasaPorMinuto)
            {
                double u = _rng.NextDouble();
                return -Math.Log(1-u) / tasaPorMinuto;
            }

        }
    }
}
