# Simulador de Convergencia EIGRP/OSPF

## Descripción

Este simulador interactivo permite explorar el comportamiento crítico de los protocolos de enrutamiento dinámico mediante un **Enfoque Orientado a Eventos**. Desarrollado en Blazor, el sistema permite a los ingenieros modelar topologías complejas y observar en "cámara lenta" cómo algoritmos como DUAL (EIGRP) reaccionan ante la caída de enlaces.

El sistema integra **validación estadística** mediante pruebas de medias y varianzas para comparar científicamente si OSPF o EIGRP ofrecen una mejor convergencia bajo escenarios de tráfico específicos, transformando la teoría de redes en datos medibles.

## Características

### 1. Protocolos Implementados

#### EIGRP (Enhanced Interior Gateway Routing Protocol)
- **Algoritmo**: DUAL (Diffusing Update Algorithm)
- **Métrica**: Compuesta (ancho de banda + retardo)
- **Ventaja**: Convergencia más rápida mediante sucesores factibles
- **Implementación**: `ProtocoloEIGRP.cs`

#### OSPF (Open Shortest Path First)
- **Algoritmo**: Dijkstra (Shortest Path First)
- **Métrica**: Costo basado en ancho de banda (10^8 / ancho_banda)
- **Ventaja**: Escalabilidad en redes grandes
- **Implementación**: `ProtocoloOSPF.cs`

### 2. Topologías Soportadas

- **Lineal**: 5 routers conectados en serie
- **Estrella**: 1 router central con 5 periféricos
- **Malla Parcial**: 6 routers con redundancia
- **Anillo**: 6 routers en topología circular

### 3. Análisis Estadístico

El simulador implementa pruebas estadísticas rigurosas:

- **Media**: Tiempo promedio de convergencia
- **Varianza**: Variabilidad en los tiempos de convergencia
- **Desviación Estándar**: Dispersión de los datos
- **Prueba t-student**: Determina si la diferencia entre protocolos es estadísticamente significativa

## Estructura del Código

### Modelo (`Modelo/`)

#### `RedModels.cs`
Define las estructuras de datos fundamentales:
- `Router`: Representa un dispositivo de red con tabla de enrutamiento
- `Enlace`: Conexión entre routers con métricas calculables
- `TipoProtocolo`: Enumeración de protocolos soportados
- `EventoSimulacion`: Evento en el simulador de eventos discretos
- `ResultadoSimulacion`: Datos de una ejecución para análisis
- `EstadisticasComparativas`: Resultados de pruebas estadísticas

#### `ProtocolosEnrutamiento.cs`
Implementa la lógica de los protocolos:

**Clase Base**: `ProtocoloEnrutamiento`
- Métodos comunes para ambos protocolos
- Gestión de vecinos y costos

**ProtocoloOSPF**:
- `CalcularRutas()`: Implementa algoritmo de Dijkstra
- `SimularConvergencia()`: Simula proceso de convergencia OSPF
- Tiempos: Detección (10-25ms) + Propagación LSA (5-20ms) + Recálculo SPF (10-30ms)

**ProtocoloEIGRP**:
- `CalcularRutas()`: Implementa algoritmo DUAL simplificado
- `SimularConvergencia()`: Simula proceso de convergencia EIGRP
- Tiempos: Detección (2-8ms) + Convergencia local (1-5ms) o QUERY/REPLY (5-15ms cada uno)

#### `SimuladorEventos.cs`
Motor de simulación de eventos discretos:

**SimuladorEventos**:
- Cola de prioridad para eventos temporizados
- Procesamiento de fallos y recuperaciones
- Generación de escenarios aleatorios

**AnalizadorEstadistico**:
- Cálculo de medias y varianzas
- Prueba t-student para dos muestras
- Generación de conclusiones estadísticas

### Interfaz de Usuario (`Components/Pages/ConvergenciaRed.razor`)

Página principal del simulador con:
- Canvas interactivo para visualización de topología
- Panel de control para configuración
- Visualización de resultados en tiempo real
- Tabla de historial de simulaciones
- Panel de análisis estadístico

### JavaScript (`Components/App.razor`)

Funciones JavaScript para renderizado:
- `dibujarRed()`: Dibuja topología en canvas
- Visualización de routers (verde=activo, rojo=inactivo)
- Visualización de enlaces (azul=activo, gris=inactivo)
- Indicadores de convergencia

## Uso del Simulador

### 1. Seleccionar Protocolo
Elige entre EIGRP u OSPF desde el panel de control.

### 2. Configurar Topología
Selecciona una de las topologías predefinidas:
- Lineal: Para pruebas básicas
- Estrella: Para evaluar punto único de fallo
- Malla: Para probar redundancia
- Anillo: Para evaluar resiliencia circular

### 3. Iniciar Simulación
Click en "Iniciar Simulación" para calcular rutas iniciales.

### 4. Simular Fallo
Click en "Simular Fallo de Enlace" para:
- Seleccionar un enlace aleatorio
- Simular su caída
- Medir tiempo de convergencia
- Registrar resultado

### 5. Análisis Estadístico
Click en "Ejecutar Pruebas Estadísticas" para:
- Ejecutar 10 simulaciones de cada protocolo
- Calcular estadísticas comparativas
- Determinar significancia estadística

## Interpretación de Resultados

### Tiempos de Convergencia
- **EIGRP**: Generalmente más rápido (2-30ms)
- **OSPF**: Más lento pero predecible (20-75ms)

### Significancia Estadística
- **Valor t > 2.0**: Diferencia significativa (α=0.05)
- **Valor t < 2.0**: Sin diferencia significativa

### Métricas de Enlaces
- **OSPF**: Costo = 10^8 / ancho_banda (bps)
- **EIGRP**: Métrica = (10^7 / ancho_banda) + (retardo × 256)

## Conceptos Clave

### Enfoque Orientado a Eventos
El simulador usa una cola de prioridad para procesar eventos en orden temporal, permitiendo:
- Simulación precisa de tiempos
- Escenarios complejos con múltiples eventos
- Reproducibilidad de experimentos

### Convergencia
Proceso por el cual todos los routers en la red alcanzan un estado consistente de sus tablas de enrutamiento después de un cambio en la topología.

### Sucesor Factible (EIGRP)
Router vecino que tiene una ruta hacia el destino con una métrica menor que la distancia propia del router actual. Permite convergencia local sin propagación de queries.

### LSA (OSPF)
Link State Advertisement - Mensajes que contienen información sobre el estado de los enlaces y se propagan por toda el área OSPF.

## Extensiones Posibles

1. **Más Protocolos**: IS-IS, RIP, BGP
2. **Topologías Personalizadas**: Editor visual de topologías
3. **Tráfico Simulado**: Generación de tráfico para medir impacto
4. **Gráficos Avanzados**: Integración con Chart.js para visualización
5. **Exportación**: Exportar resultados a CSV/JSON
6. **Escenarios Predefinidos**: Casos de estudio de la industria

## Requisitos Técnicos

- .NET 8.0
- Blazor Server
- ChartJs.Blazor (para gráficos futuros)
- Navegador con soporte Canvas HTML5

## Licencia

Este simulador es un proyecto educativo para el estudio de protocolos de enrutamiento y análisis estadístico de redes.
