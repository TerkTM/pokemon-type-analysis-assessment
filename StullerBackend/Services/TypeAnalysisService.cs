using StullerBackend.Models;

namespace StullerBackend.Services;

public class TypeAnalysisService : ITypeAnalysisService
{
    public TypeAnalysis AnalyzeTypes(IEnumerable<TypeResponse> typeResponses)
    {
        HashSet<string> strengths = new();
        HashSet<string> weaknesses = new();

        foreach (TypeResponse typeResponse in typeResponses)
        {
            DamageRelations dr = typeResponse.DamageRelations;

            foreach (TypeInfo t in dr.DoubleDamageTo) strengths.Add(t.Name);
            foreach (TypeInfo t in dr.HalfDamageFrom) strengths.Add(t.Name);
            foreach (TypeInfo t in dr.NoDamageFrom) strengths.Add(t.Name);

            foreach (TypeInfo t in dr.DoubleDamageFrom) weaknesses.Add(t.Name);
            foreach (TypeInfo t in dr.HalfDamageTo) weaknesses.Add(t.Name);
            foreach (TypeInfo t in dr.NoDamageTo) weaknesses.Add(t.Name);
        }

        return new TypeAnalysis
        {
            Strengths = [.. strengths.Order()],
            Weaknesses = [.. weaknesses.Order()]
        };
    }
}