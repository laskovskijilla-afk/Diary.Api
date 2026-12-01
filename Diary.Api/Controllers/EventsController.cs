using Diary.Api.Data;
using Diary.Api.DTOs;
using Diary.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diary.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Consumes("application/json")]
public class EventsController : ControllerBase
{
    private readonly DiaryDbContext context;

    public EventsController(DiaryDbContext context)
    {
        this.context = context;
    }

    // Specific Type (1 метод у проєкті — повертає List<EventResponseDto> напряму -> 200 OK)
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public List<EventResponseDto> GetAllEvents()
    {
        return context.Events
            .OrderBy(e => e.Id)
            .Select(MapToResponse)
            .ToList();
    }

    // IActionResult (1-й метод)
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEventById(int id)
    {
        try
        {
            ValidatePositiveId(id);
            var item = await context.Events.FindAsync(id);
            if (item is null)
            {
                return NotFound($"Подію з ідентифікатором {id} не знайдено.");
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

    // ActionResult<T>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EventResponseDto>> CreateEvent([FromBody] EventCreateDto request)
    {
        try
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Title))
            {
                throw new ArgumentException("Назва події не може бути порожньою.");
            }

            var entity = new DiaryEvent
            {
                Title = request.Title.Trim(),
                Category = request.Category.Trim(),
                EventDate = request.EventDate,
                Priority = request.Priority,
                Location = request.Location.Trim()
            };

            context.Events.Add(entity);
            await context.SaveChangesAsync();

            var response = MapToResponse(entity);
            return CreatedAtAction(nameof(GetEventById), new { id = entity.Id }, response);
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

    // IActionResult (2-й метод)
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateEvent(int id, [FromBody] EventCreateDto request)
    {
        try
        {
            ValidatePositiveId(id);
            if (request is null || string.IsNullOrWhiteSpace(request.Title))
            {
                throw new ArgumentException("Назва події є обов'язковою для оновлення.");
            }

            var entity = await context.Events.FindAsync(id);
            if (entity is null)
            {
                return NotFound($"Подію з ідентифікатором {id} не знайдено.");
            }

            entity.Title = request.Title.Trim();
            entity.Category = request.Category.Trim();
            entity.EventDate = request.EventDate;
            entity.Priority = request.Priority;
            entity.Location = request.Location.Trim();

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

    // Results (1-й метод)
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IResult> DeleteEvent(int id)
    {
        try
        {
            ValidatePositiveId(id);
            var entity = await context.Events.FindAsync(id);
            if (entity is null)
            {
                return Results.NotFound($"Подію з ідентифікатором {id} не знайдено.");
            }

            context.Events.Remove(entity);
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

    // Results (2-й метод — пошук за кількома Id: ?ids=1,2,3)
    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IResult SearchEventsByIds([FromQuery] string? ids)
    {
        try
        {
            var parsedIds = ParseAndValidateIds(ids);
            var items = context.Events
                .Where(e => parsedIds.Contains(e.Id))
                .OrderBy(e => e.Id)
                .Select(MapToResponse)
                .ToList();

            return Results.Ok(items);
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

    // ActionResult<T> (масове створення)
    // ActionResult<T> (масове створення)
    [HttpPost("bulk")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<EventResponseDto>>> CreateEventsBulk([FromBody] List<EventCreateDto> requests)
    {
        try
        {
            if (requests is null || requests.Count == 0)
            {
                throw new ArgumentException("Список подій для масового створення не може бути порожнім.");
            }

            var entities = new List<DiaryEvent>();
            foreach (var req in requests)
            {
                if (req is null || string.IsNullOrWhiteSpace(req.Title))
                {
                    throw new ArgumentException("Кожна подія у списку повинна містити назву.");
                }

                entities.Add(new DiaryEvent
                {
                    Title = req.Title.Trim(),
                    Category = req.Category.Trim(),
                    EventDate = req.EventDate,
                    Priority = req.Priority,
                    Location = req.Location.Trim()
                });
            }

            context.Events.AddRange(entities);
            await context.SaveChangesAsync();

            var created = entities.Select(MapToResponse).ToList();
            return StatusCode(StatusCodes.Status201Created, created);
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

    // IActionResult (3-й метод — тематичний метод: події за категорією)
    [HttpGet("by-category")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GetEventsByCategory([FromQuery] string? category)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                throw new ArgumentException("Параметр категорії (category) є обов'язковим.");
            }

            var items = context.Events
                .Where(e => e.Category.ToLower() == category.Trim().ToLower())
                .OrderBy(e => e.EventDate)
                .Select(MapToResponse)
                .ToList();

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

    private static void ValidatePositiveId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Ідентифікатор має бути додатним числом (більшим за 0).");
        }
    }

    private static List<int> ParseAndValidateIds(string? ids)
    {
        if (string.IsNullOrWhiteSpace(ids))
        {
            throw new ArgumentException("Список ідентифікаторів (ids) не може бути порожнім.");
        }

        var parts = ids.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0)
        {
            throw new ArgumentException("Вкажіть щонайменше один коректний ідентифікатор.");
        }

        var result = new List<int>();
        foreach (var part in parts)
        {
            if (!int.TryParse(part, out var parsed) || parsed <= 0)
            {
                throw new ArgumentException($"Некоректне значення ідентифікатора: '{part}'.");
            }
            result.Add(parsed);
        }

        return result.Distinct().ToList();
    }

    private static EventResponseDto MapToResponse(DiaryEvent item) => new()
    {
        Id = item.Id,
        Title = item.Title,
        Category = item.Category,
        EventDate = item.EventDate,
        Priority = item.Priority,
        Location = item.Location
    };
}