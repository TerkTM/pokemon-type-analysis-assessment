# stuller-backend

A .NET 10 console application that determines a Pokémon's type strengths and weaknesses using the [PokéAPI](https://pokeapi.co/).

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Getting Started

1. Clone the repository: `git clone https://github.com/TerkTM/pokemon-type-analysis-assessment.git`
2. Navigate to the project folder: `cd pokemon-type-analysis-assessment`
3. Run the app: `dotnet run --project StullerBackend`

## Using The Console App

When prompted, enter a Pokémon name (case insensitive). The console app will display the Pokémon's strengths and weaknesses against other types.

Example input/output:

```
Enter a Pokémon name: charizard

Your Charizard is strong against Bug, Fairy, Fighting, Fire, Grass, Ground, Ice, and Steel type Pokémon.

Your Charizard is weak against Dragon, Electric, Fire, Ground, Ice, Rock, Steel, and Water type Pokémon.

Time to get out there and start battling!
```

## Strengths and Weaknesses Analysis

A Pokémon's type is considered **strong** against another type if it:

- does double damage to the other type
- takes no damage from the other type
- takes half damage from the other type

A Pokémon's type is considered **weak** against another type if it:

- does no damage to the other type
- does half damage to the other type
- takes double damage from the other type

For multi-type Pokémon, damage relations from both types are combined and deduplicated.

## Running Unit Tests

1. Run the unit tests: `dotnet test`

## Project Structure

I did not create a `PokeApiServiceUnitTests.cs` because it is almost exclusively HTTP requests.

- `stuller-backend/`
  - `StullerBackend/`
    - `Models/`
      - `PokemonResponse.cs` # /pokemon/{name} API response
      - `TypeResponse.cs` # /type/{number} API response
      - `TypeAnalysisResult.cs` # Analyzed strengths and weaknesses
    - `Services/`
      - `IPokeApiService.cs` # Interface for PokéAPI HTTP calls
      - `ITypeAnalysisService.cs` # Interface for strength/weakness analysis
      - `PokeApiService.cs` # Fetches Pokémon and type data from PokéAPI
      - `TypeAnalysisService.cs` # Analyzes strengths and weaknesses
    - `Program.cs` # Entry point, dependency injection, and user interaction
  - `StullerBackend.Tests/`
    - `TypeAnalysisServiceUnitTests.cs` # Unit tests for TypeAnalysisService
