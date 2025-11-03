using aspnet_api.Data;
using aspnet_api.Dtos;
using aspnet_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace aspnet_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController(AppDbContext context) : ControllerBase
{
    private readonly AppDbContext _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItemDto>>> GetAll([FromQuery] bool? isCompleted)
    {
        IQueryable<TaskItem> query = _context.Tasks.AsNoTracking();

        if (isCompleted.HasValue)
        {
            query = query.Where(task => task.IsCompleted == isCompleted.Value);
        }

        var items = await query
            .OrderByDescending(task => task.CreatedAtUtc)
            .Select(task => new TaskItemDto(
                task.Id,
                task.Title,
                task.Description,
                task.IsCompleted,
                task.CreatedAtUtc,
                task.DueDateUtc))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskItemDto>> GetById(int id)
    {
        var task = await _context.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
        {
            return NotFound();
        }

        return ToDto(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskItemDto>> Create([FromBody] TaskItemCreateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var normalizedTitle = dto.Title.Trim();
        if (string.IsNullOrWhiteSpace(normalizedTitle))
        {
            ModelState.AddModelError(nameof(dto.Title), "Title cannot be empty or whitespace.");
            return ValidationProblem(ModelState);
        }

        var task = new TaskItem
        {
            Title = normalizedTitle,
            Description = NormalizeDescription(dto.Description),
            CreatedAtUtc = DateTime.UtcNow,
            DueDateUtc = NormalizeToUtc(dto.DueDateUtc)
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = task.Id }, ToDto(task));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaskItemDto>> Update(int id, [FromBody] TaskItemUpdateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var normalizedTitle = dto.Title.Trim();
        if (string.IsNullOrWhiteSpace(normalizedTitle))
        {
            ModelState.AddModelError(nameof(dto.Title), "Title cannot be empty or whitespace.");
            return ValidationProblem(ModelState);
        }

        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
        {
            return NotFound();
        }

        task.Title = normalizedTitle;
        task.Description = NormalizeDescription(dto.Description);
        task.IsCompleted = dto.IsCompleted;
        task.DueDateUtc = NormalizeToUtc(dto.DueDateUtc);

        await _context.SaveChangesAsync();

        return Ok(ToDto(task));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
        {
            return NotFound();
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static string? NormalizeDescription(string? value) => value?.Trim();

    private static DateTime? NormalizeToUtc(DateTime? value)
    {
        if (value is null)
        {
            return null;
        }

        return value.Value.Kind switch
        {
            DateTimeKind.Unspecified => DateTime.SpecifyKind(value.Value, DateTimeKind.Utc),
            DateTimeKind.Local => value.Value.ToUniversalTime(),
            _ => value.Value
        };
    }

    private static TaskItemDto ToDto(TaskItem task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.IsCompleted,
        task.CreatedAtUtc,
        task.DueDateUtc);
}
