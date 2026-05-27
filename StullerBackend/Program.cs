using Microsoft.Extensions.DependencyInjection;
using StullerBackend.Models;
using StullerBackend.Services;

ServiceCollection services = new();

services.AddHttpClient<IPokeApiService, PokeApiService>(client =>
{
    client.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
});

services.AddTransient<ITypeAnalysisService, TypeAnalysisService>();

ServiceProvider serviceProvider = services.BuildServiceProvider();

IPokeApiService pokeApiService = serviceProvider.GetRequiredService<IPokeApiService>();
ITypeAnalysisService typeAnalysisService = serviceProvider.GetRequiredService<ITypeAnalysisService>();

Console.Write("\nEnter a Pokémon name: ");

string? input = Console.ReadLine();

if (string.IsNullOrEmpty(input))
{
    Console.WriteLine("\nNo Pokémon name entered.\n");
    return;
}
else
{
    input = input.ToLower();
}

try
{
    PokemonResponse? pokemon = await pokeApiService.GetPokemon(input);

    string capitalizedInput = char.ToUpper(input[0]) + input[1..];

    if (pokemon == null)
    {
        Console.WriteLine($"\nThe Pokémon {capitalizedInput} could not be found. Please check the name you entered and try again.\n");
        return;
    }

    List<string> typeNames = [.. pokemon.Types.Select(t => t.Type.Name)];

    List<TypeResponse> typeResponses = [];

    foreach (string typeName in typeNames)
    {
        TypeResponse? tr = await pokeApiService.GetType(typeName);

        if (tr != null)
            typeResponses.Add(tr);
    }

    if (typeResponses.Count < 1)
    {
        Console.WriteLine($"\nCould not retrieve type information for {capitalizedInput}.\n");
        return;
    }

    TypeAnalysis damageResults = typeAnalysisService.AnalyzeTypes(typeResponses);

    string strengthsText = string.Empty;

    if (damageResults.Strengths.Count == 1)
    {
        strengthsText = char.ToUpper(damageResults.Strengths[0][0]) + damageResults.Strengths[0][1..];
    }
    else if (damageResults.Strengths.Count > 1)
    {
        List<string> capitalizedStrengths = [.. damageResults.Strengths.Select(s => char.ToUpper(s[0]) + s[1..])];
        strengthsText = string.Join(", ", capitalizedStrengths[..^1]) + ", and " + capitalizedStrengths[^1];
    }

    if (string.IsNullOrEmpty(strengthsText))
        Console.WriteLine($"\nYour {capitalizedInput} is not strong against any types of Pokémon.");
    else
        Console.WriteLine($"\nYour {capitalizedInput} is strong against {strengthsText} type Pokémon.");

    string weaknessesText = string.Empty;

    if (damageResults.Weaknesses.Count == 1)
    {
        weaknessesText = char.ToUpper(damageResults.Weaknesses[0][0]) + damageResults.Weaknesses[0][1..];
    }
    else if (damageResults.Weaknesses.Count > 1)
    {
        List<string> capitalizedWeaknesses = [.. damageResults.Weaknesses.Select(w => char.ToUpper(w[0]) + w[1..])];
        weaknessesText = string.Join(", ", capitalizedWeaknesses[..^1]) + ", and " + capitalizedWeaknesses[^1];
    }

    if (string.IsNullOrEmpty(weaknessesText))
        Console.WriteLine($"\nYour {capitalizedInput} is not weak against any types of Pokémon.");
    else
        Console.WriteLine($"\nYour {capitalizedInput} is weak against {weaknessesText} type Pokémon.");

    Console.WriteLine("\nTime to get out there and start battling!\n");
}
catch (HttpRequestException)
{
    Console.WriteLine("\nA network error occurred. Please check your internet connection and try again.\n");
}
catch (TaskCanceledException)
{
    Console.WriteLine("\nThe request timed out. Please try again.\n");
}