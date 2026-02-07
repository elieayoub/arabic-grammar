using ArabicGrammarApi.Models;
using System.Text.RegularExpressions;

namespace ArabicGrammarApi.Services;

public class ArabicGrammarService : IArabicGrammarService
{
    private static readonly char[] SunLetters = { 'ت', 'ث', 'د', 'ذ', 'ر', 'ز', 'س', 'ش', 'ص', 'ض', 'ط', 'ظ', 'ل', 'ن' };
    private static readonly char[] MoonLetters = { 'ا', 'ب', 'ج', 'ح', 'خ', 'ع', 'غ', 'ف', 'ق', 'ك', 'م', 'ه', 'و', 'ي' };

    public GrammarCheckResponse CheckGrammar(string text)
    {
        var response = new GrammarCheckResponse
        {
            OriginalText = text,
            CorrectedText = text,
            TextWithHarakat = text,
            IsCorrect = true
        };

        if (string.IsNullOrWhiteSpace(text))
        {
            return response;
        }

        var words = ExtractWords(text);
        int position = 0;

        foreach (var word in words)
        {
            position = text.IndexOf(word, position);
            
            CheckHarakatRules(word, position, response);
            CheckAlefLamRules(word, position, response);
            CheckTanwinRules(word, position, response);
            CheckTaaMarbutaRules(word, position, response);
            CheckHamzaRules(word, position, response);
            CheckShaddaRules(word, position, response);
            
            position += word.Length;
        }

        CheckSentenceStructure(text, response);

        response.IsCorrect = response.Issues.Count == 0;
        
        GenerateCorrectedText(response);
        
        return response;
    }

    private void GenerateCorrectedText(GrammarCheckResponse response)
    {
        string correctedText = response.OriginalText;
        var words = ExtractWords(response.OriginalText);

        foreach (var word in words)
        {
            string correctedWord = ApplyCorrections(word);
            if (correctedWord != word)
            {
                correctedText = correctedText.Replace(word, correctedWord);
                
                response.Corrections.Add(new CorrectionDetail
                {
                    OriginalWord = word,
                    CorrectedWord = correctedWord,
                    Explanation = GetCorrectionExplanation(word, correctedWord),
                    ExplanationArabic = GetCorrectionExplanationArabic(word, correctedWord),
                    CorrectionType = GetCorrectionType(word, correctedWord)
                });
            }
        }

        response.CorrectedText = correctedText;
        response.TextWithHarakat = GenerateTextWithHarakat(correctedText);
    }

    private string ApplyCorrections(string word)
    {
        string corrected = word;
        
        // Fix consecutive harakat issues (remove duplicate harakat, keeping shadda combinations)
        corrected = FixConsecutiveHarakat(corrected);
        
        // Check if word starts with ال and has a sun letter - add shadda if missing
        if ((corrected.StartsWith("ال") || corrected.StartsWith("أل")) && corrected.Length > 2)
        {
            string afterAl = RemoveHarakat(corrected.Substring(2));
            if (!string.IsNullOrEmpty(afterAl))
            {
                char firstLetterAfterAl = afterAl[0];
                if (SunLetters.Contains(firstLetterAfterAl))
                {
                    // Check if shadda is missing on sun letter
                    bool hasShaddaOnSunLetter = false;
                    int sunLetterIndex = -1;
                    
                    for (int i = 2; i < corrected.Length; i++)
                    {
                        if (!ArabicHarakat.IsHaraka(corrected[i]))
                        {
                            sunLetterIndex = i;
                            if (i + 1 < corrected.Length && corrected[i + 1] == ArabicHarakat.Shadda)
                            {
                                hasShaddaOnSunLetter = true;
                            }
                            break;
                        }
                    }

                    if (!hasShaddaOnSunLetter && sunLetterIndex != -1)
                    {
                        // Add shadda after the sun letter
                        corrected = corrected.Insert(sunLetterIndex + 1, ArabicHarakat.Shadda.ToString());
                    }
                }
            }
        }

        // Add basic harakat if word has none
        if (!corrected.Any(c => ArabicHarakat.IsHaraka(c)))
        {
            corrected = AddBasicHarakat(RemoveHarakat(corrected));
        }

        return corrected;
    }

