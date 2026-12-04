using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoItemsController : ControllerBase
{
    private readonly TodoContext _db;
    public TodoItemsController(TodoContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItem>>> GetAll() =>
        Ok(await _db.TodoItems.AsNoTracking().OrderBy(x => x.Id).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoItem>> GetById(int id)
    {
        var item = await _db.TodoItems.FindAsync(id);
        return item is null ? NotFound(new { message = "Tarea no encontrada" }) : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<TodoItem>> Create([FromBody] TodoItem item)
    {
        if (string.IsNullOrWhiteSpace(item.Title))
            return BadRequest(new { message = "Title es obligatorio" });
        item.Id = 0; // Ignorar IDs enviados por el cliente
        item.Title = item.Title.Trim();
        _db.TodoItems.Add(item);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TodoItem update)
    {
        if (string.IsNullOrWhiteSpace(update.Title))
            return BadRequest(new { message = "Title es obligatorio" });
        var item = await _db.TodoItems.FindAsync(id);
        if (item is null) return NotFound(new { message = "Tarea no encontrada" });
        item.Title = update.Title.Trim();
        item.IsComplete = update.IsComplete;
        await _db.SaveChangesAsync();
        return Ok(item);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item is null) return NotFound(new { message = "Tarea no encontrada" });
        _db.TodoItems.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
