namespace WebApplication1;

using Microsoft.EntityFrameworkCore;
using System.Text.Json;

public static class GetVacancyStats
{
    public static async Task<string> GetAsync(AppDbContext dbContext)
    {
        var stats = await dbContext.VacancyStats
            .OrderBy(v => v.Date)
            .ToListAsync();

        return JsonSerializer.Serialize(stats, new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        });
    }
}
