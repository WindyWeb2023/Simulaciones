namespace Simulacion.Modelo;

/// <summary>
/// Motor de simulación de eventos discretos para redes
/// Permite simular fallos, recuperaciones y actualizaciones en tiempo controlado
/// </summary>
public class SimuladorEventos
{
    private List<RouterRed> Routers { get; set; }
    private List<Enlace> Enlaces { get; set; }
    private PriorityQueue<EventoSimulacion, double> ColaEventos { get; set; }
    private double TiempoActual { get; set; }
    private List<EventoSimulacion> HistorialEventos { get; set; }
    private Random Random { get; set; }
    
    public SimuladorEventos(List<RouterRed> routers, List<Enlace> enlaces)
    {
        Routers = routers;
        Enlaces = enlaces;
        ColaEventos = new PriorityQueue<EventoSimulacion, double>();
        TiempoActual = 0;
        HistorialEventos = new List<EventoSimulacion>();
        Random = new Random();
    }
    
    /// <summary>
    /// Agrega un evento a la cola de simulación
    /// </summary>
    public void AgregarEvento(double tiempo, string tipo, int routerId, int? enlaceId, string descripcion)
    {
        var evento = new EventoSimulacion
        {
            Tiempo = tiempo,
            Tipo = tipo,
            RouterId = routerId,
            EnlaceId = enlaceId,
            Descripcion = descripcion
        };
        ColaEventos.Enqueue(evento, tiempo);
    }
    
    /// <summary>
    /// Ejecuta la simulación hasta que no haya más eventos
    /// </summary>
    public List<EventoSimulacion> EjecutarSimulacion()
    {
        HistorialEventos.Clear();
        TiempoActual = 0;
        
        while (ColaEventos.Count > 0)
        {
            ColaEventos.TryDequeue(out var evento, out var tiempo);
            TiempoActual = tiempo;
            
            ProcesarEvento(evento);
            HistorialEventos.Add(evento);
        }
        
        return HistorialEventos;
    }
    
    /// <summary>
    /// Procesa un evento individual
    /// </summary>
    private void ProcesarEvento(EventoSimulacion evento)
    {
        switch (evento.Tipo)
        {
            case "FALLA_ENLACE":
                ProcesarFallaEnlace(evento);
                break;
            case "RECUPERACION_ENLACE":
                ProcesarRecuperacionEnlace(evento);
                break;
            case "ACTUALIZACION":
                ProcesarActualizacion(evento);
                break;
        }
    }
    
    private void ProcesarFallaEnlace(EventoSimulacion evento)
    {
        if (evento.EnlaceId.HasValue)
        {
            var enlace = Enlaces.FirstOrDefault(e => e.Id == evento.EnlaceId.Value);
            if (enlace != null)
            {
                enlace.EstaActivo = false;
                Console.WriteLine($"[Tiempo {TiempoActual}ms] Enlace {enlace.Id} falló");
            }
        }
    }
    
    private void ProcesarRecuperacionEnlace(EventoSimulacion evento)
    {
        if (evento.EnlaceId.HasValue)
        {
            var enlace = Enlaces.FirstOrDefault(e => e.Id == evento.EnlaceId.Value);
            if (enlace != null)
            {
                enlace.EstaActivo = true;
                Console.WriteLine($"[Tiempo {TiempoActual}ms] Enlace {enlace.Id} se recuperó");
            }
        }
    }
    
    private void ProcesarActualizacion(EventoSimulacion evento)
    {
        var router = Routers.FirstOrDefault(r => r.Id == evento.RouterId);
        if (router != null)
        {
            Console.WriteLine($"[Tiempo {TiempoActual}ms] Router {router.Nombre} actualizó su tabla");
        }
    }
    
    /// <summary>
    /// Genera un escenario de fallo aleatorio
    /// </summary>
    public void GenerarEscenarioFalla(double tiempoInicio, int numeroFallos)
    {
        for (int i = 0; i < numeroFallos; i++)
        {
            var enlaceAleatorio = Enlaces[Random.Next(Enlaces.Count)];
            double tiempoFalla = tiempoInicio + Random.Next(100, 500);
            
            AgregarEvento(tiempoFalla, "FALLA_ENLACE", 0, enlaceAleatorio.Id, 
                $"Falla del enlace {enlaceAleatorio.Id}");
            
            // Recuperación después de un tiempo aleatorio
            double tiempoRecuperacion = tiempoFalla + Random.Next(500, 2000);
            AgregarEvento(tiempoRecuperacion, "RECUPERACION_ENLACE", 0, enlaceAleatorio.Id,
                $"Recuperación del enlace {enlaceAleatorio.Id}");
        }
    }
    
    /// <summary>
    /// Obtiene el tiempo actual de simulación
    /// </summary>
    public double ObtenerTiempoActual() => TiempoActual;
    
    /// <summary>
    /// Reinicia el simulador
    /// </summary>
    public void Reiniciar()
    {
        ColaEventos.Clear();
        HistorialEventos.Clear();
        TiempoActual = 0;
        
        // Restaurar estado de enlaces
        foreach (var enlace in Enlaces)
        {
            enlace.EstaActivo = true;
        }
    }
}

