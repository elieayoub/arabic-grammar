using ArabicGrammarApi.Models;
using ArabicGrammarApi.Services;

namespace ArabicGrammarApi.Tests;

public class ArabicGrammarServiceTests
{
    private readonly ArabicGrammarService _service;

    public ArabicGrammarServiceTests()
    {
        _service = new ArabicGrammarService();
    }

    #region Basic Functionality Tests

    [Fact]
    public void CheckGrammar_EmptyText_ReturnsEmptyResponse()
    {
        var result = _service.CheckGrammar("");

        Assert.True(result.IsCorrect);
        Assert.Empty(result.Issues);
        Assert.Empty(result.AppliedRules);
    }

    [Fact]
    public void CheckGrammar_WhitespaceOnly_ReturnsEmptyResponse()
    {
        var result = _service.CheckGrammar("   ");

        Assert.True(result.IsCorrect);
        Assert.Empty(result.Issues);
    }

    [Fact]
    public void CheckGrammar_ReturnsOriginalText()
    {
        var text = "مرحبا";
        var result = _service.CheckGrammar(text);

        Assert.Equal(text, result.OriginalText);
    }

    #endregion

    #region Harakat Detection Tests

    [Fact]
    public void CheckGrammar_WordWithoutHarakat_FlagsAsMissingHarakat()
    {
        var result = _service.CheckGrammar("كتاب");

        Assert.Contains(result.Issues, i => i.IssueType == "MissingHarakat");
        Assert.False(result.IsCorrect);
    }

    [Fact]
    public void CheckGrammar_WordWithHarakat_NoMissingHarakatIssue()
    {
        var result = _service.CheckGrammar("كِتَابٌ");

        Assert.DoesNotContain(result.Issues, i => i.IssueType == "MissingHarakat");
    }

    [Fact]
    public void CheckGrammar_WordWithFatha_DetectsHarakat()
    {
        var result = _service.CheckGrammar("كَتَبَ");

        var harakatRule = result.AppliedRules.FirstOrDefault(r => r.RuleName == "Harakat Presence Check");
        Assert.NotNull(harakatRule);
        Assert.True(harakatRule.Passed);
    }

    [Fact]
    public void CheckGrammar_WordWithKasra_DetectsHarakat()
    {
        var result = _service.CheckGrammar("بِسْمِ");

        var harakatRule = result.AppliedRules.FirstOrDefault(r => r.RuleName == "Harakat Presence Check");
        Assert.NotNull(harakatRule);
        Assert.True(harakatRule.Passed);
    }

    [Fact]
    public void CheckGrammar_WordWithDamma_DetectsHarakat()
    {
        var result = _service.CheckGrammar("يَكْتُبُ");

        var harakatRule = result.AppliedRules.FirstOrDefault(r => r.RuleName == "Harakat Presence Check");
        Assert.NotNull(harakatRule);
        Assert.True(harakatRule.Passed);
    }

    [Fact]
    public void CheckGrammar_WordWithShadda_DetectsHarakat()
    {
        var result = _service.CheckGrammar("يَسُوعَ");

        var shaddaRule = result.AppliedRules.FirstOrDefault(r => r.RuleName == "Harakat Presence Check");
        Assert.NotNull(shaddaRule);
        Assert.True(shaddaRule.Passed);
    }

    #endregion

    #region Sun Letters (Al-Shamsiyya) Tests

    [Theory]
    [InlineData("الشمس", 'ش')]
    [InlineData("النور", 'ن')]
    [InlineData("الرحمن", 'ر')]
    [InlineData("السلام", 'س')]
    [InlineData("التوبة", 'ت')]
    public void CheckGrammar_WordWithSunLetter_AppliesSunLetterRule(string word, char expectedSunLetter)
    {
        var result = _service.CheckGrammar(word);

        var sunLetterRule = result.AppliedRules.FirstOrDefault(r => r.RuleName == "Sun Letters Rule (Al-Shamsiyya)");
        Assert.NotNull(sunLetterRule);
        Assert.Contains(expectedSunLetter.ToString(), sunLetterRule.Details);
    }

    #endregion

    #region Moon Letters (Al-Qamariyya) Tests

    [Theory]
    [InlineData("القمر", 'ق')]
    [InlineData("الكتاب", 'ك')]
    [InlineData("البيت", 'ب')]
    [InlineData("الجنة", 'ج')]
    [InlineData("العلم", 'ع')]
    public void CheckGrammar_WordWithMoonLetter_AppliesMoonLetterRule(string word, char expectedMoonLetter)
    {
        var result = _service.CheckGrammar(word);

        var moonLetterRule = result.AppliedRules.FirstOrDefault(r => r.RuleName == "Moon Letters Rule (Al-Qamariyya)");
        Assert.NotNull(moonLetterRule);
        Assert.Contains(expectedMoonLetter.ToString(), moonLetterRule.Details);
    }

    #endregion

    #region Taa Marbuta Tests

    [Fact]
    public void CheckGrammar_WordWithTaaMarbuta_AppliesTaaMarbutaRule()
    {
        var result = _service.CheckGrammar("مدرسة");

        var taaRule = result.AppliedRules.FirstOrDefault(r => r.RuleName == "Taa Marbuta Rules");
        Assert.NotNull(taaRule);
        Assert.True(taaRule.Passed);
    }

    [Fact]
    public void CheckGrammar_WordWithoutTaaMarbuta_NoTaaMarbutaRule()
    {
        var result = _service.CheckGrammar("كتاب");

        var taaRule = result.AppliedRules.FirstOrDefault(r => r.RuleName == "Taa Marbuta Rules");
        Assert.Null(taaRule);
    }

