namespace WebApplication1;

using System.Text.Json.Serialization;

public class VacancyStats
{
    public int Id { get; set; }

    [JsonPropertyName("date")]
    public DateTime Date { get; set; }

    [JsonPropertyName("vacancies")]
    public int Vacancies { get; set; }
}
