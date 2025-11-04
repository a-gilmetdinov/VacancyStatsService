using System.Text.Json.Serialization;

namespace WebApplication1;
public class HhResponse(int found)
{
    [JsonPropertyName("found")]
    public int Found { get; init; } = found;
}