namespace Simulacion.Modelo;

/// <summary>
/// Representa un router en la topología de red
/// </summary>
public class RouterRed
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public double X { get; set; }  // Posición X en canvas
    public double Y { get; set; }  // Posición Y en canvas
    public Dictionary<int, int> TablaEnrutamiento { get; set; } = new(); // Destino -> Siguiente salto
    public Dictionary<int, double> Metricas { get; set; } = new(); // Destino -> Métrica
    public bool EstaActivo { get; set; } = true;
    
    /// <summary>
    /// Estado de convergencia del router
    /// </summary>
    public bool EstaConvergado { get; set; }
    
    /// <summary>
    /// Tiempo en milisegundos que tardó en converger
    /// </summary>
    public double TiempoConvergencia { get; set; }
}

/// <summary>
/// Representa un enlace entre dos routers
/// </summary>
public class Enlace
{
    public int Id { get; set; }
    public int RouterOrigenId { get; set; }
    public int RouterDestinoId { get; set; }
    public double AnchoBanda { get; set; } = 1000; // en Kbps
    public double Retardo { get; set; } = 10; // en milisegundos
    public double Costo { get; set; } // Calculado según protocolo
    public bool EstaActivo { get; set; } = true;
    
    /// <summary>
    /// Calcula el costo OSPF (basado en ancho de banda)
    /// </summary>
    public double CalcularCostoOSPF()
    {
        // OSPF usa: 10^8 / ancho_banda (en bps)
        double anchoBandaBps = AnchoBanda * 1000;
        return Math.Ceiling(100_000_000 / anchoBandaBps);
    }
    
    /// <summary>
    /// Calcula la métrica compuesta EIGRP
    /// </summary>
    public double CalcularMetricaEIGRP()
    {
        // EIGRP usa: K1*ancho_banda + K2*retardo + K3*confiabilidad + K5*carga
        // Simplificamos: ancho_banda + retardo
        double anchoBandaInverso = 10_000_000 / AnchoBanda; // escala inversa
        return anchoBandaInverso + Retardo * 256; // retardo en unidades de 256
    }
}

/// <summary>
/// Tipos de protocolos de enrutamiento soportados
/// </summary>
public enum TipoProtocolo
{
    EIGRP,
    OSPF
}

/// <summary>
/// Evento en el simulador de eventos discretos
/// </summary>
public class EventoSimulacion
{
    public double Tiempo { get; set; } // Tiempo en milisegundos
    public string Tipo { get; set; } = string.Empty; // "FALLA_ENLACE", "RECUPERACION_ENLACE", "ACTUALIZACION"
    public int RouterId { get; set; }
    public int? EnlaceId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
}

/// <summary>
/// Resultado de una simulación para análisis estadístico
/// </summary>
public class ResultadoSimulacion
{
    public TipoProtocolo Protocolo { get; set; }
    public double TiempoConvergenciaTotal { get; set; } // en milisegundos
    public int NumeroPaquetesIntercambiados { get; set; }
    public int NumeroEventosProcesados { get; set; }
    public DateTime FechaEjecucion { get; set; }
    public string Topologia { get; set; } = string.Empty;
}

/// <summary>
/// Estadísticas comparativas entre protocolos
/// </summary>
public class EstadisticasComparativas
{
    public double MediaEIGRP { get; set; }
    public double MediaOSPF { get; set; }
    public double VarianzaEIGRP { get; set; }
    public double VarianzaOSPF { get; set; }
    public double DesviacionEstandarEIGRP { get; set; }
    public double DesviacionEstandarOSPF { get; set; }
    public double ValorT { get; set; } // Valor t de prueba t-student
    public bool DiferenciaSignificativa { get; set; }
    public string Conclusion { get; set; } = string.Empty;
}
