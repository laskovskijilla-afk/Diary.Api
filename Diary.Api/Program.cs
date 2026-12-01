using Diary.Api.Configuration;
using Diary.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<DatabaseOptions>()
    .Bind(builder.Configuration.GetSection(DatabaseOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddDbContext<DiaryDbContext>((serviceProvider, options) =>
{
    var dbOptions = serviceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value;
    if (string.IsNullOrWhiteSpace(dbOptions.DatabaseName) || dbOptions.DatabaseName.Trim().Length < 4)
    {
        throw new InvalidOperationException("Помилка: Некоректна назва бази даних.");
    }

    options.UseInMemoryDatabase(dbOptions.DatabaseName.Trim());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

try
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<DiaryDbContext>();
    DiarySeedData.Initialize(context);
}
catch (OptionsValidationException ex)
{
    Console.WriteLine("Помилка: Некоректна назва бази даних.");
    foreach (var failure in ex.Failures)
    {
        Console.WriteLine($"Деталі: {failure}");
    }
    return;
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка: Некоректна назва бази даних. {ex.Message}");
    return;
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

try
{
    app.Run();
}
catch (OptionsValidationException ex)
{
    Console.WriteLine("Помилка: Некоректна назва бази даних.");
    foreach (var failure in ex.Failures)
    {
        Console.WriteLine($"Деталі: {failure}");
    }
}