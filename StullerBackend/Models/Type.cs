using System.Text.Json.Serialization;

namespace StullerBackend.Models;

public class TypeResponse
{
    [JsonPropertyName("damage_relations")]
    public DamageRelations DamageRelations { get; set; } = new();
}

public class DamageRelations
{
    [JsonPropertyName("double_damage_from")]
    public List<TypeInfo> DoubleDamageFrom { get; set; } = [];

    [JsonPropertyName("double_damage_to")]
    public List<TypeInfo> DoubleDamageTo { get; set; } = [];

    [JsonPropertyName("half_damage_from")]
    public List<TypeInfo> HalfDamageFrom { get; set; } = [];

    [JsonPropertyName("half_damage_to")]
    public List<TypeInfo> HalfDamageTo { get; set; } = [];

    [JsonPropertyName("no_damage_from")]
    public List<TypeInfo> NoDamageFrom { get; set; } = [];

    [JsonPropertyName("no_damage_to")]
    public List<TypeInfo> NoDamageTo { get; set; } = [];
}

public class TypeInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}