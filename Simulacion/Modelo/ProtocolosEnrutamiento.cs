namespace Simulacion.Modelo;

/// <summary>
/// Clase base para protocolos de enrutamiento
/// </summary>
public abstract class ProtocoloEnrutamiento
{
    protected List<RouterRed> Routers { get; set; }
    protected List<Enlace> Enlaces { get; set; }
    protected Random Random { get; set; }
    
    public ProtocoloEnrutamiento(List<RouterRed> routers, List<Enlace> enlaces)
    {
        Routers = routers;
        Enlaces = enlaces;
        Random = new Random();
    }
    
    /// <summary>
    /// Calcula rutas óptimas desde un router origen
    /// </summary>
    public abstract void CalcularRutas(int routerOrigenId);
    
    /// <summary>
    /// Simula el proceso de convergencia ante un fallo
    /// </summary>
    public abstract double SimularConvergencia(int enlaceFallaId);
    
    /// <summary>
    /// Obtiene los vecinos activos de un router
    /// </summary>
    protected List<RouterRed> ObtenerVecinos(int routerId)
    {
        var vecinos = new List<RouterRed>();
        var enlacesRouter = Enlaces.Where(e => e.EstaActivo && 
            (e.RouterOrigenId == routerId || e.RouterDestinoId == routerId));
        
        foreach (var enlace in enlacesRouter)
        {
            int vecinoId = enlace.RouterOrigenId == routerId ? enlace.RouterDestinoId : enlace.RouterOrigenId;
            var vecino = Routers.FirstOrDefault(r => r.Id == vecinoId && r.EstaActivo);
            if (vecino != null)
                vecinos.Add(vecino);
        }
        
        return vecinos;
    }
    
    /// <summary>
    /// Obtiene el costo entre dos routers
    /// </summary>
    protected double ObtenerCosto(int router1Id, int router2Id)
    {
        var enlace = Enlaces.FirstOrDefault(e => e.EstaActivo &&
            ((e.RouterOrigenId == router1Id && e.RouterDestinoId == router2Id) ||
             (e.RouterOrigenId == router2Id && e.RouterDestinoId == router1Id)));
        
        return enlace?.Costo ?? double.PositiveInfinity;
    }
}

/// <summary>
/// Implementación del algoritmo OSPF (Open Shortest Path First)
/// Usa el algoritmo de Dijkstra para encontrar rutas más cortas
/// </summary>
public class ProtocoloOSPF : ProtocoloEnrutamiento
{
    public ProtocoloOSPF(List<RouterRed> routers, List<Enlace> enlaces) 
        : base(routers, enlaces)
    {
        // Inicializar costos OSPF
        foreach (var enlace in enlaces)
        {
            enlace.Costo = enlace.CalcularCostoOSPF();
        }
    }
    
    public override void CalcularRutas(int routerOrigenId)
    {
        var origen = Routers.FirstOrDefault(r => r.Id == routerOrigenId);
        if (origen == null) return;
        
        // Algoritmo de Dijkstra
        var distancias = new Dictionary<int, double>();
        var previos = new Dictionary<int, int?>();
        var visitados = new HashSet<int>();
        
        // Inicializar
        foreach (var router in Routers)
        {
            distancias[router.Id] = double.PositiveInfinity;
            previos[router.Id] = null;
        }
        distancias[routerOrigenId] = 0;
        
        while (visitados.Count < Routers.Count)
        {
            // Encontrar el nodo no visitado con menor distancia
            int? nodoActual = null;
            double minDistancia = double.PositiveInfinity;
            
            foreach (var router in Routers.Where(r => !visitados.Contains(r.Id)))
            {
                if (distancias[router.Id] < minDistancia)
                {
                    minDistancia = distancias[router.Id];
                    nodoActual = router.Id;
                }
            }
            
            if (nodoActual == null || minDistancia == double.PositiveInfinity)
                break;
            
            visitados.Add(nodoActual.Value);
            
            // Relajar aristas
            var vecinos = ObtenerVecinos(nodoActual.Value);
            foreach (var vecino in vecinos)
            {
                if (visitados.Contains(vecino.Id)) continue;
                
                double costo = ObtenerCosto(nodoActual.Value, vecino.Id);
                double nuevaDistancia = distancias[nodoActual.Value] + costo;
                
                if (nuevaDistancia < distancias[vecino.Id])
                {
                    distancias[vecino.Id] = nuevaDistancia;
                    previos[vecino.Id] = nodoActual.Value;
                }
            }
        }
        
        // Construir tabla de enrutamiento
        origen.TablaEnrutamiento.Clear();
        origen.Metricas.Clear();
        
        foreach (var router in Routers)
        {
            if (router.Id == routerOrigenId) continue;
            
            if (previos[router.Id] != null)
            {
                // Encontrar siguiente salto
                int? siguiente = previos[router.Id];
                int actual = router.Id;
                
                while (siguiente != null && siguiente != routerOrigenId)
                {
                    actual = siguiente.Value;
                    siguiente = previos[actual];
                }
                
                if (siguiente != null)
                {
                    origen.TablaEnrutamiento[router.Id] = siguiente.Value;
                    origen.Metricas[router.Id] = distancias[router.Id];
                }
            }
        }
        
        origen.EstaConvergado = true;
    }
    
