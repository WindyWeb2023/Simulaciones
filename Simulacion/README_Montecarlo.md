# Simulador Montecarlo de Disponibilidad

## Descripción

Diseñado específicamente para los desafíos geográficos de la región del Beni, este proyecto utiliza el **Método de Montecarlo** para predecir la disponibilidad anual de enlaces de fibra y satélite. Mediante la generación de variables aleatorias basadas en la **Distribución de Poisson**, el simulador modela miles de escenarios de lluvias intensas y fallas físicas. El resultado es una herramienta de toma de decisiones en Blazor que entrega reportes de SLA (Service Level Agreement) realistas, permitiendo a las empresas de telecomunicaciones anticipar riesgos y garantizar la continuidad del servicio frente a factores climáticos extremos.

## Características

### 1. Método de Montecarlo

El simulador ejecuta miles de iteraciones (escenarios) para:
- Modelar la incertidumbre climática
- Calcular distribuciones de probabilidad de disponibilidad
- Determinar percentiles de rendimiento (5%, 95%)
- Estimar la probabilidad de cumplimiento SLA

### 2. Distribución de Poisson

Utiliza la distribución de Poisson para modelar:
- **Eventos climáticos extremos**: Lluvias intensas por mes
- **Parámetro λ (lambda)**: 2.5 eventos extremos promedio por mes
- **Algoritmo de Knuth**: Generación precisa de números Poisson

### 3. Factores de Risco Modelados

#### Climáticos
- **Lluvias intensas**: Basadas en datos históricos del Beni
- **Umbral crítico**: 50 mm/hora causa fallos
- **Variabilidad estacional**: Más eventos en temporada de lluvia (nov-mar)

#### Físicos
- **Corte de cables**: Probabilidad ajustada por temporada
- **Fallas de equipo**: Tiempos de recuperación variables
- **Vulnerabilidad por tipo**: Fibra más vulnerable que satélite

### 4. Tipos de Enlaces

#### Fibra Óptica
- **Disponibilidad base**: 99%
- **Vulnerabilidad lluvia**: 80% (alta)
- **Tiempo recuperación**: 4 horas
- **Costo anual**: $30,000 - $80,000

#### Satélite
- **Disponibilidad base**: 98.5%
- **Vulnerabilidad lluvia**: 30% (baja)
- **Tiempo recuperación**: 2 horas
- **Costo anual**: $20,000 - $50,000

## Estructura del Código

### Modelo (`Modelo/MontecarloModels.cs`)

Define las estructuras de datos fundamentales:

**EnlaceTelecomunicaciones**
- Propiedades del enlace (tipo, ubicación, longitud)
- Probabilidades de fallo (lluvia, físico)
- Tiempos de recuperación
- Costos anuales

**EventoClimatico**
- Intensidad de lluvia (mm/hora)
- Duración del evento
- Enlaces afectados

**ResultadoIteracion**
- Disponibilidad anual calculada
- Número de fallas
- Tiempo total de indisponibilidad
- Cumplimiento SLA

**ResultadoSimulacionMontecarlo**
- Estadísticas agregadas (media, desviación, percentiles)
- Probabilidad de cumplimiento SLA
- Análisis por tipo de enlace y mes

**ParametrosClimaticosBeni**
- Datos históricos de lluvia mensual
- Umbrales críticos
- Parámetro λ de Poisson

### Motor de Simulación (`Modelo/MotorMontecarlo.cs`)

Implementa la lógica del Método de Montecarlo:

**Generación de Variables Aleatorias**
- `GenerarPoisson(lambda)`: Algoritmo de Knuth
- `GenerarNormal(media, desviacion)`: Transformación Box-Muller

**Simulación de Eventos**
- `SimularEventosClimaticos(mes)`: Genera eventos de lluvia
- `SimularFallosFisicos(mes)`: Modela fallos físicos
- `EjecutarIteracion()`: Simula un año completo

**Análisis Estadístico**
- Cálculo de media y desviación estándar
- Determinación de percentiles (5%, 95%)
- Probabilidad de cumplimiento SLA
- Análisis por tipo y mes

**Generación de Reportes**
- `GenerarReporteSLA()`: Reporte estructurado
- Recomendaciones automáticas
- Indicadores de riesgo

### Interfaz de Usuario (`Components/Pages/DisponibilidadMontecarlo.razor`)

Página principal del simulador con:
- Panel de configuración (iteraciones, SLA, región)
- Gestión de enlaces (agregar fibra/satélite)
- Visualización de resultados en tiempo real
- Métricas detalladas (percentiles, fallas promedio)
- Análisis por tipo de enlace y mes
- Reporte SLA formateado

## Uso del Simulador

### 1. Configurar Parámetros

