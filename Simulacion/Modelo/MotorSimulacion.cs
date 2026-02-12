using Microsoft.AspNetCore.Mvc;
using static Simulacion.Modelo.SimulacionModels;

namespace Simulacion.Modelo
{
    public class MotorSimulacion
    {
        public double Reloj { get; set; } = 0;

        public bool EstaOcupado { get; set; } = false;
        public Queue<Cliente> Fila { get; set; } = new Queue<Cliente>();
        public int ClientesAtendidos { get; set; } = 0;
        public List<string> Historial { get; set; } = new List<string>();
        public void RegistraEvento(string mensaje)
        {
            Historial.Insert(0, $"[{Reloj:F2}min]{mensaje}");
        }
    }
}