    #endregion

    #region Hamza Tests

    [Theory]
    [InlineData("إيمان")]
    [InlineData("إنجيل")]
    [InlineData("مؤمن")]
    [InlineData("سائل")]
    public void CheckGrammar_WordWithHamza_AppliesHamzaRule(string word)
    {
        var result = _service.CheckGrammar(word);

        var hamzaRule = result.AppliedRules.FirstOrDefault(r => r.RuleName == "Hamza Rules");
        Assert.NotNull(hamzaRule);
    }

    [Fact]
    public void CheckGrammar_WordWithMaddaAlef_AppliesHamzaRule()
    {
        var result = _service.CheckGrammar("آمن");

        // Madda alef (آ) is detected as part of Hamza rules
        var hamzaRule = result.AppliedRules.FirstOrDefault(r => r.RuleName == "Hamza Rules");
        Assert.NotNull(hamzaRule);
    }

    #endregion

    #region Tanwin Tests

    [Theory]
    [InlineData("كتابًا")]
    [InlineData("بيتٌ")]
    [InlineData("قلمٍ")]
    public void CheckGrammar_WordWithTanwin_AppliesTanwinRule(string word)
    {
        var result = _service.CheckGrammar(word);

        var tanwinRule = result.AppliedRules.FirstOrDefault(r => r.Category == "Tanwin");
        Assert.NotNull(tanwinRule);
    }

    #endregion

    #region Shadda Tests

    [Fact]
    public void CheckGrammar_ShaddaAtWordStart_FlagsAsIssue()
    {
        var result = _service.CheckGrammar("ّكتاب");

        Assert.Contains(result.Issues, i => i.IssueType == "ShaddaPosition");
    }

    [Fact]
    public void CheckGrammar_ValidShaddaPlacement_NoIssue()
    {
        var result = _service.CheckGrammar("مُعَلِّم");

        Assert.DoesNotContain(result.Issues, i => i.IssueType == "ShaddaPosition");
        Assert.DoesNotContain(result.Issues, i => i.IssueType == "ShaddaOnHaraka");
    }

    #endregion

    #region Sentence Structure Tests

    [Fact]
    public void CheckGrammar_MultiplWords_AppliesSentenceStructureRule()
    {
        var result = _service.CheckGrammar("الكتاب جميل");

        var structureRule = result.AppliedRules.FirstOrDefault(r => r.RuleName == "Basic Sentence Structure");
        Assert.NotNull(structureRule);
        Assert.Contains("2", structureRule.Details);
    }

    [Fact]
    public void CheckGrammar_MultipleWords_AppliesWordOrderAnalysis()
    {
        var result = _service.CheckGrammar("ذهب الولد إلى المدرسة");

        var orderRule = result.AppliedRules.FirstOrDefault(r => r.RuleName == "Word Order Analysis");
        Assert.NotNull(orderRule);
    }

    #endregion

    #region Correction Generation Tests

    [Fact]
    public void CheckGrammar_WordWithoutHarakat_GeneratesCorrection()
    {
        var result = _service.CheckGrammar("كتاب");

        Assert.NotEmpty(result.Corrections);
        Assert.Contains(result.Corrections, c => c.OriginalWord == "كتاب");
    }

    [Fact]
    public void CheckGrammar_WordWithHarakat_NoCorrection()
    {
        var result = _service.CheckGrammar("كِتَابٌ");

        Assert.Empty(result.Corrections);
    }

    [Fact]
    public void CheckGrammar_CorrectionHasExplanation()
    {
        var result = _service.CheckGrammar("مدرسة");

        if (result.Corrections.Any())
        {
            var correction = result.Corrections.First();
            Assert.False(string.IsNullOrEmpty(correction.Explanation));
            Assert.False(string.IsNullOrEmpty(correction.ExplanationArabic));
        }
    }

    #endregion

    #region GetHarakatInfo Tests

    [Fact]
    public void GetHarakatInfo_ReturnsAllHarakat()
    {
        var harakatInfo = _service.GetHarakatInfo();

        Assert.NotEmpty(harakatInfo);
        Assert.Contains(harakatInfo, h => h.Name == "Fatha");
        Assert.Contains(harakatInfo, h => h.Name == "Damma");
        Assert.Contains(harakatInfo, h => h.Name == "Kasra");
        Assert.Contains(harakatInfo, h => h.Name == "Sukun");
        Assert.Contains(harakatInfo, h => h.Name == "Shadda");
    }

    [Fact]
    public void GetHarakatInfo_EachHarakatHasArabicName()
    {
        var harakatInfo = _service.GetHarakatInfo();

        foreach (var harakat in harakatInfo)
        {
            Assert.False(string.IsNullOrEmpty(harakat.NameArabic));
        }
    }

    #endregion

    #region Edge Cases

    [Fact]
    public void CheckGrammar_NonArabicText_ReturnsCorrectResponse()
    {
        var result = _service.CheckGrammar("Hello World");

        Assert.True(result.IsCorrect);
        Assert.Empty(result.Issues);
    }

    [Fact]
    public void CheckGrammar_MixedArabicAndNonArabic_ProcessesArabicOnly()
    {
        var result = _service.CheckGrammar("Hello كتاب World");

        Assert.Contains(result.AppliedRules, r => r.RuleName == "Harakat Presence Check");
    }

    [Fact]
    public void CheckGrammar_VeryLongText_HandlesCorrectly()
    {
        var longText = string.Join(" ", Enumerable.Repeat("كتاب", 100));
        var result = _service.CheckGrammar(longText);

        Assert.NotNull(result);
        Assert.Equal(longText, result.OriginalText);
    }

    #endregion
}
