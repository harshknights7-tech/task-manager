using aspnet_api.Data;
using aspnet_api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TasksDb"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await SeedDatabaseAsync(app);

app.Run();

static async Task SeedDatabaseAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (await context.Tasks.AnyAsync())
    {
        return;
    }

    context.Tasks.AddRange(
        new TaskItem
        {
            Title = "Review onboarding documents",
            Description = "Ensure all new hire forms are complete.",
            CreatedAtUtc = DateTime.UtcNow,
            DueDateUtc = DateTime.UtcNow.AddDays(2)
        },
        new TaskItem
        {
            Title = "Prepare status update",
            Description = "Summarize this week's project milestones.",
            CreatedAtUtc = DateTime.UtcNow.AddHours(-12),
            DueDateUtc = DateTime.UtcNow.AddDays(1),
            IsCompleted = false
        },
        new TaskItem
        {
            Title = "Close completed support tickets",
            Description = "Verify responses and transition tickets.",
            CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
            IsCompleted = true
        }
    );

    await context.SaveChangesAsync();
}
