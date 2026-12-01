using Diary.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Diary.Api.Data;

public class DiaryDbContext : DbContext
{
    public DiaryDbContext(DbContextOptions<DiaryDbContext> options) : base(options)
    {
    }

    public DbSet<EventCategory> Categories => Set<EventCategory>();
    public DbSet<DiaryEvent> Events => Set<DiaryEvent>();
    public DbSet<DiaryTask> Tasks => Set<DiaryTask>();
    public DbSet<Reminder> Reminders => Set<Reminder>();
}