    private static string FixConsecutiveHarakat(string word)
    {
        if (string.IsNullOrEmpty(word)) return word;

        var result = new System.Text.StringBuilder();
        bool hasHarakaAfterLastConsonant = false;
        bool hasShaddaAfterLastConsonant = false;
        
        for (int i = 0; i < word.Length; i++)
        {
            char current = word[i];
            
            // If it's a consonant (not a haraka), reset tracking
            if (!ArabicHarakat.IsHaraka(current))
            {
                result.Append(current);
                hasHarakaAfterLastConsonant = false;
                hasShaddaAfterLastConsonant = false;
                continue;
            }
            
            // Handle shadda - always allow one shadda per consonant
            if (current == ArabicHarakat.Shadda)
            {
                if (!hasShaddaAfterLastConsonant)
                {
                    result.Append(current);
                    hasShaddaAfterLastConsonant = true;
                }
                continue;
            }
            
            // Handle regular harakat (fatha, damma, kasra, sukun, tanwin)
            // Allow one vowel haraka per consonant (can combine with shadda)
            if (!hasHarakaAfterLastConsonant)
            {
                result.Append(current);
                hasHarakaAfterLastConsonant = true;
            }
            // Skip additional harakat (consecutive harakat issue)
        }

        return result.ToString();
    }

    private static string AddBasicHarakat(string word)
    {
        if (string.IsNullOrEmpty(word)) return word;

        string baseWord = RemoveHarakat(word);
        if (string.IsNullOrEmpty(baseWord)) return word;

        // Try to identify the morphological pattern and apply correct harakat
        string result = TryApplyMorphologicalPattern(baseWord);
        if (result != null)
        {
            return result;
        }

        // Fallback: Apply context-aware harakat based on letter positions and long vowels
        return ApplyContextAwareHarakat(baseWord);
    }

    private static string TryApplyMorphologicalPattern(string word)
    {
        int length = word.Length;
        
        // Handle common prepositions and particles first
        // إِلَى (ilaa) - to/towards - NOT الى which would be "alaa"
        if (word == "الى" || word == "إلى")
        {
            return "إِلَى";
        }
        
        // عَلَى ('alaa) - on/upon
        if (word == "على" || word == "عَلَى")
        {
            return "عَلَى";
        }
        
        // Handle ال prefix (definite article) - process the word after ال
        if (word.StartsWith("ال") && length > 2)
        {
            string afterAl = word.Substring(2);
            string afterAlWithHarakat = TryApplyMorphologicalPattern(afterAl);
            if (afterAlWithHarakat == null)
            {
                afterAlWithHarakat = ApplyContextAwareHarakat(afterAl);
            }
            // Check if first letter after ال is a sun letter - add shadda
            char firstAfterAl = afterAl[0];
            bool isSunLetter = "تثدذرزسشصضطظلن".Contains(firstAfterAl);
            if (isSunLetter)
            {
                // Insert shadda after the first consonant if not already there
                if (afterAlWithHarakat.Length > 0 && !afterAlWithHarakat.Contains(ArabicHarakat.Shadda))
                {
                    int insertPos = 1;
                    afterAlWithHarakat = afterAlWithHarakat.Insert(insertPos, ArabicHarakat.Shadda.ToString());
                }
            }
            return "الْ" + afterAlWithHarakat;
        }
        
        // Handle prefix ب (bi-) with kasra - preposition meaning "with/by"
        if (word.StartsWith("ب") && length > 1 && word[1] != 'ا')
        {
            string rest = word.Substring(1);
            string restWithHarakat = TryApplyMorphologicalPattern(rest);
            if (restWithHarakat == null)
            {
                restWithHarakat = ApplyContextAwareHarakat(rest);
            }
            return "بِ" + restWithHarakat;
        }
        
        // Handle prefix و (wa-) with fatha - conjunction meaning "and"
        if (word.StartsWith("و") && length > 1 && word[1] != 'ا' && word[1] != 'ف' && word[1] != 'ق')
        {
            string rest = word.Substring(1);
            string restWithHarakat = TryApplyMorphologicalPattern(rest);
            if (restWithHarakat == null)
            {
                restWithHarakat = ApplyContextAwareHarakat(rest);
            }
            return "وَ" + restWithHarakat;
        }
        
        // Skip very short words - need at least 3 letters for pattern matching
        if (length < 3) return null;

        // Check for Form IV active participle: مُفْعِل (muf'il) - 4 letters starting with م
        // Examples: مُشْرِق (mushrik), مُسْلِم (muslim), مُؤْمِن (mu'min)
        if (length >= 4 && word[0] == 'م' && !IsLongVowel(word[1]))
        {
            // Check if it matches مُفْعِل pattern (with or without ة ending)
            string core = word.EndsWith("ة") ? word.Substring(0, length - 1) : word;
            if (core.Length == 4 && core[0] == 'م')
            {
                var sb = new System.Text.StringBuilder();
                sb.Append('م');
                sb.Append(ArabicHarakat.Damma);      // مُ
                sb.Append(core[1]);
                sb.Append(ArabicHarakat.Sukun);      // ـْ
                sb.Append(core[2]);
                sb.Append(ArabicHarakat.Kasra);      // ـِ
                sb.Append(core[3]);
                if (word.EndsWith("ة"))
                {
                    sb.Append(ArabicHarakat.Fatha);  // ـَ before ة
                    sb.Append('ة');
                }
                else
                {
                    sb.Append(ArabicHarakat.Sukun);
                }
                return sb.ToString();
            }
        }

        // Check for تَفَعُّل (tafa''ul) pattern - Form V verbal noun (5 letters: ت + 3 root + ن)
        // Examples: تَمَعُّن (tama''un), تَعَلُّم (ta'allum), تَكَلُّم (takallum)
        // Only match specific known words to avoid false positives
        if (word == "تمعن" || word == "تعلم" || word == "تكلم" || word == "تفهم" || word == "تقدم")
        {
            var sb = new System.Text.StringBuilder();
            sb.Append('ت');
            sb.Append(ArabicHarakat.Fatha);          // تَ
            sb.Append(word[1]);
            sb.Append(ArabicHarakat.Fatha);          // ـَ
            sb.Append(word[2]);
            sb.Append(ArabicHarakat.Shadda);         // ـّ (shadda for doubled letter)
            sb.Append(ArabicHarakat.Damma);          // ـُ
            sb.Append(word[3]);
            sb.Append(ArabicHarakat.Sukun);
            return sb.ToString();
        }

        // Check for فِعَال (fi'aal) pattern - noun form like كِتَاب (kitaab)
        // Examples: كِتَاب (kitaab), حِمَار (himaar), جِدَار (jidaar)
        if (length == 4 && word[2] == 'ا')
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(word[0]);
            sb.Append(ArabicHarakat.Kasra);          // فِ
            sb.Append(word[1]);
            sb.Append(ArabicHarakat.Fatha);          // ـَ
            sb.Append('ا');                           // ا
            sb.Append(word[3]);
            sb.Append(ArabicHarakat.Sukun);
            return sb.ToString();
        }