    public override double SimularConvergencia(int enlaceFallaId)
    {
        var enlace = Enlaces.FirstOrDefault(e => e.Id == enlaceFallaId);
        if (enlace == null) return 0;
        
        // Simular fallo
        enlace.EstaActivo = false;
        
        double tiempoTotal = 0;
        var tiemposConvergencia = new List<double>();
        
        // Cada router detecta el fallo y recalcula
        foreach (var router in Routers)
        {
            router.EstaConvergado = false;
            
            // Tiempo de detección del fallo (Hello interval + Dead interval)
            double tiempoDeteccion = 10 + Random.Next(5, 15); // 10-25ms
            tiempoTotal += tiempoDeteccion;
            
            // Tiempo de propagación de LSA (Link State Advertisement)
            double tiempoPropagacion = Random.Next(5, 20); // 5-20ms
            tiempoTotal += tiempoPropagacion;
            
            // Tiempo de recálculo de SPF
            double tiempoCalculo = Random.Next(10, 30); // 10-30ms
            tiempoTotal += tiempoCalculo;
            
            CalcularRutas(router.Id);
            tiemposConvergencia.Add(tiempoTotal);
            router.TiempoConvergencia = tiempoTotal;
        }
        
        // Restaurar enlace
        enlace.EstaActivo = true;
        
        return tiemposConvergencia.Average();
    }
}

/// <summary>
/// Implementación del algoritmo EIGRP (Enhanced Interior Gateway Routing Protocol)
/// Usa el algoritmo DUAL (Diffusing Update Algorithm)
/// </summary>
public class ProtocoloEIGRP : ProtocoloEnrutamiento
{
    public ProtocoloEIGRP(List<RouterRed> routers, List<Enlace> enlaces) 
        : base(routers, enlaces)
    {
        // Inicializar métricas EIGRP
        foreach (var enlace in enlaces)
        {
            enlace.Costo = enlace.CalcularMetricaEIGRP();
        }
    }
    
