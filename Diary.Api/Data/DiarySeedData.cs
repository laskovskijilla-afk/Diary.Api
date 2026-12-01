using Diary.Api.Models;

namespace Diary.Api.Data;

public static class DiarySeedData
{
    public static void Initialize(DiaryDbContext context)
    {
        if (context.Categories.Any() || context.Events.Any() || context.Tasks.Any() || context.Reminders.Any())
        {
            return;
        }

        var categories = new List<EventCategory>
        {
            new() { Id = 1, Name = "Навчання", DefaultPriority = 4 },
            new() { Id = 2, Name = "Робота", DefaultPriority = 4 },
            new() { Id = 3, Name = "Зустрічі", DefaultPriority = 3 },
            new() { Id = 4, Name = "Особисте", DefaultPriority = 2 },
            new() { Id = 5, Name = "Здоров'я", DefaultPriority = 4 },
            new() { Id = 6, Name = "Проєкти", DefaultPriority = 5 }
        };
        context.Categories.AddRange(categories);

        var events = new List<DiaryEvent>
        {
            new() { Id = 1, Title = "Захист проєкту з веб-API", Category = "Навчання", EventDate = new DateOnly(2026, 12, 8), Priority = 5, Location = "Аудиторія 304" },
            new() { Id = 2, Title = "Щотижнева нарада команди", Category = "Робота", EventDate = new DateOnly(2026, 12, 9), Priority = 4, Location = "Офіс, зал B" },
            new() { Id = 3, Title = "Зустріч із наставником", Category = "Зустрічі", EventDate = new DateOnly(2026, 12, 10), Priority = 3, Location = "Онлайн-зустріч" },
            new() { Id = 4, Title = "Плановий огляд у стоматолога", Category = "Здоров'я", EventDate = new DateOnly(2026, 12, 11), Priority = 4, Location = "Клініка Центр" },
            new() { Id = 5, Title = "Демонстрація модуля щоденника", Category = "Проєкти", EventDate = new DateOnly(2026, 12, 12), Priority = 5, Location = "Конференц-зал" },
            new() { Id = 6, Title = "Вечірня прогулянка в парку", Category = "Особисте", EventDate = new DateOnly(2026, 12, 13), Priority = 2, Location = "Голосіївський парк" },
            new() { Id = 7, Title = "Практичне заняття з архітектури", Category = "Навчання", EventDate = new DateOnly(2026, 12, 14), Priority = 4, Location = "Аудиторія 210" },
            new() { Id = 8, Title = "Перевірка релізу перед здачею", Category = "Проєкти", EventDate = new DateOnly(2026, 12, 15), Priority = 5, Location = "Робоче місце" }
        };
        context.Events.AddRange(events);

        var tasks = new List<DiaryTask>
        {
            new() { Id = 1, Title = "Підготувати презентацію до захисту", FocusArea = "Навчання", DueDate = new DateOnly(2026, 12, 7), Priority = 5, IsCompleted = false },
            new() { Id = 2, Title = "Оновити документацію контролерів", FocusArea = "Проєкти", DueDate = new DateOnly(2026, 12, 8), Priority = 4, IsCompleted = true },
            new() { Id = 3, Title = "Підсумувати нотатки з наради", FocusArea = "Робота", DueDate = new DateOnly(2026, 12, 9), Priority = 3, IsCompleted = false },
            new() { Id = 4, Title = "Перевірити сценарії валідації DTO", FocusArea = "Проєкти", DueDate = new DateOnly(2026, 12, 10), Priority = 4, IsCompleted = true },
            new() { Id = 5, Title = "Записати план читання на тиждень", FocusArea = "Особисте", DueDate = new DateOnly(2026, 12, 11), Priority = 2, IsCompleted = false },
            new() { Id = 6, Title = "Пройти ранкову розминку та пробіжку", FocusArea = "Здоров'я", DueDate = new DateOnly(2026, 12, 12), Priority = 3, IsCompleted = true },
            new() { Id = 7, Title = "Узгодити список питань до зустрічі", FocusArea = "Зустрічі", DueDate = new DateOnly(2026, 12, 13), Priority = 3, IsCompleted = false },
            new() { Id = 8, Title = "Фінально перевірити репозиторій", FocusArea = "Навчання", DueDate = new DateOnly(2026, 12, 15), Priority = 5, IsCompleted = false }
        };
        context.Tasks.AddRange(tasks);

        var reminders = new List<Reminder>
        {
            new() { Id = 1, Title = "Надіслати тези доповіді", RemindDate = new DateOnly(2026, 12, 6), Channel = "Push", Priority = 4, IsAcknowledged = false },
            new() { Id = 2, Title = "Випити води після обіду", RemindDate = new DateOnly(2026, 12, 7), Channel = "Email", Priority = 2, IsAcknowledged = true },
            new() { Id = 3, Title = "Підтвердити участь у нараді", RemindDate = new DateOnly(2026, 12, 8), Channel = "Push", Priority = 4, IsAcknowledged = false },
            new() { Id = 4, Title = "Зробити резервну копію нотаток", RemindDate = new DateOnly(2026, 12, 9), Channel = "Calendar", Priority = 3, IsAcknowledged = true },
            new() { Id = 5, Title = "Нагадування про візит до лікаря", RemindDate = new DateOnly(2026, 12, 10), Channel = "SMS", Priority = 5, IsAcknowledged = false },
            new() { Id = 6, Title = "Перевірити статус виконання завдань", RemindDate = new DateOnly(2026, 12, 11), Channel = "Push", Priority = 3, IsAcknowledged = false },
            new() { Id = 7, Title = "Підготувати тестові дані для API", RemindDate = new DateOnly(2026, 12, 12), Channel = "Email", Priority = 4, IsAcknowledged = true },
            new() { Id = 8, Title = "Запланувати цілі на наступний тиждень", RemindDate = new DateOnly(2026, 12, 14), Channel = "Calendar", Priority = 3, IsAcknowledged = false }
        };
        context.Reminders.AddRange(reminders);

        context.SaveChanges();
    }
}