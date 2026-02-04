using WebUI.Components;
using Infrastructure;
using Application;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Get connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Add Application and Infrastructure services
builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);


var app = builder.Build();

// Apply migrations and seed data on startup
await using (var scope = app.Services.CreateAsyncScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<LessonioDbContext>();
        var logger = services.GetRequiredService<ILogger<Program>>();

        logger.LogInformation("Applying database migrations...");
        await context.Database.MigrateAsync();
        logger.LogInformation("Database migrations applied successfully.");

        // Seed initial data if needed
        await SeedDataAsync(context, logger);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
        throw;
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

static async Task SeedDataAsync(LessonioDbContext context, ILogger logger)
{
    // Check if database is already seeded
    if (await context.Trainers.AnyAsync())
    {
        logger.LogInformation("Database already seeded.");
        return;
    }

    logger.LogInformation("Seeding database...");

    // Seed a sample trainer
    var trainer = new DorpspraktijkLessonio.Domain.Entities.Trainer
    {
        Id = Guid.NewGuid(),
        FirstName = "John",
        LastName = "Doe",
        Email = "trainer@lessonio.com"
    };

    context.Trainers.Add(trainer);

    // Seed a sample client
    var client = new DorpspraktijkLessonio.Domain.Entities.Client
    {
        Id = Guid.NewGuid(),
        FirstName = "Jane",
        LastName = "Smith",
        Email = "client@lessonio.com",
        CreatedAt = DateTime.UtcNow
    };

    context.Clients.Add(client);

    await context.SaveChangesAsync();
    logger.LogInformation("Database seeded successfully.");
}
