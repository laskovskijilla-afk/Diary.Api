using Diary.Api.Data;
using Diary.Api.DTOs;
using Diary.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diary.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Consumes("application/json")]
public class TasksController : ControllerBase
{
    private readonly DiaryDbContext context;

    public TasksController(DiaryDbContext context)
    {
        this.context = context;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TaskResponseDto>>> GetAllTasks()
    {
        try
        {
            var items = await context.Tasks
                .OrderBy(t => t.Id)
                .Select(t => MapToResponse(t))
                .ToListAsync();

            return Ok(items);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponseDto>> GetTaskById(int id)
    {
        try
        {
            if (id <= 0)
            {
                throw new ArgumentException("Ідентифікатор завдання має бути додатним числом.");
            }

            var item = await context.Tasks.FindAsync(id);
            if (item is null)
            {
                return NotFound($"Завдання з ідентифікатором {id} не знайдено.");
            }

            return Ok(MapToResponse(item));
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskResponseDto>> CreateTask([FromBody] TaskCreateDto request)
    {
        try
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Title))
            {
                throw new ArgumentException("Назва завдання є обов'язковою.");
            }

            var entity = new DiaryTask
            {
                Title = request.Title.Trim(),
                FocusArea = request.FocusArea.Trim(),
                DueDate = request.DueDate,
                Priority = request.Priority,
                IsCompleted = request.IsCompleted
            };

            context.Tasks.Add(entity);
            await context.SaveChangesAsync();

            var response = MapToResponse(entity);
            return CreatedAtAction(nameof(GetTaskById), new { id = entity.Id }, response);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> UpdateTask(int id, [FromBody] TaskCreateDto request)
    {
        try
        {
            if (id <= 0)
            {
                throw new ArgumentException("Ідентифікатор завдання має бути додатним числом.");
            }

            if (request is null || string.IsNullOrWhiteSpace(request.Title))
            {
                throw new ArgumentException("Назва завдання є обов'язковою.");
            }

            var entity = await context.Tasks.FindAsync(id);
            if (entity is null)
            {
                return NotFound($"Завдання з ідентифікатором {id} не знайдено.");
            }

            entity.Title = request.Title.Trim();
            entity.FocusArea = request.FocusArea.Trim();
            entity.DueDate = request.DueDate;
            entity.Priority = request.Priority;
            entity.IsCompleted = request.IsCompleted;

            await context.SaveChangesAsync();
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> DeleteTask(int id)
    {
        try
        {
            if (id <= 0)
            {
                throw new ArgumentException("Ідентифікатор завдання має бути додатним числом.");
            }

            var entity = await context.Tasks.FindAsync(id);
            if (entity is null)
            {
                return Results.NotFound($"Завдання з ідентифікатором {id} не знайдено.");
            }

            context.Tasks.Remove(entity);
            await context.SaveChangesAsync();
            return Results.NoContent();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return Results.BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return Results.Problem(ex.Message, statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<TaskResponseDto>>> SearchTasksByIds([FromQuery] string? ids)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(ids))
            {
                throw new ArgumentException("Параметр ids не може бути порожнім.");
            }

            var parsedIds = ids.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => int.TryParse(s, out var v) && v > 0 ? v : throw new ArgumentException($"Некоректний Id: '{s}'."))
                .Distinct()
                .ToList();

            var items = await context.Tasks
                .Where(t => parsedIds.Contains(t.Id))
                .OrderBy(t => t.Id)
                .Select(t => MapToResponse(t))
                .ToListAsync();

            return Ok(items);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpPost("bulk")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<TaskResponseDto>>> CreateTasksBulk([FromBody] List<TaskCreateDto> requests)
    {
        try
        {
            if (requests is null || requests.Count == 0)
            {
                throw new ArgumentException("Масив завдань не може бути порожнім.");
            }

            var entities = requests.Select(r =>
            {
                if (r is null || string.IsNullOrWhiteSpace(r.Title))
                {
                    throw new ArgumentException("Кожне завдання повинно містити назву.");
                }

                return new DiaryTask
                {
                    Title = r.Title.Trim(),
                    FocusArea = r.FocusArea.Trim(),
                    DueDate = r.DueDate,
                    Priority = r.Priority,
                    IsCompleted = r.IsCompleted
                };
            }).ToList();

            context.Tasks.AddRange(entities);
            await context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, entities.Select(MapToResponse).ToList());
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpGet("by-status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TaskResponseDto>>> GetTasksByStatus([FromQuery] bool isCompleted)
    {
        try
        {
            var items = await context.Tasks
                .Where(t => t.IsCompleted == isCompleted)
                .OrderBy(t => t.DueDate)
                .Select(t => MapToResponse(t))
                .ToListAsync();

            return Ok(items);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    private static TaskResponseDto MapToResponse(DiaryTask item) => new()
    {
        Id = item.Id,
        Title = item.Title,
        FocusArea = item.FocusArea,
        DueDate = item.DueDate,
        Priority = item.Priority,
        IsCompleted = item.IsCompleted
    };
}