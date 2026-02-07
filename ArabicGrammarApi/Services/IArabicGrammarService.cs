using ArabicGrammarApi.Models;

namespace ArabicGrammarApi.Services;

public interface IArabicGrammarService
{
    GrammarCheckResponse CheckGrammar(string text);
    List<HarakatInfo> GetHarakatInfo();
}
