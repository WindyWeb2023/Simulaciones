using System.Text;

namespace Simulacion.Modelo;

/// <summary>
/// Motor de simulación Montecarlo para disponibilidad de enlaces de telecomunicaciones
/// Utiliza distribución de Poisson para modelar eventos climáticos extremos
/// </summary>
public class MotorMontecarlo
{
    private List<EnlaceTelecomunicaciones> Enlaces { get; set; }
    private ParametrosClimaticosBeni ParametrosClima { get; set; }
    private ConfiguracionSLA ConfiguracionSLA { get; set; }
    private Random Random { get; set; }
    
    public MotorMontecarlo(
        List<EnlaceTelecomunicaciones> enlaces, 
        ParametrosClimaticosBeni parametros,
        ConfiguracionSLA sla)
    {
        Enlaces = enlaces;
        ParametrosClima = parametros;
        ConfiguracionSLA = sla;
        Random = new Random();
    }
    
    /// <summary>
    /// Genera un número aleatorio siguiendo la distribución de Poisson
    /// </summary>
    /// <param name="lambda">Parámetro lambda (promedio de eventos)</param>
    /// <returns>Número de eventos</returns>
    private int GenerarPoisson(double lambda)
    {
        // Algoritmo de Knuth para distribución de Poisson
        double L = Math.Exp(-lambda);
        double p = 1.0;
        int k = 0;
        
        do
        {
            k++;
            p *= Random.NextDouble();
        } while (p > L);
        
        return k - 1;
    }
    
