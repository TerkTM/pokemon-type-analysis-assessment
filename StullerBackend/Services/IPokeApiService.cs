using StullerBackend.Models;

namespace StullerBackend.Services;

public interface IPokeApiService
{
    Task<PokemonResponse?> GetPokemon(string pokemonName);
    Task<TypeResponse?> GetType(string typeName);
}