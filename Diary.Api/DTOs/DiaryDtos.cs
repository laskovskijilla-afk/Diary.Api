using System.ComponentModel.DataAnnotations;

namespace Diary.Api.DTOs;

public class EventCreateDto
{
    [Required(ErrorMessage = "Назва події є обов'язковою.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва події має містити від 2 до 100 символів.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Категорія події є обов'язковою.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Категорія має містити від 2 до 60 символів.")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "Дата події є обов'язковою.")]
    public DateOnly EventDate { get; set; }

    [Range(1, 5, ErrorMessage = "Пріоритет події має бути в діапазоні від 1 до 5.")]
    public int Priority { get; set; }

    [StringLength(200, ErrorMessage = "Місце проведення не може перевищувати 200 символів.")]
    public string Location { get; set; } = string.Empty;
}

public class EventResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateOnly EventDate { get; set; }
    public int Priority { get; set; }
    public string Location { get; set; } = string.Empty;
}

public class TaskCreateDto
{
    [Required(ErrorMessage = "Назва завдання є обов'язковою.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва завдання має містити від 2 до 100 символів.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Розділ щоденника є обов'язковим.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Розділ має містити від 2 до 100 символів.")]
    public string FocusArea { get; set; } = string.Empty;

    [Required(ErrorMessage = "Кінцева дата завдання є обов'язковою.")]
    public DateOnly DueDate { get; set; }

    [Range(1, 5, ErrorMessage = "Пріоритет завдання має бути в діапазоні від 1 до 5.")]
    public int Priority { get; set; }

    public bool IsCompleted { get; set; }
}

public class TaskResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FocusArea { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public int Priority { get; set; }
    public bool IsCompleted { get; set; }
}

public class ReminderCreateDto
{
    [Required(ErrorMessage = "Текст нагадування є обов'язковим.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Текст нагадування має містити від 2 до 100 символів.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Дата нагадування є обов'язковою.")]
    public DateOnly RemindDate { get; set; }

    [Required(ErrorMessage = "Канал нагадування є обов'язковим.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Канал має містити від 2 до 50 символів.")]
    public string Channel { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Важливість нагадування має бути в діапазоні від 1 до 5.")]
    public int Priority { get; set; }

    public bool IsAcknowledged { get; set; }
}

public class ReminderResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly RemindDate { get; set; }
    public string Channel { get; set; } = string.Empty;
    public int Priority { get; set; }
    public bool IsAcknowledged { get; set; }
}