    public override void CalcularRutas(int routerOrigenId)
    {
        var origen = Routers.FirstOrDefault(r => r.Id == routerOrigenId);
        if (origen == null) return;
        
        // EIGRP usa DUAL (Diffusing Update Algorithm)
        // Simplificación: Similar a Dijkstra pero con sucesores factibles
        
        var distancias = new Dictionary<int, double>(); // Distancia reportada (RD)
        var distanciasPropias = new Dictionary<int, double>(); // Distancia propia (FD)
        var sucesores = new Dictionary<int, int>(); // Sucesor
        var sucesoresFactibles = new Dictionary<int, List<int>>(); // Sucesores factibles
        
        foreach (var router in Routers)
        {
            distancias[router.Id] = double.PositiveInfinity;
            distanciasPropias[router.Id] = double.PositiveInfinity;
            sucesores[router.Id] = -1;
            sucesoresFactibles[router.Id] = new List<int>();
        }
        distancias[routerOrigenId] = 0;
        distanciasPropias[routerOrigenId] = 0;
        
        // Calcular rutas usando DUAL simplificado
        var cola = new Queue<int>();
        cola.Enqueue(routerOrigenId);
        
        while (cola.Count > 0)
        {
            int actual = cola.Dequeue();
            var vecinos = ObtenerVecinos(actual);
            
            foreach (var vecino in vecinos)
            {
                double costoEnlace = ObtenerCosto(actual, vecino.Id);
                double nuevaDistancia = distanciasPropias[actual] + costoEnlace;
                
                if (nuevaDistancia < distanciasPropias[vecino.Id])
                {
                    // Encontramos mejor ruta
                    distanciasPropias[vecino.Id] = nuevaDistancia;
                    distancias[vecino.Id] = nuevaDistancia + costoEnlace;
                    sucesores[vecino.Id] = actual;
                    
                    // Verificar sucesores factibles
                    sucesoresFactibles[vecino.Id].Clear();
                    foreach (var v in ObtenerVecinos(vecino.Id))
                    {
                        if (v.Id != actual)
                        {
                            double costoV = ObtenerCosto(vecino.Id, v.Id);
                            if (costoV < nuevaDistancia)
                            {
                                sucesoresFactibles[vecino.Id].Add(v.Id);
                            }
                        }
                    }
                    
                    cola.Enqueue(vecino.Id);
                }
            }
        }
        
        // Construir tabla de enrutamiento
        origen.TablaEnrutamiento.Clear();
        origen.Metricas.Clear();
        
        foreach (var router in Routers)
        {
            if (router.Id == routerOrigenId) continue;
            
            if (sucesores[router.Id] != -1)
            {
                int siguiente = sucesores[router.Id];
                if (siguiente == routerOrigenId)
                {
                    origen.TablaEnrutamiento[router.Id] = router.Id;
                }
                else
                {
                    // Encontrar siguiente salto hacia el sucesor
                    int actual = siguiente;
                    while (actual != routerOrigenId && sucesores.ContainsKey(actual))
                    {
                        int prev = sucesores[actual];
                        if (prev == routerOrigenId)
                        {
                            origen.TablaEnrutamiento[router.Id] = actual;
                            break;
                        }
                        actual = prev;
                    }
                }
                origen.Metricas[router.Id] = distanciasPropias[router.Id];
            }
        }
        
        origen.EstaConvergado = true;
    }
    
    public override double SimularConvergencia(int enlaceFallaId)
    {
        var enlace = Enlaces.FirstOrDefault(e => e.Id == enlaceFallaId);
        if (enlace == null) return 0;
        
        // Simular fallo
        enlace.EstaActivo = false;
        
        double tiempoTotal = 0;
        var tiemposConvergencia = new List<double>();
        
        // EIGRP converge más rápido por su naturaleza incremental
        foreach (var router in Routers)
        {
            router.EstaConvergado = false;
            
            // Tiempo de detección (más rápido que OSPF)
            double tiempoDeteccion = Random.Next(2, 8); // 2-8ms
            tiempoTotal += tiempoDeteccion;
            
            // Verificar si tiene sucesor factible
            var vecinos = ObtenerVecinos(router.Id);
            bool tieneSucesorFactible = vecinos.Count > 1;
            
            if (tieneSucesorFactible)
            {
                // Convergencia local sin propagación
                double tiempoLocal = Random.Next(1, 5); // 1-5ms
                tiempoTotal += tiempoLocal;
            }
            else
            {
                // Necesita propagar QUERY (más lento)
                double tiempoQuery = Random.Next(5, 15); // 5-15ms
                tiempoTotal += tiempoQuery;
                
                double tiempoReply = Random.Next(5, 15); // 5-15ms
                tiempoTotal += tiempoReply;
            }
            
            CalcularRutas(router.Id);
            tiemposConvergencia.Add(tiempoTotal);
            router.TiempoConvergencia = tiempoTotal;
        }
        
        // Restaurar enlace
        enlace.EstaActivo = true;
        
        return tiemposConvergencia.Average();
    }
}
