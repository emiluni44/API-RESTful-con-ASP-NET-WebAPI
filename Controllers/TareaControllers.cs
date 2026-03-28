using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiApi.Models;

[ApiController]
[Route("api/[controller]")]
public class TareasController : ControllerBase
{
    private readonly AppDbContext _db;

    public TareasController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Obtener todas las tareas
    /// </summary>
    [HttpGet]
    [ProducesResponseType(200)]
    public async Task<ActionResult<IEnumerable<Tarea>>> Get()
    {
        return Ok(await _db.Tareas.ToListAsync());
    }

    /// <summary>
    /// Obtener tarea por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<Tarea>> GetById(int id)
    {
        var tarea = await _db.Tareas.FindAsync(id);

        if (tarea == null)
            return NotFound();

        return Ok(tarea);
    }

    [HttpPost]
    [ProducesResponseType(201)]
    public async Task<ActionResult<Tarea>> Post(TareaDto dto)
    {
        var tarea = new Tarea
        {
            Titulo = dto.Titulo,
            Completada = dto.Completada
        };

        _db.Tareas.Add(tarea);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = tarea.Id }, tarea);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Put(int id, TareaDto dto)
    {
        var tarea = await _db.Tareas.FindAsync(id);

        if (tarea == null)
            return NotFound();

        tarea.Titulo = dto.Titulo;
        tarea.Completada = dto.Completada;

        await _db.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(int id)
    {
        var tarea = await _db.Tareas.FindAsync(id);

        if (tarea == null)
            return NotFound();

        _db.Tareas.Remove(tarea);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}