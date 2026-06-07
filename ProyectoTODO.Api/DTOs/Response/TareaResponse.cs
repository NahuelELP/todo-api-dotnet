namespace ProyectoTODO.Api.DTOs.Response;

/// <summary>
/// Datos de una tarea que la API devuelve al cliente.
/// </summary>
public class TareaResponse
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool EstaCompletada { get; set; }
    public DateTime FechaCreacion { get; set; }
}
