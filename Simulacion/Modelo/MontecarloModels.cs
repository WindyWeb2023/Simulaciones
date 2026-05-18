namespace Simulacion.Modelo;

/// <summary>
/// Tipo de enlace de telecomunicaciones
/// </summary>
public enum TipoEnlace
{
    FibraOptica,
    Satelite
}

/// <summary>
/// Representa un enlace de telecomunicaciones en la región del Beni
/// </summary>
public class EnlaceTelecomunicaciones
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public TipoEnlace Tipo { get; set; }
    public string Ubicacion { get; set; } = string.Empty; // Ej: "Trinidad", "Riberalta"
    public double LongitudKm { get; set; } // Longitud del enlace en km
    public double DisponibilidadBase { get; set; } // Disponibilidad base (0-1)
    public double CostoAnual { get; set; } // Costo anual en USD
    
    /// <summary>
    /// Probabilidad de fallo por lluvia intensa (basada en datos históricos)
    /// </summary>
    public double ProbabilidadFalloLluvia { get; set; }
    
    /// <summary>
    /// Probabilidad de fallo por factores físicos (corte de cable, etc.)
    /// </summary>
    public double ProbabilidadFalloFisico { get; set; }
    
    /// <summary>
    /// Tiempo promedio de recuperación en horas
    /// </summary>
    public double TiempoRecuperacionHoras { get; set; }
}

/// <summary>
/// Evento climático simulado
/// </summary>
public class EventoClimatico
{
    public int Mes { get; set; } // 1-12
    public double IntensidadLluvia { get; set; } // mm/hora
    public double DuracionHoras { get; set; }
    public bool CausaFallo { get; set; }
    public List<int> EnlacesAfectados { get; set; } = new();
}

/// <summary>
/// Resultado de una iteración de simulación Montecarlo
/// </summary>
public class ResultadoIteracion
{
    public int NumeroIteracion { get; set; }
    public double DisponibilidadAnual { get; set; } // 0-1
    public int NumeroFallas { get; set; }
    public double TiempoTotalIndisponibilidadHoras { get; set; }
    public bool CumpleSLA { get; set; }
    public List<int> EnlacesFallidos { get; set; } = new();
}

/// <summary>
/// Resultado agregado de la simulación Montecarlo
/// </summary>
public class ResultadoSimulacionMontecarlo
{
    public int NumeroIteraciones { get; set; }
    public double DisponibilidadPromedio { get; set; }
    public double DesviacionEstandar { get; set; }
    public double DisponibilidadMinima { get; set; }
    public double DisponibilidadMaxima { get; set; }
    public double Percentil5 { get; set; } // Peor 5% de escenarios
    public double Percentil95 { get; set; } // Mejor 5% de escenarios
    public double ProbabilidadCumplimientoSLA { get; set; } // Probabilidad de cumplir SLA del 99.5%
    public double TiempoIndisponibilidadPromedioHoras { get; set; }
    public int NumeroFallasPromedio { get; set; }
    public DateTime FechaEjecucion { get; set; }
    
    /// <summary>
    /// Análisis por tipo de enlace
    /// </summary>
    public Dictionary<TipoEnlace, double> DisponibilidadPorTipo { get; set; } = new();
    
    /// <summary>
    /// Análisis por mes
    /// </summary>
    public Dictionary<int, double> DisponibilidadPorMes { get; set; } = new();
}

/// <summary>
/// Configuración del SLA (Service Level Agreement)
/// </summary>
public class ConfiguracionSLA
{
    public double DisponibilidadObjetivo { get; set; } = 0.995; // 99.5%
    public string Periodo { get; set; } = "Anual";
    public double PenalizacionPorcentaje { get; set; } = 0.1; // 10% del costo mensual
    public string Descripcion { get; set; } = "SLA Estándar para Telecomunicaciones";
}

/// <summary>
/// Parámetros climáticos de la región del Beni
/// </summary>
public class ParametrosClimaticosBeni
{
    /// <summary>
    /// Promedio de lluvia mensual en mm (datos históricos)
    /// </summary>
    public Dictionary<int, double> LluviaPromedioMensual { get; set; } = new()
    {
        {1, 280},   // Enero
        {2, 250},   // Febrero
        {3, 220},   // Marzo
        {4, 150},   // Abril
        {5, 80},    // Mayo
        {6, 40},    // Junio
        {7, 30},    // Julio
        {8, 35},    // Agosto
        {9, 60},    // Septiembre
        {10, 120},  // Octubre
        {11, 180},  // Noviembre
        {12, 240}   // Diciembre
    };
    
    /// <summary>
    /// Factor de intensidad de lluvia que causa fallos (mm/hora)
    /// </summary>
    public double UmbralLluviaCritica { get; set; } = 50; // mm/hora
    
    /// <summary>
    /// Parámetro lambda para distribución de Poisson (eventos por mes)
    /// </summary>
    public double LambdaPoisson { get; set; } = 2.5; // Promedio de eventos extremos por mes
}
