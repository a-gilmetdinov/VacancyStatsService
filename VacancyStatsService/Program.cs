using Microsoft.EntityFrameworkCore;
using WebApplication1;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSqlConnection")));

builder.Services.AddHttpClient();

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

app.MapPost("/save-stats", async (AppDbContext db, HttpClient client) =>
{
    await SaveVacancyStats.SaveAsync(db, client);
    return Results.Ok("Stats saved successfully.");
});

app.MapGet("/get-stats", async (AppDbContext db) =>
{
    var json = await GetVacancyStats.GetAsync(db);
    return Results.Content(json, "application/json");
});

app.Run();