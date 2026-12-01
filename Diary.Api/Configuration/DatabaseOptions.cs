using System.ComponentModel.DataAnnotations;

namespace Diary.Api.Configuration;

public class DatabaseOptions
{
    public const string SectionName = "DatabaseOptions";

    [Required(ErrorMessage = "Назва бази даних є обов'язковою.")]
    [MinLength(4, ErrorMessage = "Назва бази даних повинна містити щонайменше 4 символи.")]
    public string DatabaseName { get; set; } = string.Empty;
}