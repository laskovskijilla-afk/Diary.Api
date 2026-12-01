using System.ComponentModel.DataAnnotations;

namespace Diary.Api.Models;

public class EventCategory
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Назва категорії є обов'язковою.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Назва категорії має містити від 2 до 60 символів.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Пріоритет категорії має бути в межах від 1 до 5.")]
    public int DefaultPriority { get; set; } = 3;
}