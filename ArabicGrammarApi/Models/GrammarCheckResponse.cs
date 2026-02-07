namespace ArabicGrammarApi.Models;

public class GrammarCheckResponse
{
    public string OriginalText { get; set; } = string.Empty;
    public string CorrectedText { get; set; } = string.Empty;
    public string TextWithHarakat { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public List<GrammarIssue> Issues { get; set; } = new();
    public List<AppliedRule> AppliedRules { get; set; } = new();
    public List<CorrectionDetail> Corrections { get; set; } = new();
}

public class CorrectionDetail
{
    public string OriginalWord { get; set; } = string.Empty;
    public string CorrectedWord { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
    public string ExplanationArabic { get; set; } = string.Empty;
    public string CorrectionType { get; set; } = string.Empty;
}

public class GrammarIssue
{
    public string Word { get; set; } = string.Empty;
    public int Position { get; set; }
    public string IssueType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionArabic { get; set; } = string.Empty;
    public string Suggestion { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string RuleNameArabic { get; set; } = string.Empty;
}

public class AppliedRule
{
    public string RuleName { get; set; } = string.Empty;
    public string RuleNameArabic { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionArabic { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool Passed { get; set; }
    public string Details { get; set; } = string.Empty;
}
