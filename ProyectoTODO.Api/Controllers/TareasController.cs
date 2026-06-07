using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoTODO.Api.Data;
using ProyectoTODO.Api.DTOs.Request;
using ProyectoTODO.Api.DTOs.Response;
using ProyectoTODO.Api.Models;

namespace ProyectoTODO.Api.Controllers;

[ApiController]
[Route("api/tareas")]
public class TareasController : ControllerBase
{
    private readonly AppDbContext _context;

    public TareasController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Lista todas las tareas.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TareaResponse>>> ObtenerTodas()
    {
        var tareas = await _context.Tareas.ToListAsync();

        return Ok(tareas.Select(MapearAResponse));
    }

    /// <summary>Obtiene una tarea por su id.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TareaResponse>> ObtenerPorId(int id)
    {
        var tarea = await _context.Tareas.FindAsync(id);

        if (tarea is null)
            return NotFound();

        return Ok(MapearAResponse(tarea));
    }

    /// <summary>Crea una tarea nueva.</summary>
    [HttpPost]
    public async Task<ActionResult<TareaResponse>> Crear(CrearTareaRequest request)
    {
        var tarea = new Tarea
        {
            Titulo = request.Titulo,
            Descripcion = request.Descripcion,
            EstaCompletada = false,
            FechaCreacion = DateTime.UtcNow
        };

        _context.Tareas.Add(tarea);
        await _context.SaveChangesAsync();

        var response = MapearAResponse(tarea);

        return CreatedAtAction(nameof(ObtenerPorId), new { id = tarea.Id }, response);
    }

    /// <summary>Actualiza una tarea existente.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarTareaRequest request)
    {
        var tarea = await _context.Tareas.FindAsync(id);

        if (tarea is null)
            return NotFound();

        tarea.Titulo = request.Titulo;
        tarea.Descripcion = request.Descripcion;
        tarea.EstaCompletada = request.EstaCompletada;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Elimina una tarea.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var tarea = await _context.Tareas.FindAsync(id);

        if (tarea is null)
            return NotFound();

        _context.Tareas.Remove(tarea);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>Convierte una entidad Tarea en su DTO de respuesta.</summary>
    private static TareaResponse MapearAResponse(Tarea tarea) => new()
    {
        Id = tarea.Id,
        Titulo = tarea.Titulo,
        Descripcion = tarea.Descripcion,
        EstaCompletada = tarea.EstaCompletada,
        FechaCreacion = tarea.FechaCreacion
    };
}
