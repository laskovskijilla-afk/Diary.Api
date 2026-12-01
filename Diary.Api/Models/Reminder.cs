using System.ComponentModel.DataAnnotations;

namespace Diary.Api.Models;

public class Reminder
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Текст нагадування є обов'язковим.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Текст нагадування має містити від 2 до 100 символів.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Дата нагадування є обов'язковою.")]
    public DateOnly RemindDate { get; set; }

    [Required(ErrorMessage = "Канал нагадування є обов'язковим.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Канал нагадування має містити від 2 до 50 символів.")]
    public string Channel { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Важливість нагадування має бути в діапазоні від 1 до 5.")]
    public int Priority { get; set; }

    public bool IsAcknowledged { get; set; }
}