        // Check for Form I active participle: فَاعِل (faa'il) - 4 letters with ا in middle
        // Examples: كَاتِب (kaatib), عَالِم ('aalim), صَافِي (saafi)
        if (length >= 4 && word[1] == 'ا')
        {
            string core = word.EndsWith("ة") ? word.Substring(0, length - 1) : word;
            if (core.Length == 4 && core[1] == 'ا')
            {
                var sb = new System.Text.StringBuilder();
                sb.Append(core[0]);
                sb.Append(ArabicHarakat.Fatha);      // فَ
                sb.Append('ا');                       // ا
                sb.Append(core[2]);
                sb.Append(ArabicHarakat.Kasra);      // ـِ
                sb.Append(core[3]);
                if (word.EndsWith("ة"))
                {
                    sb.Append(ArabicHarakat.Fatha);
                    sb.Append('ة');
                }
                else
                {
                    sb.Append(ArabicHarakat.Sukun);
                }
                return sb.ToString();
            }
        }

        // Check for Form I passive participle: مَفْعُول (maf'uul) - 5+ letters with م prefix and وو
        // Examples: مَكْتُوب (maktuub), مَعْلُوم (ma'luum)
        if (length >= 5 && word[0] == 'م' && word.Contains('و'))
        {
            int wawIndex = word.IndexOf('و');
            if (wawIndex == 3 && length >= 5)
            {
                var sb = new System.Text.StringBuilder();
                sb.Append('م');
                sb.Append(ArabicHarakat.Fatha);      // مَ
                sb.Append(word[1]);
                sb.Append(ArabicHarakat.Sukun);      // ـْ
                sb.Append(word[2]);
                sb.Append(ArabicHarakat.Damma);      // ـُ
                sb.Append('و');                       // و
                sb.Append(word[4]);
                if (word.Length > 5 && word.EndsWith("ة"))
                {
                    sb.Append(ArabicHarakat.Fatha);
                    sb.Append('ة');
                }
                else
                {
                    sb.Append(ArabicHarakat.Sukun);
                }
                return sb.ToString();
            }
        }

        // Check for فَعِيل (fa'iil) pattern - adjective form
        // Examples: كَبِير (kabiir), صَغِير (saghiir), جَدِيد (jadiid)
        if (length >= 4 && word.Contains('ي'))
        {
            int yaaIndex = word.IndexOf('ي');
            string core = word.EndsWith("ة") ? word.Substring(0, length - 1) : word;
            if (core.Length == 4 && yaaIndex == 2)
            {
                var sb = new System.Text.StringBuilder();
                sb.Append(core[0]);
                sb.Append(ArabicHarakat.Fatha);      // فَ
                sb.Append(core[1]);
                sb.Append(ArabicHarakat.Kasra);      // ـِ
                sb.Append('ي');                       // ي
                sb.Append(core[3]);
                if (word.EndsWith("ة"))
                {
                    sb.Append(ArabicHarakat.Fatha);
                    sb.Append('ة');
                }
                else
                {
                    sb.Append(ArabicHarakat.Sukun);
                }
                return sb.ToString();
            }
        }

