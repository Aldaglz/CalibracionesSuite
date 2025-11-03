namespace Calibraciones.Domain;

public interface IQueueInstrumentos
{
    void Enqueue(Instrumento instrumento);   // RF-1.3
    Instrumento? Dequeue();                  // RF-2.1
    int Count { get; }
    IEnumerable<Instrumento> Snapshot();     // para mostrar en UI
}

public interface IDiccionarioInstrumentos
{
    void AgregarEvento(string id, string detalle); // historial RF-1.4, RF-2.3
    string? ConsultarUltimoEvento(string id);      // RF-3.1
    IEnumerable<string> ConsultarHistorial(string id); // RF-4.1
}
