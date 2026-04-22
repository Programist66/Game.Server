using System.Text.Json;
using System.Text.Json.Serialization;

namespace Game.Server;
public class GameMessage
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("payload")]
    public JsonElement? Payload { get; set; }
}
