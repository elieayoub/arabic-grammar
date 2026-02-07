export interface GrammarCheckRequest {
  text: string;
}

export interface GrammarCheckResponse {
  originalText: string;
  correctedText: string;
  textWithHarakat: string;
  isCorrect: boolean;
  issues: GrammarIssue[];
  appliedRules: AppliedRule[];
  corrections: CorrectionDetail[];
}

export interface CorrectionDetail {
  originalWord: string;
  correctedWord: string;
  explanation: string;
  explanationArabic: string;
  correctionType: string;
}

export interface GrammarIssue {
  word: string;
  position: number;
  issueType: string;
  description: string;
  descriptionArabic: string;
  suggestion: string;
  ruleName: string;
  ruleNameArabic: string;
}

export interface AppliedRule {
  ruleName: string;
  ruleNameArabic: string;
  description: string;
  descriptionArabic: string;
  category: string;
  passed: boolean;
  details: string;
}

export interface HarakatInfo {
  character: string;
  name: string;
  nameArabic: string;
  description: string;
  descriptionArabic: string;
  sound: string;
}

export interface GrammarRuleCategory {
  name: string;
  nameArabic: string;
  description: string;
  descriptionArabic: string;
  rules: { rule: string; ruleArabic: string }[];
}

export interface GrammarRulesResponse {
  categories: GrammarRuleCategory[];
}
