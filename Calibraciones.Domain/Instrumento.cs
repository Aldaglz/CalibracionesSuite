namespace Calibraciones.Domain;

public class Instrumento
{
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public DateTime FechaIngreso { get; set; }
    public string EstadoCalibracion { get; set; } = "Pendiente"; // RF-1.2

    public string GetDetalles() =>
        $"{Id} | {Nombre} | {Tipo} | {Marca} | {Modelo} | {EstadoCalibracion}";
}
