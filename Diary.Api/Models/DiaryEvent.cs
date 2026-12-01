using System.ComponentModel.DataAnnotations;

namespace Diary.Api.Models;

public class DiaryEvent
{
    public int Id { get; set; }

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