    /// <summary>
    /// Genera un número aleatorio con distribución normal (Box-Muller)
    /// </summary>
    /// <param name="media">Media</param>
    /// <param name="desviacion">Desviación estándar</param>
    /// <returns>Número aleatorio normal</returns>
    private double GenerarNormal(double media, double desviacion)
    {
        double u1 = Random.NextDouble();
        double u2 = Random.NextDouble();
        double z = Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2);
        return media + desviacion * z;
    }
    
    /// <summary>
    /// Simula eventos climáticos para un mes específico
    /// </summary>
    /// <param name="mes">Mes (1-12)</param>
    /// <returns>Lista de eventos climáticos</returns>
    private List<EventoClimatico> SimularEventosClimaticos(int mes)
    {
        var eventos = new List<EventoClimatico>();
        
        // Número de eventos extremos usando Poisson
        int numeroEventos = GenerarPoisson(ParametrosClima.LambdaPoisson);
        
        for (int i = 0; i < numeroEventos; i++)
        {
            // Intensidad de lluvia basada en promedio mensual con variación
            double lluviaBase = ParametrosClima.LluviaPromedioMensual[mes];
            double intensidad = GenerarNormal(lluviaBase / 30, lluviaBase / 10); // mm/hora
            intensidad = Math.Max(0, intensidad); // No negativa
            
            // Duración del evento (horas)
            double duracion = GenerarNormal(3, 2); // Promedio 3 horas
            duracion = Math.Max(0.5, duracion); // Mínimo 30 minutos
            
            var evento = new EventoClimatico
            {
                Mes = mes,
                IntensidadLluvia = intensidad,
                DuracionHoras = duracion,
                CausaFallo = intensidad > ParametrosClima.UmbralLluviaCritica
            };
            
            // Determinar enlaces afectados
            if (evento.CausaFallo)
            {
                foreach (var enlace in Enlaces)
                {
                    // Los enlaces de fibra son más vulnerables a lluvias intensas
                    double vulnerabilidad = enlace.Tipo == TipoEnlace.FibraOptica ? 0.8 : 0.3;
                    
                    if (Random.NextDouble() < vulnerabilidad)
                    {
                        evento.EnlacesAfectados.Add(enlace.Id);
                    }
                }
            }
            
            eventos.Add(evento);
        }
        
        return eventos;
    }
    
    /// <summary>
    /// Simula fallos físicos (corte de cables, fallas de equipo)
    /// </summary>
    /// <param name="mes">Mes del año</param>
    /// <returns>Lista de enlaces con fallos físicos</returns>
    private List<int> SimularFallosFisicos(int mes)
    {
        var enlacesFallidos = new List<int>();
        
        // En temporada de lluvia (noviembre-marzo), más probabilidad de fallos físicos
        double factorTemporada = (mes >= 11 || mes <= 3) ? 1.5 : 1.0;
        
        foreach (var enlace in Enlaces)
        {
            // Probabilidad de fallo físico ajustada por temporada
            double probabilidad = enlace.ProbabilidadFalloFisico * factorTemporada;
            
            if (Random.NextDouble() < probabilidad)
            {
                enlacesFallidos.Add(enlace.Id);
            }
        }
        
        return enlacesFallidos;
    }
    
    /// <summary>
    /// Ejecuta una iteración de simulación para un año completo
    /// </summary>
    /// <param name="numeroIteracion">Número de iteración</param>
    /// <returns>Resultado de la iteración</returns>
    private ResultadoIteracion EjecutarIteracion(int numeroIteracion)
    {
        var resultado = new ResultadoIteracion
        {
            NumeroIteracion = numeroIteracion,
            EnlacesFallidos = new List<int>()
        };
        
        double horasTotalesAnio = 8760; // 24 horas * 365 días
        double horasIndisponibilidad = 0;
        int totalFallas = 0;
        
        // Simular mes por mes
        for (int mes = 1; mes <= 12; mes++)
        {
            // Simular eventos climáticos
            var eventosClima = SimularEventosClimaticos(mes);
            
            // Simular fallos físicos
            var fallosFisicos = SimularFallosFisicos(mes);
            
            // Procesar eventos climáticos que causan fallos
            foreach (var evento in eventosClima.Where(e => e.CausaFallo))
            {
                foreach (var enlaceId in evento.EnlacesAfectados)
                {
                    var enlace = Enlaces.FirstOrDefault(e => e.Id == enlaceId);
                    if (enlace != null)
                    {
                        // Tiempo de indisponibilidad = duración del evento + tiempo de recuperación
                        double tiempoFallo = evento.DuracionHoras + enlace.TiempoRecuperacionHoras;
                        horasIndisponibilidad += tiempoFallo;
                        totalFallas++;
                        
                        if (!resultado.EnlacesFallidos.Contains(enlaceId))
                        {
                            resultado.EnlacesFallidos.Add(enlaceId);
                        }
                    }
                }
            }
            
            // Procesar fallos físicos
            foreach (var enlaceId in fallosFisicos)
            {
                var enlace = Enlaces.FirstOrDefault(e => e.Id == enlaceId);
                if (enlace != null)
                {
                    double tiempoFallo = enlace.TiempoRecuperacionHoras;
                    horasIndisponibilidad += tiempoFallo;
                    totalFallas++;
                    
                    if (!resultado.EnlacesFallidos.Contains(enlaceId))
                    {
                        resultado.EnlacesFallidos.Add(enlaceId);
                    }
                }
            }
        }
        
        // Calcular disponibilidad anual
        resultado.DisponibilidadAnual = 1 - (horasIndisponibilidad / horasTotalesAnio);
        resultado.TiempoTotalIndisponibilidadHoras = horasIndisponibilidad;
        resultado.NumeroFallas = totalFallas;
        resultado.CumpleSLA = resultado.DisponibilidadAnual >= ConfiguracionSLA.DisponibilidadObjetivo;
        
        return resultado;
    }
    
    /// <summary>
    /// Ejecuta la simulación Montecarlo completa
    /// </summary>
    /// <param name="numeroIteraciones">Número de iteraciones (escenarios)</param>
    /// <returns>Resultado agregado de la simulación</returns>
    public ResultadoSimulacionMontecarlo EjecutarSimulacion(int numeroIteraciones = 10000)
    {
        var resultados = new List<ResultadoIteracion>();
        
        // Ejecutar todas las iteraciones
        for (int i = 0; i < numeroIteraciones; i++)
        {
            var resultado = EjecutarIteracion(i + 1);
            resultados.Add(resultado);
        }
        
        // Calcular estadísticas agregadas
        var resultadoFinal = new ResultadoSimulacionMontecarlo
        {
            NumeroIteraciones = numeroIteraciones,
            FechaEjecucion = DateTime.Now
        };
        
        // Disponibilidad promedio
        resultadoFinal.DisponibilidadPromedio = resultados.Average(r => r.DisponibilidadAnual);
        
        // Desviación estándar
        double varianza = resultados.Sum(r => Math.Pow(r.DisponibilidadAnual - resultadoFinal.DisponibilidadPromedio, 2));
        resultadoFinal.DesviacionEstandar = Math.Sqrt(varianza / numeroIteraciones);
        
        // Mínimo y máximo
        resultadoFinal.DisponibilidadMinima = resultados.Min(r => r.DisponibilidadAnual);
        resultadoFinal.DisponibilidadMaxima = resultados.Max(r => r.DisponibilidadAnual);
        
        // Percentiles
        var ordenados = resultados.OrderBy(r => r.DisponibilidadAnual).ToList();
        resultadoFinal.Percentil5 = ordenados[(int)(numeroIteraciones * 0.05)].DisponibilidadAnual;
        resultadoFinal.Percentil95 = ordenados[(int)(numeroIteraciones * 0.95)].DisponibilidadAnual;
        
        // Probabilidad de cumplimiento SLA
        resultadoFinal.ProbabilidadCumplimientoSLA = 
            (double)resultados.Count(r => r.CumpleSLA) / numeroIteraciones;
        
        // Tiempo promedio de indisponibilidad
        resultadoFinal.TiempoIndisponibilidadPromedioHoras = 
            resultados.Average(r => r.TiempoTotalIndisponibilidadHoras);
        
        // Número promedio de fallas
        resultadoFinal.NumeroFallasPromedio = 
            (int)resultados.Average(r => r.NumeroFallas);
        
        // Análisis por tipo de enlace
        resultadoFinal.DisponibilidadPorTipo[TipoEnlace.FibraOptica] = 
            CalcularDisponibilidadPorTipo(resultados, TipoEnlace.FibraOptica);
        resultadoFinal.DisponibilidadPorTipo[TipoEnlace.Satelite] = 
            CalcularDisponibilidadPorTipo(resultados, TipoEnlace.Satelite);
        
        // Análisis por mes
        for (int mes = 1; mes <= 12; mes++)
        {
            resultadoFinal.DisponibilidadPorMes[mes] = 
                CalcularDisponibilidadPorMes(resultados, mes);
        }
        
        return resultadoFinal;
    }
    
    /// <summary>
    /// Calcula la disponibilidad promedio por tipo de enlace
    /// </summary>
    private double CalcularDisponibilidadPorTipo(List<ResultadoIteracion> resultados, TipoEnlace tipo)
    {
        // Simplificación: Ajustar disponibilidad base según vulnerabilidad
        var enlacesTipo = Enlaces.Where(e => e.Tipo == tipo).ToList();
        if (!enlacesTipo.Any()) return 0;
        
        double disponibilidadBase = enlacesTipo.Average(e => e.DisponibilidadBase);
        double factorAjuste = tipo == TipoEnlace.FibraOptica ? 0.98 : 0.99; // Satélite más resistente
        
        return disponibilidadBase * factorAjuste;
    }
    
    /// <summary>
    /// Calcula la disponibilidad promedio por mes
    /// </summary>
    private double CalcularDisponibilidadPorMes(List<ResultadoIteracion> resultados, int mes)
    {
        // Ajustar según lluvia promedio del mes
        double lluvia = ParametrosClima.LluviaPromedioMensual[mes];
        double factorLluvia = 1 - (lluvia / 10000); // Más lluvia = menos disponibilidad
        
        return 0.99 * factorLluvia; // Base 99% ajustada por lluvia
    }
    
    /// <summary>
    /// Genera un reporte de SLA
    /// </summary>
    public string GenerarReporteSLA(ResultadoSimulacionMontecarlo resultado)
    {
        StringBuilder reporte = new StringBuilder();
        
        reporte.AppendLine("=== REPORTE DE SLA - SIMULACIÓN MONTECARLO ===");
        reporte.AppendLine($"Fecha: {resultado.FechaEjecucion:yyyy-MM-dd HH:mm:ss}");
        reporte.AppendLine($"Iteraciones: {resultado.NumeroIteraciones:N0}");
        reporte.AppendLine();
        
        reporte.AppendLine("=== DISPONIBILIDAD ===");
        reporte.AppendLine($"Disponibilidad Promedio: {(resultado.DisponibilidadPromedio * 100):F3}%");
        reporte.AppendLine($"Desviación Estándar: {(resultado.DesviacionEstandar * 100):F3}%");
        reporte.AppendLine($"Rango: {(resultado.DisponibilidadMinima * 100):F3}% - {(resultado.DisponibilidadMaxima * 100):F3}%");
        reporte.AppendLine($"Percentil 5 (Peor escenario): {(resultado.Percentil5 * 100):F3}%");
        reporte.AppendLine($"Percentil 95 (Mejor escenario): {(resultado.Percentil95 * 100):F3}%");
        reporte.AppendLine();
        
        reporte.AppendLine("=== CUMPLIMIENTO SLA ===");
        reporte.AppendLine($"Objetivo SLA: {(ConfiguracionSLA.DisponibilidadObjetivo * 100):F2}%");
        reporte.AppendLine($"Probabilidad Cumplimiento: {(resultado.ProbabilidadCumplimientoSLA * 100):F2}%");
        reporte.AppendLine($"Estado: {(resultado.ProbabilidadCumplimientoSLA >= 0.95 ? "✅ APROBADO" : "⚠️ RIESGO")}");
        reporte.AppendLine();
        
        reporte.AppendLine("=== MÉTRICAS DE FALLOS ===");
        reporte.AppendLine($"Fallas Promedio: {resultado.NumeroFallasPromedio:N0} por año");
        reporte.AppendLine($"Indisponibilidad Promedio: {resultado.TiempoIndisponibilidadPromedioHoras:F2} horas/año");
        reporte.AppendLine();
        
        reporte.AppendLine("=== ANÁLISIS POR TIPO DE ENLACE ===");
        foreach (var tipo in resultado.DisponibilidadPorTipo)
        {
            reporte.AppendLine($"{tipo.Key}: {(tipo.Value * 100):F3}%");
        }
        reporte.AppendLine();
        
        reporte.AppendLine("=== RECOMENDACIONES ===");
        if (resultado.ProbabilidadCumplimientoSLA < 0.95)
        {
            reporte.AppendLine("⚠️ La probabilidad de cumplimiento SLA es baja.");
            reporte.AppendLine("Recomendaciones:");
            reporte.AppendLine("- Considerar redundancia de enlaces");
            reporte.AppendLine("- Implementar sistemas de protección climática");
            reporte.AppendLine("- Revisar tiempos de recuperación");
        }
        else
        {
            reporte.AppendLine("✅ La configuración actual cumple con los objetivos de SLA.");
            reporte.AppendLine("Mantener monitoreo continuo.");
        }
        
        return reporte.ToString();
    }
}
