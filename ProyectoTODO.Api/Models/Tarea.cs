namespace ProyectoTODO.Api.Models;

/// <summary>
/// Representa una tarea del TODO.
/// </summary>
public class Tarea
{
    /// <summary>Identificador único (clave primaria).</summary>
    public int Id { get; set; }

    /// <summary>Título de la tarea (obligatorio).</summary>
    public string Titulo { get; set; } = string.Empty;

    /// <summary>Descripción opcional con más detalles.</summary>
    public string? Descripcion { get; set; }

    /// <summary>Indica si la tarea ya fue completada.</summary>
    public bool EstaCompletada { get; set; }

    /// <summary>Fecha de creación; se asigna automáticamente al crear la tarea.</summary>
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
