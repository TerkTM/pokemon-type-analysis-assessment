using System.Text.Json;
using StullerBackend.Models;

namespace StullerBackend.Services;

public class PokeApiService : IPokeApiService
{
    private readonly HttpClient _httpClient;

    public PokeApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PokemonResponse?> GetPokemon(string pokemonName)
    {
        HttpResponseMessage response = await _httpClient.GetAsync($"pokemon/{pokemonName.ToLower().Trim()}");

        if (!response.IsSuccessStatusCode)
            return null;

        string content = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<PokemonResponse>(content);
    }

    public async Task<TypeResponse?> GetType(string typeName)
    {
        HttpResponseMessage response = await _httpClient.GetAsync($"type/{typeName.ToLower().Trim()}");

        if (!response.IsSuccessStatusCode)
            return null;

        string content = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<TypeResponse>(content);
    }
}