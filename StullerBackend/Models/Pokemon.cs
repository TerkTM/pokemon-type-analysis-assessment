using System.Text.Json.Serialization;

namespace StullerBackend.Models;

public class PokemonResponse
{
    [JsonPropertyName("types")]
    public List<PokemonTypeSlot> Types { get; set; } = [];
}

public class PokemonTypeSlot
{
    [JsonPropertyName("type")]
    public PokemonTypeInfo Type { get; set; } = new();
}

public class PokemonTypeInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}