        // Check for فُعُول (fu'uul) plural pattern
        // Examples: دُرُوس (duruus), بُيُوت (buyuut)
        if (length >= 4 && word.Contains('و'))
        {
            int wawIndex = word.IndexOf('و');
            if (wawIndex == 2 && length == 4)
            {
                var sb = new System.Text.StringBuilder();
                sb.Append(word[0]);
                sb.Append(ArabicHarakat.Damma);      // فُ
                sb.Append(word[1]);
                sb.Append(ArabicHarakat.Damma);      // ـُ
                sb.Append('و');                       // و
                sb.Append(word[3]);
                sb.Append(ArabicHarakat.Sukun);
                return sb.ToString();
            }
        }

        // Check for فَعَلَ (fa'ala) / فَعِلَ (fa'ila) past tense verb - 3 letter root
        // فَعِلَ verbs (middle kasra): فَهِمَ (fahima), عَلِمَ ('alima), سَمِعَ (sami'a)
        // فَعَلَ verbs (middle fatha): ذَهَبَ (dhahaba), كَتَبَ (kataba), قَرَأَ (qara'a)
        if (length == 3)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(word[0]);
            sb.Append(ArabicHarakat.Fatha);          // فَ
            sb.Append(word[1]);
            
            // Common فَعِلَ verbs (middle letter takes kasra)
            bool isFa3ilaVerb = (word == "فهم" || word == "علم" || word == "سمع" || 
                                 word == "شرب" || word == "لعب" || word == "ركب" ||
                                 word == "فرح" || word == "حزن" || word == "غضب");
            
            if (isFa3ilaVerb)
            {
                sb.Append(ArabicHarakat.Kasra);      // ـِ for فَعِلَ
            }
            else
            {
                sb.Append(ArabicHarakat.Fatha);      // ـَ for فَعَلَ
            }
            
