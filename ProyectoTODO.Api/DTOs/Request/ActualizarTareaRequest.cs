using System.ComponentModel.DataAnnotations;

namespace ProyectoTODO.Api.DTOs.Request;

/// <summary>
/// Datos que el cliente envía para actualizar una tarea existente.
/// </summary>
public class ActualizarTareaRequest
{
    [Required(ErrorMessage = "El título es obligatorio.")]
    [MaxLength(200, ErrorMessage = "El título no puede superar los 200 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "La descripción no puede superar los 1000 caracteres.")]
    public string? Descripcion { get; set; }

    public bool EstaCompletada { get; set; }
}
