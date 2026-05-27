using StullerBackend.Models;

namespace StullerBackend.Services;

public interface ITypeAnalysisService
{
    TypeAnalysis AnalyzeTypes(IEnumerable<TypeResponse> typeResponses);
}