using Diary.Api.Data;
using Diary.Api.DTOs;
using Diary.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diary.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Consumes("application/json")]
public class RemindersController : ControllerBase
{
    private readonly DiaryDbContext context;

    public RemindersController(DiaryDbContext context)
    {
        this.context = context;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReminderResponseDto>>> GetAllReminders()
    {
        try
        {
            var items = await context.Reminders
                .OrderBy(r => r.Id)
                .Select(r => MapToResponse(r))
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
    public async Task<ActionResult<ReminderResponseDto>> GetReminderById(int id)
    {
        try
        {
            if (id <= 0)
            {
                throw new ArgumentException("Ідентифікатор нагадування має бути додатним числом.");
            }

            var item = await context.Reminders.FindAsync(id);
            if (item is null)
            {
                return NotFound($"Нагадування з ідентифікатором {id} не знайдено.");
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
    public async Task<ActionResult<ReminderResponseDto>> CreateReminder([FromBody] ReminderCreateDto request)
    {
        try
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Title))
            {
                throw new ArgumentException("Текст нагадування є обов'язковим.");
            }

            var entity = new Reminder
            {
                Title = request.Title.Trim(),
                RemindDate = request.RemindDate,
                Channel = request.Channel.Trim(),
                Priority = request.Priority,
                IsAcknowledged = request.IsAcknowledged
            };

            context.Reminders.Add(entity);
            await context.SaveChangesAsync();

            var response = MapToResponse(entity);
            return CreatedAtAction(nameof(GetReminderById), new { id = entity.Id }, response);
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
    public async Task<ActionResult> UpdateReminder(int id, [FromBody] ReminderCreateDto request)
    {
        try
        {
            if (id <= 0)
            {
                throw new ArgumentException("Ідентифікатор нагадування має бути додатним числом.");
            }

            if (request is null || string.IsNullOrWhiteSpace(request.Title))
            {
                throw new ArgumentException("Текст нагадування є обов'язковим.");
            }

            var entity = await context.Reminders.FindAsync(id);
            if (entity is null)
            {
                return NotFound($"Нагадування з ідентифікатором {id} не знайдено.");
            }

            entity.Title = request.Title.Trim();
            entity.RemindDate = request.RemindDate;
            entity.Channel = request.Channel.Trim();
            entity.Priority = request.Priority;
            entity.IsAcknowledged = request.IsAcknowledged;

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
    public async Task<ActionResult> DeleteReminder(int id)
    {
        try
        {
            if (id <= 0)
            {
                throw new ArgumentException("Ідентифікатор нагадування має бути додатним числом.");
            }

            var entity = await context.Reminders.FindAsync(id);
            if (entity is null)
            {
                return NotFound($"Нагадування з ідентифікатором {id} не знайдено.");
            }

            context.Reminders.Remove(entity);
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

    [HttpGet("search")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<List<ReminderResponseDto>>> SearchRemindersByIds([FromQuery] string? ids)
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

            var items = await context.Reminders
                .Where(r => parsedIds.Contains(r.Id))
                .OrderBy(r => r.Id)
                .Select(r => MapToResponse(r))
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
    public async Task<ActionResult<List<ReminderResponseDto>>> CreateRemindersBulk([FromBody] List<ReminderCreateDto> requests)
    {
        try
        {
            if (requests is null || requests.Count == 0)
            {
                throw new ArgumentException("Масив нагадувань не може бути порожнім.");
            }

            var entities = requests.Select(r =>
            {
                if (r is null || string.IsNullOrWhiteSpace(r.Title))
                {
                    throw new ArgumentException("Кожне нагадування повинно містити текст.");
                }

                return new Reminder
                {
                    Title = r.Title.Trim(),
                    RemindDate = r.RemindDate,
                    Channel = r.Channel.Trim(),
                    Priority = r.Priority,
                    IsAcknowledged = r.IsAcknowledged
                };
            }).ToList();

            context.Reminders.AddRange(entities);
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

    [HttpGet("pending")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReminderResponseDto>>> GetPendingReminders()
    {
        try
        {
            var items = await context.Reminders
                .Where(r => !r.IsAcknowledged)
                .OrderBy(r => r.RemindDate)
                .Select(r => MapToResponse(r))
                .ToListAsync();

            return Ok(items);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    private static ReminderResponseDto MapToResponse(Reminder item) => new()
    {
        Id = item.Id,
        Title = item.Title,
        RemindDate = item.RemindDate,
        Channel = item.Channel,
        Priority = item.Priority,
        IsAcknowledged = item.IsAcknowledged
    };
}