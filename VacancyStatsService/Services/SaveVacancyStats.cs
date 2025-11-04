namespace WebApplication1;

using System.Net.Http;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

public static class SaveVacancyStats
{
    private const string HhApiUrl = "https://api.hh.ru/vacancies?text=C%23%20Developer&schedule=remote&per_page=100";

    public static async Task SaveAsync(AppDbContext dbContext, HttpClient httpClient)
    {
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MyVacancyApp/1.0");
        try
        {
            var response = await httpClient.GetAsync(HhApiUrl, HttpCompletionOption.ResponseHeadersRead);
        
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"HH API error {response.StatusCode}: {errorContent}");
            }

            var json = await response.Content.ReadAsStringAsync();
            var hhResponse = JsonSerializer.Deserialize<HhResponse>(json);

            if (hhResponse == null || hhResponse.Found < 0)
                throw new Exception("Invalid response from HH API");

            var today = DateTime.Today;
            var existing = await dbContext.VacancyStats
                .FirstOrDefaultAsync(v => v.Date == today);

            if (existing != null)
            {
                existing.Vacancies = hhResponse.Found;
            }
            else
            {
                dbContext.VacancyStats.Add(new VacancyStats
                {
                    Date = today,
                    Vacancies = hhResponse.Found
                });
            }

            await dbContext.SaveChangesAsync();
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
        {
            throw new Exception("Request timed out. Check network or API availability.", ex);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in SaveVacancyStats: {ex.Message}");
            throw;
        }
    }
}
