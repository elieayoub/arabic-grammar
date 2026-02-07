namespace ArabicGrammarApi.Models;

public class HarakatInfo
{
    public char Character { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameArabic { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionArabic { get; set; } = string.Empty;
    public string Sound { get; set; } = string.Empty;
}

public static class ArabicHarakat
{
    // Harakat (vowel marks)
    public const char Fatha = '\u064E';      // فَتْحَة - a sound
    public const char Damma = '\u064F';      // ضَمَّة - u sound
    public const char Kasra = '\u0650';      // كَسْرَة - i sound
    public const char Sukun = '\u0652';      // سُكُون - no vowel
    public const char Shadda = '\u0651';     // شَدَّة - doubling
    public const char FathaTanwin = '\u064B'; // فَتْحَتَان - an sound
    public const char DammaTanwin = '\u064C'; // ضَمَّتَان - un sound
    public const char KasraTanwin = '\u064D'; // كَسْرَتَان - in sound
    public const char SuperscriptAlef = '\u0670'; // ألف خنجرية
    public const char MaddaAbove = '\u0653'; // مَدَّة

    private static readonly List<HarakatInfo> _allHarakat =
    [
        new HarakatInfo
        {
            Character = Fatha,
            Name = "Fatha",
            NameArabic = "فَتْحَة",
            Description = "Short 'a' vowel mark placed above a letter",
            DescriptionArabic = "حركة قصيرة تُوضع فوق الحرف وتُنطق 'أَ'",
            Sound = "a"
        },
        new HarakatInfo
        {
            Character = Damma,
            Name = "Damma",
            NameArabic = "ضَمَّة",
            Description = "Short 'u' vowel mark placed above a letter",
            DescriptionArabic = "حركة قصيرة تُوضع فوق الحرف وتُنطق 'أُ'",
            Sound = "u"
        },
        new HarakatInfo
        {
            Character = Kasra,
            Name = "Kasra",
            NameArabic = "كَسْرَة",
            Description = "Short 'i' vowel mark placed below a letter",
            DescriptionArabic = "حركة قصيرة تُوضع تحت الحرف وتُنطق 'إِ'",
            Sound = "i"
        },
        new HarakatInfo
        {
            Character = Sukun,
            Name = "Sukun",
            NameArabic = "سُكُون",
            Description = "Indicates absence of vowel on a consonant",
            DescriptionArabic = "علامة تدل على عدم وجود حركة على الحرف",
            Sound = ""
        },
        new HarakatInfo
        {
            Character = Shadda,
            Name = "Shadda",
            NameArabic = "شَدَّة",
            Description = "Indicates gemination (doubling) of a consonant",
            DescriptionArabic = "علامة تدل على تشديد الحرف (نطقه مرتين)",
            Sound = "doubled"
        },
        new HarakatInfo
        {
            Character = FathaTanwin,
            Name = "Fathatan (Tanwin Fath)",
            NameArabic = "فَتْحَتَان (تنوين فتح)",
            Description = "Double fatha indicating 'an' sound at word end",
            DescriptionArabic = "تنوين الفتح يُوضع في نهاية الكلمة ويُنطق 'أً'",
            Sound = "an"
        },
        new HarakatInfo
        {
            Character = DammaTanwin,
            Name = "Dammatan (Tanwin Damm)",
            NameArabic = "ضَمَّتَان (تنوين ضم)",
            Description = "Double damma indicating 'un' sound at word end",
            DescriptionArabic = "تنوين الضم يُوضع في نهاية الكلمة ويُنطق 'أٌ'",
            Sound = "un"
        },
        new HarakatInfo
        {
            Character = KasraTanwin,
            Name = "Kasratan (Tanwin Kasr)",
            NameArabic = "كَسْرَتَان (تنوين كسر)",
            Description = "Double kasra indicating 'in' sound at word end",
            DescriptionArabic = "تنوين الكسر يُوضع في نهاية الكلمة ويُنطق 'إٍ'",
            Sound = "in"
        }
    ];

    public static List<HarakatInfo> AllHarakat => _allHarakat;

    public static bool IsHaraka(char c)
    {
        return c == Fatha || c == Damma || c == Kasra || c == Sukun ||
               c == Shadda || c == FathaTanwin || c == DammaTanwin ||
               c == KasraTanwin || c == SuperscriptAlef || c == MaddaAbove;
    }

    public static bool IsTanwin(char c)
    {
        return c == FathaTanwin || c == DammaTanwin || c == KasraTanwin;
    }
}
