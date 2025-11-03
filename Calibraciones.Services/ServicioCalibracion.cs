using Calibraciones.Domain;

namespace Calibraciones.Services;

public class ServicioCalibracion
{
    private readonly IQueueInstrumentos _cola;
    private readonly IDiccionarioInstrumentos _hist;

    public ServicioCalibracion(IQueueInstrumentos cola, IDiccionarioInstrumentos hist)
    {
        _cola = cola;
        _hist = hist;
    }

    // RF-1 Registrar instrumento
    public void RegistrarInstrumento(Instrumento i)
    {
        if (string.IsNullOrWhiteSpace(i.Id))
            throw new ArgumentException("Id es obligatorio.");

        i.FechaIngreso = DateTime.Now;
        i.EstadoCalibracion = "Pendiente";
        _cola.Enqueue(i); // RF-1.3

        _hist.AgregarEvento(i.Id, "Registrado para calibración"); // RF-1.4
    }

    // RF-2 Procesar calibración
    public int ProcesarSiguiente()
    {
        var i = _cola.Dequeue();
        if (i is null) return 0;

        i.EstadoCalibracion = "Calibrado"; // RF-2.2
        _hist.AgregarEvento(i.Id, "Calibración completada"); // RF-2.3
        return 1;
    }

    public int ProcesarTodos()
    {
        int c = 0;
        while (ProcesarSiguiente() == 1) c++;
        return c;
    }

    // RF-3 / RF-4
    public string ConsultarEstado(string id) =>
        _hist.ConsultarUltimoEvento(id) ?? "No encontrado";

    public IEnumerable<string> ConsultarHistorial(string id) =>
        _hist.ConsultarHistorial(id);

    // RF-5 Reporte simple (pendientes vs calibrados)
    public (int pendientes, int procesados) GenerarResumen()
    {
        // Nota: como estamos en memoria, contamos pendientes = cola.Count.
        // "Procesados" podría ser la cantidad total de “Calibración completada” en historial.
        // Aquí dejamos “procesados” como NO persistente (demo):
        int pendientes = (_cola?.Count) ?? 0;
        // Idea simple: contar eventos de “Calibración completada”
        // (en memoria no expusimos el diccionario; esto se podría mejorar)
        return (pendientes, -1); // placeholder si no quieres exponer hist interno
    }
}
