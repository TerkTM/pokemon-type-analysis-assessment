using StullerBackend.Models;
using StullerBackend.Services;

namespace StullerBackend.Tests;

public class TypeAnalysisServiceUnitTests
{
    private readonly TypeAnalysisService _service = new();

    private static TypeResponse BuildTypeResponse(
    string[]? doubleDamageTo = null,
    string[]? halfDamageTo = null,
    string[]? noDamageTo = null,
    string[]? doubleDamageFrom = null,
    string[]? halfDamageFrom = null,
    string[]? noDamageFrom = null)
    {
        return new TypeResponse
        {
            DamageRelations = new DamageRelations
            {
                DoubleDamageTo = [.. (doubleDamageTo ?? []).Select(n => new TypeInfo { Name = n })],
                HalfDamageTo = [.. (halfDamageTo ?? []).Select(n => new TypeInfo { Name = n })],
                NoDamageTo = [.. (noDamageTo ?? []).Select(n => new TypeInfo { Name = n })],
                DoubleDamageFrom = [.. (doubleDamageFrom ?? []).Select(n => new TypeInfo { Name = n })],
                HalfDamageFrom = [.. (halfDamageFrom ?? []).Select(n => new TypeInfo { Name = n })],
                NoDamageFrom = [.. (noDamageFrom ?? []).Select(n => new TypeInfo { Name = n })]
            }
        };
    }

    [Fact]
    public void Analyze_SingleType_Strengths()
    {
        List<TypeResponse> typeResponses = [
            BuildTypeResponse(
                doubleDamageTo: ["psychic"],
                halfDamageFrom: ["fire"],
                noDamageFrom: ["ground"]
            )
        ];

        TypeAnalysis result = _service.AnalyzeTypes(typeResponses);

        Assert.Contains("psychic", result.Strengths);
        Assert.Contains("fire", result.Strengths);
        Assert.Contains("ground", result.Strengths);
    }

    [Fact]
    public void Analyze_SingleType_Weaknesses()
    {
        List<TypeResponse> typeResponses = [
            BuildTypeResponse(
                doubleDamageFrom: ["grass"],
                halfDamageTo: ["fire"],
                noDamageTo: ["flying"]
            )
        ];

        TypeAnalysis result = _service.AnalyzeTypes(typeResponses);

        Assert.Contains("grass", result.Weaknesses);
        Assert.Contains("fire", result.Weaknesses);
        Assert.Contains("flying", result.Weaknesses);
    }

    [Fact]
    public void Analyze_MultiType_Strengths()
    {
        List<TypeResponse> typeResponses = [
            BuildTypeResponse(
                doubleDamageTo: ["psychic"]
            ),
            BuildTypeResponse(
                doubleDamageTo: ["fire"]
            )
        ];

        TypeAnalysis result = _service.AnalyzeTypes(typeResponses);

        Assert.Contains("psychic", result.Strengths);
        Assert.Contains("fire", result.Strengths);
    }

    [Fact]
    public void Analyze_DuplicateTypes_Strengths()
    {
        List<TypeResponse> typeResponses = [
            BuildTypeResponse(
                doubleDamageTo : ["fire"],
                halfDamageFrom : ["fire"],
                noDamageFrom : ["fire"]
            )
        ];

        TypeAnalysis result = _service.AnalyzeTypes(typeResponses);

        Assert.Single(result.Strengths.Where(s => s == "fire"));
    }

    [Fact]
    public void Analyze_DuplicateTypes_Weaknesses()
    {
        List<TypeResponse> typeResponses = [
            BuildTypeResponse(
                doubleDamageFrom : ["fire"],
                halfDamageTo : ["fire"],
                noDamageTo : ["fire"]
            )
        ];

        TypeAnalysis result = _service.AnalyzeTypes(typeResponses);

        Assert.Single(result.Weaknesses.Where(s => s == "fire"));
    }

    [Fact]
    public void Analyze_EmptyType()
    {
        TypeAnalysis result = _service.AnalyzeTypes([]);

        Assert.Empty(result.Strengths);
        Assert.Empty(result.Weaknesses);
    }
}