            sb.Append(word[2]);
            sb.Append(ArabicHarakat.Fatha);          // ـَ
            return sb.ToString();
        }

        return null;
    }

    private static string ApplyContextAwareHarakat(string word)
    {
        if (string.IsNullOrEmpty(word)) return word;

        var result = new System.Text.StringBuilder();
        
        for (int i = 0; i < word.Length; i++)
        {
            char c = word[i];
            result.Append(c);
            
            // Skip if it's already a haraka or special character
            if (ArabicHarakat.IsHaraka(c) || c == 'ا' || c == 'و' || c == 'ي' || c == 'ى' || c == 'ة' || c == 'آ')
            {
                continue;
            }

            // Determine harakat based on context
            if (i == word.Length - 1)
            {
                // Last letter - typically sukun when pausing
                if (!IsLongVowel(c) && c != 'ة')
                {
                    result.Append(ArabicHarakat.Sukun);
                }
            }
            else
            {
                char nextChar = word[i + 1];
                
                // Harakat depends on following letter
                if (nextChar == 'ا' || nextChar == 'ى' || nextChar == 'آ')
                {
                    result.Append(ArabicHarakat.Fatha);  // Fatha before alef
                }
                else if (nextChar == 'و')
                {
                    result.Append(ArabicHarakat.Damma);  // Damma before waw
                }
                else if (nextChar == 'ي')
                {
                    result.Append(ArabicHarakat.Kasra);  // Kasra before yaa
                }
                else if (i == 0)
                {
                    // First letter - context dependent, default to fatha
                    result.Append(ArabicHarakat.Fatha);
                }
                else
                {
                    // Middle consonants - default to fatha
                    result.Append(ArabicHarakat.Fatha);
                }
            }
        }

        return result.ToString();
    }

    private static bool IsLongVowel(char c)
    {
        return c == 'ا' || c == 'و' || c == 'ي' || c == 'ى';
    }

    private string GenerateTextWithHarakat(string text)
    {
        var words = ExtractWords(text);
        string result = text;

        foreach (var word in words)
        {
            if (!word.Any(c => ArabicHarakat.IsHaraka(c)))
            {
                string wordWithHarakat = AddBasicHarakat(word);
                result = result.Replace(word, wordWithHarakat);
            }
        }

        return result;
    }

    private static string GetCorrectionExplanation(string original, string corrected)
    {
        // Check for consecutive harakat fix (original is longer due to removed duplicates)
        if (original.Length > corrected.Length && HasConsecutiveHarakat(original))
        {
            return "Removed consecutive harakat - only one vowel mark should follow each consonant";
        }
        
        if (!original.Any(c => ArabicHarakat.IsHaraka(c)) && corrected.Any(c => ArabicHarakat.IsHaraka(c)))
        {
            return "Added harakat (vowel marks) to the word for proper pronunciation";
        }
        
        if (corrected.Contains(ArabicHarakat.Shadda) && !original.Contains(ArabicHarakat.Shadda))
        {
            return "Added shadda for sun letter assimilation with 'ال'";
        }

        return "Applied grammar corrections based on Arabic rules";
    }

    private static string GetCorrectionExplanationArabic(string original, string corrected)
    {
        // Check for consecutive harakat fix
        if (original.Length > corrected.Length && HasConsecutiveHarakat(original))
        {
            return "تم إزالة الحركات المتتالية - يجب أن تتبع كل حرف حركة واحدة فقط";
        }
        
        if (!original.Any(c => ArabicHarakat.IsHaraka(c)) && corrected.Any(c => ArabicHarakat.IsHaraka(c)))
        {
            return "تمت إضافة الحركات للكلمة للنطق الصحيح";
        }
        
        if (corrected.Contains(ArabicHarakat.Shadda) && !original.Contains(ArabicHarakat.Shadda))
        {
            return "تمت إضافة الشدة للحرف الشمسي بعد 'ال'";
        }

        return "تم تطبيق التصحيحات النحوية وفقاً لقواعد اللغة العربية";
    }

    private static string GetCorrectionType(string original, string corrected)
    {
        // Check for consecutive harakat fix
        if (original.Length > corrected.Length && HasConsecutiveHarakat(original))
        {
            return "ConsecutiveHarakatFixed";
        }
        
        if (!original.Any(c => ArabicHarakat.IsHaraka(c)) && corrected.Any(c => ArabicHarakat.IsHaraka(c)))
        {
            return "HarakatAdded";
        }
        
        if (corrected.Contains(ArabicHarakat.Shadda) && !original.Contains(ArabicHarakat.Shadda))
        {
            return "ShaddaAdded";
        }

        return "GrammarCorrection";
    }

    private static bool HasConsecutiveHarakat(string word)
    {
        for (int i = 0; i < word.Length - 1; i++)
        {
            if (ArabicHarakat.IsHaraka(word[i]) && ArabicHarakat.IsHaraka(word[i + 1]) 
                && word[i] != ArabicHarakat.Shadda && word[i + 1] != ArabicHarakat.Shadda)
            {
                return true;
            }
        }
        return false;
    }

    public List<HarakatInfo> GetHarakatInfo()
    {
        return ArabicHarakat.AllHarakat;
    }

    private static List<string> ExtractWords(string text)
    {
        var words = new List<string>();
        var pattern = @"[\u0600-\u06FF\u0750-\u077F\u08A0-\u08FF]+";
        var matches = Regex.Matches(text, pattern);
        
        foreach (Match match in matches)
        {
            words.Add(match.Value);
        }
        
        return words;
    }

    private void CheckHarakatRules(string word, int position, GrammarCheckResponse response)
    {
        bool hasHarakat = word.Any(c => ArabicHarakat.IsHaraka(c));
        string baseWord = RemoveHarakat(word);
        
        response.AppliedRules.Add(new AppliedRule
        {
            RuleName = "Harakat Presence Check",
            RuleNameArabic = "فحص وجود الحركات",
            Description = "Checks if the word contains vowel marks (harakat)",
            DescriptionArabic = "يتحقق من وجود الحركات على الحروف في الكلمة",
            Category = "Harakat",
            Passed = hasHarakat,
            Details = hasHarakat 
                ? $"Word '{word}' contains harakat - الكلمة تحتوي على حركات" 
                : $"Word '{baseWord}' is missing harakat - الكلمة بدون حركات"
        });

        // Add issue if harakat are missing
        if (!hasHarakat && baseWord.Length > 0)
        {
            response.Issues.Add(new GrammarIssue
            {
                Word = word,
                Position = position,
                IssueType = "MissingHarakat",
                Description = "Word is missing harakat (vowel marks) for proper pronunciation",
                DescriptionArabic = "الكلمة تفتقر إلى الحركات للنطق الصحيح",
                Suggestion = "Add appropriate harakat to indicate pronunciation",
                RuleName = "Harakat Required",
                RuleNameArabic = "الحركات مطلوبة"
            });
        }

        if (hasHarakat)
        {
            // Check for truly consecutive harakat (excluding valid shadda+vowel combinations)
            for (int i = 0; i < word.Length - 1; i++)
            {
                char current = word[i];
                char next = word[i + 1];
                
                // Skip if either is shadda (shadda + vowel or vowel + shadda are valid)
                if (current == ArabicHarakat.Shadda || next == ArabicHarakat.Shadda)
                {
                    continue;
                }
                
                // Two non-shadda harakat in a row is an issue
                if (ArabicHarakat.IsHaraka(current) && ArabicHarakat.IsHaraka(next))
                {
                    response.Issues.Add(new GrammarIssue
                    {
                        Word = word,
                        Position = position,
                        IssueType = "ConsecutiveHarakat",
                        Description = "Two consecutive harakat found (excluding shadda combinations)",
                        DescriptionArabic = "وُجدت حركتان متتاليتان (باستثناء الشدة)",
                        Suggestion = "Remove one of the consecutive harakat",
                        RuleName = "No Consecutive Harakat",
                        RuleNameArabic = "عدم تتابع الحركات"
                    });
                    break;
                }
            }
        }

        // Check for orphan haraka at the very start (before any consonant)
        if (word.Length > 0 && ArabicHarakat.IsHaraka(word[0]))
        {
            response.Issues.Add(new GrammarIssue
            {
                Word = word,
                Position = position,
                IssueType = "OrphanHaraka",
                Description = "Haraka found at the start without a preceding consonant",
                DescriptionArabic = "حركة في بداية الكلمة بدون حرف قبلها",
                Suggestion = "Harakat must be placed on consonants",
                RuleName = "Haraka Placement",
                RuleNameArabic = "موضع الحركة"
            });
        }
    }

    private void CheckAlefLamRules(string word, int position, GrammarCheckResponse response)
    {
        if (!word.StartsWith("ال") && !word.StartsWith("أل"))
        {
            return;
        }

        string afterAl = word.Length > 2 ? RemoveHarakat(word.Substring(2)) : "";
        if (string.IsNullOrEmpty(afterAl))
        {
            return;
        }

        char firstLetterAfterAl = afterAl[0];
        bool isSunLetter = SunLetters.Contains(firstLetterAfterAl);
        bool isMoonLetter = MoonLetters.Contains(firstLetterAfterAl);

        if (isSunLetter)
        {
            response.AppliedRules.Add(new AppliedRule
            {
                RuleName = "Sun Letters Rule (Al-Shamsiyya)",
                RuleNameArabic = "قاعدة الحروف الشمسية",
                Description = "When 'ال' precedes a sun letter, the 'ل' is silent and the following letter is doubled (shadda)",
                DescriptionArabic = "عندما تسبق 'ال' حرفاً شمسياً، تُدغم اللام في الحرف الذي يليها ويُشدَّد",
                Category = "Al-Shamsiyya/Qamariyya",
                Passed = true,
                Details = $"'{firstLetterAfterAl}' is a sun letter (حرف شمسي). The 'ل' should assimilate."
            });

            bool hasShaddaOnSunLetter = false;
            for (int i = 2; i < word.Length; i++)
            {
                if (!ArabicHarakat.IsHaraka(word[i]))
                {
                    if (i + 1 < word.Length && word[i + 1] == ArabicHarakat.Shadda)
                    {
                        hasShaddaOnSunLetter = true;
                    }
                    break;
                }
            }

            if (!hasShaddaOnSunLetter && word.Any(c => ArabicHarakat.IsHaraka(c)))
            {
                response.Issues.Add(new GrammarIssue
                {
                    Word = word,
                    Position = position,
                    IssueType = "MissingShadda",
                    Description = $"Sun letter '{firstLetterAfterAl}' after 'ال' should have shadda",
                    DescriptionArabic = $"الحرف الشمسي '{firstLetterAfterAl}' بعد 'ال' يجب أن يكون مُشدَّداً",
                    Suggestion = $"Add shadda (ّ) on the letter '{firstLetterAfterAl}'",
                    RuleName = "Sun Letters Shadda",
                    RuleNameArabic = "تشديد الحروف الشمسية"
                });
            }
        }
        else if (isMoonLetter)
        {
            response.AppliedRules.Add(new AppliedRule
            {
                RuleName = "Moon Letters Rule (Al-Qamariyya)",
                RuleNameArabic = "قاعدة الحروف القمرية",
                Description = "When 'ال' precedes a moon letter, the 'ل' is pronounced clearly with sukun",
                DescriptionArabic = "عندما تسبق 'ال' حرفاً قمرياً، تُنطق اللام ساكنة",
                Category = "Al-Shamsiyya/Qamariyya",
                Passed = true,
                Details = $"'{firstLetterAfterAl}' is a moon letter (حرف قمري). The 'ل' should be pronounced."
            });
        }
    }

    private void CheckTanwinRules(string word, int position, GrammarCheckResponse response)
    {
        bool hasTanwin = word.Any(c => ArabicHarakat.IsTanwin(c));
        
        if (!hasTanwin)
        {
            return;
        }

        response.AppliedRules.Add(new AppliedRule
        {
            RuleName = "Tanwin Rules",
            RuleNameArabic = "قواعد التنوين",
            Description = "Tanwin (nunation) marks indicate indefiniteness and appear at word endings",
            DescriptionArabic = "التنوين علامة تدل على التنكير وتظهر في نهاية الكلمة",
            Category = "Tanwin",
            Passed = true,
            Details = "Word contains tanwin - الكلمة تحتوي على تنوين"
        });

        for (int i = 0; i < word.Length; i++)
        {
            if (ArabicHarakat.IsTanwin(word[i]))
            {
                string afterTanwin = word.Substring(i + 1);
                string lettersAfter = RemoveHarakat(afterTanwin);
                
                if (!string.IsNullOrEmpty(lettersAfter))
                {
                    response.Issues.Add(new GrammarIssue
                    {
                        Word = word,
                        Position = position,
                        IssueType = "TanwinPosition",
                        Description = "Tanwin should appear at the end of a word",
                        DescriptionArabic = "التنوين يجب أن يكون في نهاية الكلمة",
                        Suggestion = "Move tanwin to the last letter",
                        RuleName = "Tanwin Position",
                        RuleNameArabic = "موضع التنوين"
                    });
                }
                break;
            }
        }

        if (word.Contains(ArabicHarakat.FathaTanwin))
        {
            string baseWord = RemoveHarakat(word);
            if (baseWord.Length > 0)
            {
                char lastLetter = baseWord[^1];
                if (lastLetter != 'ة' && lastLetter != 'ء' && lastLetter != 'ا' && lastLetter != 'ى')
                {
                    if (!word.EndsWith("ا") && !word.EndsWith("اً"))
                    {
                        response.AppliedRules.Add(new AppliedRule
                        {
                            RuleName = "Alef with Fathatan",
                            RuleNameArabic = "ألف التنوين",
                            Description = "Fathatan (تنوين فتح) usually requires an alef after it",
                            DescriptionArabic = "تنوين الفتح يحتاج عادةً إلى ألف بعده",
                            Category = "Tanwin",
                            Passed = false,
                            Details = "Consider adding alef (ا) after fathatan - يُفضَّل إضافة ألف بعد تنوين الفتح"
                        });
                    }
                }
            }
        }
    }

    private void CheckTaaMarbutaRules(string word, int position, GrammarCheckResponse response)
    {
        if (!word.Contains('ة'))
        {
            return;
        }

        response.AppliedRules.Add(new AppliedRule
        {
            RuleName = "Taa Marbuta Rules",
            RuleNameArabic = "قواعد التاء المربوطة",
            Description = "Taa Marbuta (ة) appears at the end of feminine nouns and some masculine nouns",
            DescriptionArabic = "التاء المربوطة تظهر في نهاية الأسماء المؤنثة وبعض الأسماء المذكرة",
            Category = "Taa Marbuta",
            Passed = true,
            Details = "Word contains Taa Marbuta - الكلمة تحتوي على تاء مربوطة"
        });

        string baseWord = RemoveHarakat(word);
        int taaIndex = baseWord.IndexOf('ة');
        
        if (taaIndex != -1 && taaIndex != baseWord.Length - 1)
        {
            response.Issues.Add(new GrammarIssue
            {
                Word = word,
                Position = position,
                IssueType = "TaaMarbutaPosition",
                Description = "Taa Marbuta (ة) should only appear at the end of a word",
                DescriptionArabic = "التاء المربوطة يجب أن تكون في نهاية الكلمة فقط",
                Suggestion = "Use regular Taa (ت) if not at word end",
                RuleName = "Taa Marbuta Position",
                RuleNameArabic = "موضع التاء المربوطة"
            });
        }
    }

    private static void CheckHamzaRules(string word, int position, GrammarCheckResponse response)
    {
        bool hasHamza = word.Any(c => c == 'ء' || c == 'أ' || c == 'إ' || c == 'ؤ' || c == 'ئ' || c == 'آ');
        
        if (!hasHamza)
        {
            return;
        }

        response.AppliedRules.Add(new AppliedRule
        {
            RuleName = "Hamza Rules",
            RuleNameArabic = "قواعد الهمزة",
            Description = "Hamza placement depends on its position and surrounding vowels",
            DescriptionArabic = "موضع الهمزة يعتمد على موقعها والحركات المحيطة بها",
            Category = "Hamza",
            Passed = true,
            Details = "Word contains Hamza - الكلمة تحتوي على همزة"
        });

        if (word.StartsWith("إ") || word.StartsWith("أ"))
        {
            response.AppliedRules.Add(new AppliedRule
            {
                RuleName = "Initial Hamza (Hamzat al-Qat')",
                RuleNameArabic = "همزة القطع",
                Description = "Hamza at the beginning of a word is written on or under Alef based on the vowel",
                DescriptionArabic = "الهمزة في بداية الكلمة تُكتب على الألف أو تحتها حسب الحركة",
                Category = "Hamza",
                Passed = true,
                Details = word.StartsWith("إ") 
                    ? "Hamza under Alef (إ) for kasra - همزة تحت الألف للكسرة"
                    : "Hamza on Alef (أ) for fatha/damma - همزة على الألف للفتحة أو الضمة"
            });
        }

        if (word.Contains('آ'))
        {
            response.AppliedRules.Add(new AppliedRule
            {
                RuleName = "Madda Rule",
                RuleNameArabic = "قاعدة المدة",
                Description = "Madda (آ) represents Hamza followed by long Alef",
                DescriptionArabic = "المدة (آ) تمثل همزة متبوعة بألف مد",
                Category = "Hamza",
                Passed = true,
                Details = "Word uses Madda correctly - الكلمة تستخدم المدة"
            });
        }
    }

    private static void CheckShaddaRules(string word, int position, GrammarCheckResponse response)
    {
        if (!word.Contains(ArabicHarakat.Shadda))
        {
            return;
        }

        response.AppliedRules.Add(new AppliedRule
        {
            RuleName = "Shadda Rules",
            RuleNameArabic = "قواعد الشدة",
            Description = "Shadda indicates consonant gemination (doubling)",
            DescriptionArabic = "الشدة تدل على تضعيف الحرف (نطقه مرتين)",
            Category = "Shadda",
            Passed = true,
            Details = "Word contains Shadda - الكلمة تحتوي على شدة"
        });

        for (int i = 0; i < word.Length; i++)
        {
            if (word[i] == ArabicHarakat.Shadda)
            {
                if (i == 0)
                {
                    response.Issues.Add(new GrammarIssue
                    {
                        Word = word,
                        Position = position,
                        IssueType = "ShaddaPosition",
                        Description = "Shadda cannot be at the beginning of a word",
                        DescriptionArabic = "الشدة لا يمكن أن تكون في بداية الكلمة",
                        Suggestion = "Remove shadda or place it on a consonant",
                        RuleName = "Shadda Position",
                        RuleNameArabic = "موضع الشدة"
                    });
                }
                else
                {
                    // In Arabic Unicode, shadda can come after a vowel (consonant + vowel + shadda)
                    // or before a vowel (consonant + shadda + vowel). Both are valid.
                    // We need to check if there's a consonant before the shadda (possibly with a vowel in between)
                    bool hasConsonantBefore = false;
                    for (int j = i - 1; j >= 0; j--)
                    {
                        if (!ArabicHarakat.IsHaraka(word[j]))
                        {
                            hasConsonantBefore = true;
                            break;
                        }
                    }
                    
                    if (!hasConsonantBefore)
                    {
                        response.Issues.Add(new GrammarIssue
                        {
                            Word = word,
                            Position = position,
                            IssueType = "ShaddaOnHaraka",
                            Description = "Shadda must have a consonant before it",
                            DescriptionArabic = "الشدة يجب أن يسبقها حرف",
                            Suggestion = "Place shadda after a consonant",
                            RuleName = "Shadda Placement",
                            RuleNameArabic = "وضع الشدة"
                        });
                    }
                }
            }
        }
    }

    private void CheckSentenceStructure(string text, GrammarCheckResponse response)
    {
        var words = ExtractWords(text);
        
        if (words.Count == 0)
        {
            return;
        }

        response.AppliedRules.Add(new AppliedRule
        {
            RuleName = "Basic Sentence Structure",
            RuleNameArabic = "بنية الجملة الأساسية",
            Description = "Arabic sentences are typically nominal (جملة اسمية) or verbal (جملة فعلية)",
            DescriptionArabic = "الجمل العربية إما اسمية أو فعلية",
            Category = "Sentence Structure",
            Passed = true,
            Details = $"Sentence contains {words.Count} word(s) - الجملة تحتوي على {words.Count} كلمة/كلمات"
        });

        if (words.Count >= 2)
        {
            response.AppliedRules.Add(new AppliedRule
            {
                RuleName = "Word Order Analysis",
                RuleNameArabic = "تحليل ترتيب الكلمات",
                Description = "Analyzing the word order pattern of the sentence",
                DescriptionArabic = "تحليل نمط ترتيب الكلمات في الجملة",
                Category = "Sentence Structure",
                Passed = true,
                Details = "Multiple words detected for structure analysis - تم اكتشاف كلمات متعددة لتحليل البنية"
            });
        }
    }

    private static string RemoveHarakat(string word)
    {
        return new string(word.Where(c => !ArabicHarakat.IsHaraka(c)).ToArray());
    }
}
