using ArabicGrammarApi.Models;
using ArabicGrammarApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace ArabicGrammarApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GrammarController : ControllerBase
{
    private readonly IArabicGrammarService _grammarService;

    public GrammarController(IArabicGrammarService grammarService)
    {
        _grammarService = grammarService;
    }

    [HttpPost("check")]
    public ActionResult<GrammarCheckResponse> CheckGrammar([FromBody] GrammarCheckRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return BadRequest(new { message = "Text is required", messageArabic = "النص مطلوب" });
        }

        var result = _grammarService.CheckGrammar(request.Text);
        return Ok(result);
    }

    [HttpGet("harakat")]
    public ActionResult<List<HarakatInfo>> GetHarakatInfo()
    {
        var harakat = _grammarService.GetHarakatInfo();
        return Ok(harakat);
    }

    [HttpGet("rules")]
    public ActionResult<object> GetGrammarRules()
    {
        var rules = new
        {
            Categories = new[]
            {
                new
                {
                    Name = "Harakat (الحركات)",
                    NameArabic = "الحركات",
                    Description = "Vowel marks that indicate pronunciation",
                    DescriptionArabic = "علامات تدل على طريقة نطق الحروف",
                    Rules = new[]
                    {
                        new { Rule = "Fatha (فَتْحَة) - Short 'a' sound", RuleArabic = "الفَتْحَة - صوت 'أَ' القصير" },
                        new { Rule = "Damma (ضَمَّة) - Short 'u' sound", RuleArabic = "الضَمَّة - صوت 'أُ' القصير" },
                        new { Rule = "Kasra (كَسْرَة) - Short 'i' sound", RuleArabic = "الكَسْرَة - صوت 'إِ' القصير" },
                        new { Rule = "Sukun (سُكُون) - No vowel", RuleArabic = "السُكُون - عدم وجود حركة" },
                        new { Rule = "Shadda (شَدَّة) - Consonant doubling", RuleArabic = "الشَدَّة - تضعيف الحرف" }
                    }
                },
                new
                {
                    Name = "Tanwin (التنوين)",
                    NameArabic = "التنوين",
                    Description = "Nunation marks indicating indefiniteness",
                    DescriptionArabic = "علامات تدل على التنكير",
                    Rules = new[]
                    {
                        new { Rule = "Fathatan (فَتْحَتَان) - 'an' sound", RuleArabic = "تنوين الفتح - صوت 'أً'" },
                        new { Rule = "Dammatan (ضَمَّتَان) - 'un' sound", RuleArabic = "تنوين الضم - صوت 'أٌ'" },
                        new { Rule = "Kasratan (كَسْرَتَان) - 'in' sound", RuleArabic = "تنوين الكسر - صوت 'إٍ'" }
                    }
                },
                new
                {
                    Name = "Al-Shamsiyya & Al-Qamariyya (الحروف الشمسية والقمرية)",
                    NameArabic = "الحروف الشمسية والقمرية",
                    Description = "Sun and Moon letters affect pronunciation of 'ال'",
                    DescriptionArabic = "الحروف الشمسية والقمرية تؤثر على نطق 'ال'",
                    Rules = new[]
                    {
                        new { Rule = "Sun letters cause assimilation of 'ل' with shadda", RuleArabic = "الحروف الشمسية تُدغم فيها اللام مع الشدة" },
                        new { Rule = "Moon letters keep 'ل' pronounced with sukun", RuleArabic = "الحروف القمرية تُبقي اللام ساكنة" }
                    }
                },
                new
                {
                    Name = "Hamza (الهمزة)",
                    NameArabic = "الهمزة",
                    Description = "Glottal stop rules",
                    DescriptionArabic = "قواعد الهمزة",
                    Rules = new[]
                    {
                        new { Rule = "Initial Hamza on/under Alef based on vowel", RuleArabic = "الهمزة الأولى على/تحت الألف حسب الحركة" },
                        new { Rule = "Medial Hamza seat depends on surrounding vowels", RuleArabic = "كرسي الهمزة المتوسطة يعتمد على الحركات المحيطة" },
                        new { Rule = "Final Hamza seat depends on preceding vowel", RuleArabic = "كرسي الهمزة المتطرفة يعتمد على الحركة السابقة" }
                    }
                },
                new
                {
                    Name = "Taa Marbuta (التاء المربوطة)",
                    NameArabic = "التاء المربوطة",
                    Description = "Feminine ending marker",
                    DescriptionArabic = "علامة التأنيث",
                    Rules = new[]
                    {
                        new { Rule = "Appears only at word end", RuleArabic = "تظهر فقط في نهاية الكلمة" },
                        new { Rule = "Pronounced as 'h' when pausing", RuleArabic = "تُنطق 'ه' عند الوقف" },
                        new { Rule = "Pronounced as 't' when continuing", RuleArabic = "تُنطق 'ت' عند الوصل" }
                    }
                }
            }
        };

        return Ok(rules);
    }
}