/// <summary>
/// Motor de análisis estadístico para comparar protocolos
/// Implementa pruebas t-student y análisis de varianza
/// </summary>
public class AnalizadorEstadistico
{
    private List<ResultadoSimulacion> Resultados { get; set; }
    
    public AnalizadorEstadistico()
    {
        Resultados = new List<ResultadoSimulacion>();
    }
    
    /// <summary>
    /// Agrega un resultado de simulación
    /// </summary>
    public void AgregarResultado(ResultadoSimulacion resultado)
    {
        Resultados.Add(resultado);
    }
    
    /// <summary>
    /// Calcula estadísticas comparativas entre EIGRP y OSPF
    /// </summary>
    public EstadisticasComparativas CalcularEstadisticas()
    {
        var resultadosEIGRP = Resultados.Where(r => r.Protocolo == TipoProtocolo.EIGRP)
            .Select(r => r.TiempoConvergenciaTotal).ToList();
        var resultadosOSPF = Resultados.Where(r => r.Protocolo == TipoProtocolo.OSPF)
            .Select(r => r.TiempoConvergenciaTotal).ToList();
        
        if (resultadosEIGRP.Count == 0 || resultadosOSPF.Count == 0)
        {
            return new EstadisticasComparativas
            {
                Conclusion = "No hay suficientes datos para calcular estadísticas"
            };
        }
        
        var estadisticas = new EstadisticasComparativas();
        
        // Calcular medias
        estadisticas.MediaEIGRP = resultadosEIGRP.Average();
        estadisticas.MediaOSPF = resultadosOSPF.Average();
        
        // Calcular varianzas
        estadisticas.VarianzaEIGRP = CalcularVarianza(resultadosEIGRP, estadisticas.MediaEIGRP);
        estadisticas.VarianzaOSPF = CalcularVarianza(resultadosOSPF, estadisticas.MediaOSPF);
        
        // Calcular desviaciones estándar
        estadisticas.DesviacionEstandarEIGRP = Math.Sqrt(estadisticas.VarianzaEIGRP);
        estadisticas.DesviacionEstandarOSPF = Math.Sqrt(estadisticas.VarianzaOSPF);
        
        // Prueba t-student para comparar medias
        estadisticas.ValorT = CalcularPruebaT(resultadosEIGRP, resultadosOSPF);
        
        // Determinar si la diferencia es significativa (α = 0.05, grados de libertad aproximados)
        double valorCritico = 2.0; // Valor crítico aproximado para α=0.05
        estadisticas.DiferenciaSignificativa = Math.Abs(estadisticas.ValorT) > valorCritico;
        
        // Generar conclusión
        estadisticas.Conclusion = GenerarConclusion(estadisticas);
        
        return estadisticas;
    }
    
    private double CalcularVarianza(List<double> datos, double media)
    {
        if (datos.Count < 2) return 0;
        
        double sumaCuadrados = datos.Sum(d => Math.Pow(d - media, 2));
        return sumaCuadrados / (datos.Count - 1);
    }
    
    /// <summary>
    /// Calcula el valor t de la prueba t-student (dos muestras)
    /// </summary>
    private double CalcularPruebaT(List<double> muestra1, List<double> muestra2)
    {
        double media1 = muestra1.Average();
        double media2 = muestra2.Average();
        
        double varianza1 = CalcularVarianza(muestra1, media1);
        double varianza2 = CalcularVarianza(muestra2, media2);
        
        int n1 = muestra1.Count;
        int n2 = muestra2.Count;
        
        // Error estándar combinado
        double errorEstandar = Math.Sqrt((varianza1 / n1) + (varianza2 / n2));
        
        if (errorEstandar == 0) return 0;
        
        return (media1 - media2) / errorEstandar;
    }
    
    private string GenerarConclusion(EstadisticasComparativas estadisticas)
    {
        string ganador = estadisticas.MediaEIGRP < estadisticas.MediaOSPF ? "EIGRP" : "OSPF";
        double diferencia = Math.Abs(estadisticas.MediaEIGRP - estadisticas.MediaOSPF);
        double porcentaje = (diferencia / Math.Max(estadisticas.MediaEIGRP, estadisticas.MediaOSPF)) * 100;
        
        if (estadisticas.DiferenciaSignificativa)
        {
            return $"{ganador} converge un {porcentaje:F1}% más rápido en promedio. " +
                   $"La diferencia es estadísticamente significativa (t={estadisticas.ValorT:F2}).";
        }
        else
        {
            return $"No hay diferencia estadísticamente significativa entre EIGRP y OSPF. " +
                   $"{ganador} es ligeramente más rápido ({porcentaje:F1}% de diferencia).";
        }
    }
    
    /// <summary>
    /// Limpia todos los resultados
    /// </summary>
    public void LimpiarResultados()
    {
        Resultados.Clear();
    }
}
