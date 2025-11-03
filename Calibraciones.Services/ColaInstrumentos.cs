using Calibraciones.Domain;
using System.Collections.Concurrent;

namespace Calibraciones.Services;

public class ColaInstrumentos : IQueueInstrumentos
{
    private readonly Queue<Instrumento> _q = new();
    public int Count => _q.Count;

    public void Enqueue(Instrumento instrumento) => _q.Enqueue(instrumento);

    public Instrumento? Dequeue() => _q.Count > 0 ? _q.Dequeue() : null;

    public IEnumerable<Instrumento> Snapshot() => _q.ToArray();
}

public class DiccionarioInstrumentos : IDiccionarioInstrumentos
{
    // Historial por Id, ordenado (FIFO de eventos)
    private readonly ConcurrentDictionary<string, Queue<string>> _hist = new();

    public void AgregarEvento(string id, string detalle)
    {
        var cola = _hist.GetOrAdd(id, _ => new Queue<string>());
        cola.Enqueue($"{DateTime.Now:yyyy-MM-dd HH:mm} - {detalle}");
    }

    public string? ConsultarUltimoEvento(string id)
    {
        if (!_hist.TryGetValue(id, out var cola) || cola.Count == 0) return null;
        return cola.Last(); // último evento
    }

    public IEnumerable<string> ConsultarHistorial(string id)
    {
        if (!_hist.TryGetValue(id, out var cola)) return Enumerable.Empty<string>();
        return cola.ToArray();
    }
}
