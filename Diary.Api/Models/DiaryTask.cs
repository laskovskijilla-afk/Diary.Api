using System.ComponentModel.DataAnnotations;

namespace Diary.Api.Models;

public class DiaryTask
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва завдання є обов'язковою.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва завдання має містити від 2 до 100 символів.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Розділ щоденника є обов'язковим.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Поле має містити від 2 до 100 символів.")]
    public string FocusArea { get; set; } = string.Empty;

    [Required(ErrorMessage = "Кінцева дата завдання є обов'язковою.")]
    public DateOnly DueDate { get; set; }

    [Range(1, 5, ErrorMessage = "Пріоритет завдання має бути в діапазоні від 1 до 5.")]
    public int Priority { get; set; }

    public bool IsCompleted { get; set; }
}