- **Número de Iteraciones**: 10,000 (más = mayor precisión)
- **SLA Objetivo**: 99.5% (ajustable según contrato)
- **Región**: Beni, Santa Cruz, o Pando

### 2. Configurar Enlaces

- **Enlaces Base**: Cargados automáticamente según región
- **Agregar Fibra**: Enlaces de fibra óptica adicionales
- **Agregar Satélite**: Enlaces satelitales redundantes
- **Restaurar**: Volver a configuración base

### 3. Ejecutar Simulación

Click en "Ejecutar Simulación" para:
- Generar 10,000 escenarios aleatorios
- Calcular estadísticas agregadas
- Determinar probabilidad de cumplimiento SLA
- Generar reporte detallado

### 4. Interpretar Resultados

#### Disponibilidad Promedio
- **> 99.5%**: ✅ Excelente
- **99.0% - 99.5%**: ⚠️ Aceptable
- **< 99.0%**: ❌ Riesgo

#### Percentiles
- **Percentil 5**: Peor 5% de escenarios (riesgo máximo)
- **Percentil 95**: Mejor 5% de escenarios (potencial máximo)

#### Probabilidad SLA
- **> 95%**: ✅ Alta confianza
- **90% - 95%**: ⚠️ Moderada confianza
- **< 90%**: ❌ Baja confianza

## Conceptos Clave

### Método de Montecarlo

Técnica computacional que utiliza muestreo aleatorio para obtener resultados numéricos. En este contexto:
- Genera miles de escenarios climáticos
- Cada escenario representa un año posible
- Agrega resultados para obtener distribuciones de probabilidad

### Distribución de Poisson

Modela el número de eventos en un intervalo de tiempo fijo:
- **λ (lambda)**: Promedio de eventos por intervalo
- **Adecuada para**: Eventos raros pero posibles
- **Aplicación**: Lluvias extremas por mes

### SLA (Service Level Agreement)

Acuerdo de nivel de servicio entre proveedor y cliente:
- **Disponibilidad objetivo**: Porcentaje de tiempo operativo
- **Penalizaciones**: Multas por incumplimiento
- **Reportes**: Evidencia de cumplimiento

### Disponibilidad

Porcentaje de tiempo que el servicio está operativo:
- **Cálculo**: 1 - (tiempo indisponible / tiempo total)
- **Anual**: 8,760 horas totales por año
- **Objetivo típico**: 99.5% (43.8 horas de downtime/año)

## Datos Climáticos del Beni

### Patrón de Lluvias

| Mes | Lluvia Promedio (mm) | Temporada |
|------|---------------------|-----------|
| Enero | 280 | Alta |
| Febrero | 250 | Alta |
| Marzo | 220 | Alta |
| Abril | 150 | Transición |
| Mayo | 80 | Baja |
| Junio | 40 | Baja |
| Julio | 30 | Mínima |
| Agosto | 35 | Mínima |
| Septiembre | 60 | Transición |
| Octubre | 120 | Transición |
| Noviembre | 180 | Alta |
| Diciembre | 240 | Alta |

### Temporada de Lluvias
- **Inicio**: Noviembre
- **Pico**: Enero-Marzo
- **Fin**: Abril
- **Impacto**: Mayor probabilidad de fallos

## Extensiones Posibles

1. **Más Regiones**: La Paz, Cochabamba, Tarija
2. **Otros Factores**: Terremotos, inundaciones, vandalismo
3. **Optimización de Costos**: Balancear costo vs disponibilidad
4. **Gráficos Interactivos**: Integración con Chart.js
5. **Exportación**: PDF, Excel de reportes
6. **Historial**: Guardar simulaciones anteriores
7. **Alertas**: Notificaciones de riesgo alto

## Requisitos Técnicos

- .NET 8.0
- Blazor Server
- Navegador moderno con soporte JavaScript

## Ejemplo de Resultado

```
=== REPORTE DE SLA - SIMULACIÓN MONTECARLO ===
Fecha: 2026-05-18 12:00:00
Iteraciones: 10,000

=== DISPONIBILIDAD ===
Disponibilidad Promedio: 99.234%
Desviación Estándar: 0.456%
Rango: 98.100% - 99.950%
Percentil 5 (Peor escenario): 98.500%
Percentil 95 (Mejor escenario): 99.800%

=== CUMPLIMIENTO SLA ===
Objetivo SLA: 99.50%
Probabilidad Cumplimiento: 87.50%
Estado: ⚠️ RIESGO

=== RECOMENDACIONES ===
⚠️ La probabilidad de cumplimiento SLA es baja.
Recomendaciones:
- Considerar redundancia de enlaces
- Implementar sistemas de protección climática
- Revisar tiempos de recuperación
```

## Licencia

Este simulador es un proyecto educativo para el estudio de disponibilidad de telecomunicaciones y análisis de riesgo climático.
