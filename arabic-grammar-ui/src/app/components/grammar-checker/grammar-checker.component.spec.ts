import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { of, throwError } from 'rxjs';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { GrammarCheckerComponent } from './grammar-checker.component';
import { GrammarService } from '../../services/grammar.service';
import { GrammarCheckResponse, HarakatInfo, GrammarRulesResponse } from '../../models/grammar.models';

describe('GrammarCheckerComponent', () => {
  let component: GrammarCheckerComponent;
  let fixture: ComponentFixture<GrammarCheckerComponent>;
  let grammarService: GrammarService;

  const mockHarakatInfo: HarakatInfo[] = [
    {
      character: 'َ',
      name: 'Fatha',
      nameArabic: 'فَتْحَة',
      description: 'Short a vowel',
      descriptionArabic: 'حركة قصيرة',
      sound: 'a'
    }
  ];

  const mockGrammarRules: GrammarRulesResponse = {
    categories: [
      {
        name: 'Harakat',
        nameArabic: 'الحركات',
        description: 'Vowel marks',
        descriptionArabic: 'علامات الحركات',
        rules: []
      }
    ]
  };

  const mockCorrectResponse: GrammarCheckResponse = {
    originalText: 'كِتَابٌ',
    correctedText: 'كِتَابٌ',
    textWithHarakat: 'كِتَابٌ',
    isCorrect: true,
    issues: [],
    appliedRules: [],
    corrections: []
  };

  const mockIncorrectResponse: GrammarCheckResponse = {
    originalText: 'كتاب',
    correctedText: 'كِتَابٌ',
    textWithHarakat: 'كِتَابٌ',
    isCorrect: false,
    issues: [{
      word: 'كتاب',
      position: 0,
      issueType: 'MissingHarakat',
      description: 'Word is missing harakat',
      descriptionArabic: 'الكلمة تفتقر إلى الحركات',
      suggestion: 'Add harakat',
      ruleName: 'Harakat Required',
      ruleNameArabic: 'الحركات مطلوبة'
    }],
    appliedRules: [{
      ruleName: 'Harakat Presence Check',
      ruleNameArabic: 'فحص وجود الحركات',
      description: 'Checks for harakat',
      descriptionArabic: 'يتحقق من وجود الحركات',
      category: 'Harakat',
      passed: false,
      details: 'Missing harakat'
    }],
    corrections: [{
      originalWord: 'كتاب',
      correctedWord: 'كِتَابٌ',
      explanation: 'Added harakat',
      explanationArabic: 'تمت إضافة الحركات',
      correctionType: 'HarakatAdded'
    }]
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GrammarCheckerComponent],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        GrammarService
      ]
    }).compileComponents();

    grammarService = TestBed.inject(GrammarService);
    vi.spyOn(grammarService, 'getHarakatInfo').mockReturnValue(of(mockHarakatInfo));
    vi.spyOn(grammarService, 'getGrammarRules').mockReturnValue(of(mockGrammarRules));

    fixture = TestBed.createComponent(GrammarCheckerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  describe('Initialization', () => {
    it('should load harakat info on init', () => {
      expect(grammarService.getHarakatInfo).toHaveBeenCalled();
      expect(component.harakatList().length).toBe(1);
    });

    it('should load grammar rules on init', () => {
      expect(grammarService.getGrammarRules).toHaveBeenCalled();
      expect(component.grammarRules()).toBeTruthy();
    });

    it('should have empty input text initially', () => {
      expect(component.inputText()).toBe('');
    });

    it('should not be loading initially', () => {
      expect(component.isLoading()).toBe(false);
    });

    it('should have no result initially', () => {
      expect(component.result()).toBeNull();
    });
  });

  describe('checkGrammar', () => {
    it('should not check grammar if input is empty', () => {
      vi.spyOn(grammarService, 'checkGrammar').mockReturnValue(of(mockCorrectResponse));
      component.inputText.set('');
      component.checkGrammar();
      expect(grammarService.checkGrammar).not.toHaveBeenCalled();
    });

    it('should not check grammar if input is whitespace only', () => {
      vi.spyOn(grammarService, 'checkGrammar').mockReturnValue(of(mockCorrectResponse));
      component.inputText.set('   ');
      component.checkGrammar();
      expect(grammarService.checkGrammar).not.toHaveBeenCalled();
    });

    it('should call grammar service with correct text', async () => {
      vi.spyOn(grammarService, 'checkGrammar').mockReturnValue(of(mockCorrectResponse));
      
      component.inputText.set('كِتَابٌ');
      component.checkGrammar();
      await fixture.whenStable();

      expect(grammarService.checkGrammar).toHaveBeenCalledWith('كِتَابٌ');
    });

    it('should set result after successful check', async () => {
      vi.spyOn(grammarService, 'checkGrammar').mockReturnValue(of(mockIncorrectResponse));
      
      component.inputText.set('كتاب');
      component.checkGrammar();
      await fixture.whenStable();

      expect(component.result()).toEqual(mockIncorrectResponse);
    });

    it('should set error message on failure', async () => {
      vi.spyOn(grammarService, 'checkGrammar').mockReturnValue(throwError(() => new Error('API Error')));
      
      component.inputText.set('كتاب');
      component.checkGrammar();
      await fixture.whenStable();

      expect(component.errorMessage()).toBeTruthy();
      expect(component.isLoading()).toBe(false);
    });
  });

  describe('clearText', () => {
    it('should clear input text', () => {
      component.inputText.set('some text');
      component.clearText();
      expect(component.inputText()).toBe('');
    });

    it('should clear result', async () => {
      vi.spyOn(grammarService, 'checkGrammar').mockReturnValue(of(mockCorrectResponse));
      component.inputText.set('كتاب');
      component.checkGrammar();
      await fixture.whenStable();

      component.clearText();
      expect(component.result()).toBeNull();
    });

    it('should clear error message', () => {
      component.errorMessage.set('Some error');
      component.clearText();
      expect(component.errorMessage()).toBeNull();
    });
  });

  describe('insertHaraka', () => {
    it('should append haraka to input text', () => {
      component.inputText.set('ك');
      component.insertHaraka('َ');
      expect(component.inputText()).toBe('كَ');
    });

    it('should work with empty input', () => {
      component.inputText.set('');
      component.insertHaraka('َ');
      expect(component.inputText()).toBe('َ');
    });
  });

  describe('setActiveTab', () => {
    it('should change active tab', () => {
      component.setActiveTab('rules');
      expect(component.activeTab()).toBe('rules');
    });

    it('should accept harakat tab', () => {
      component.setActiveTab('harakat');
      expect(component.activeTab()).toBe('harakat');
    });
  });

  describe('getIssueIcon', () => {
    it('should return warning icon for ConsecutiveHarakat', () => {
      const icon = component.getIssueIcon('ConsecutiveHarakat');
      expect(icon).toBe('⚠️');
    });

    it('should return icon for ShaddaPosition', () => {
      const icon = component.getIssueIcon('ShaddaPosition');
      expect(icon).toBe('🔤');
    });

    it('should return default icon for unknown type', () => {
      const icon = component.getIssueIcon('UnknownType');
      expect(icon).toBe('❌');
    });
  });

  describe('getCorrectionTypeLabel', () => {
    it('should return label for HarakatAdded', () => {
      const label = component.getCorrectionTypeLabel('HarakatAdded');
      expect(label).toContain('Harakat');
    });

    it('should return label for ShaddaAdded', () => {
      const label = component.getCorrectionTypeLabel('ShaddaAdded');
      expect(label).toContain('Shadda');
    });

    it('should return label for ConsecutiveHarakatFixed', () => {
      const label = component.getCorrectionTypeLabel('ConsecutiveHarakatFixed');
      expect(label).toContain('Fixed');
    });

    it('should return original type for unknown', () => {
      const label = component.getCorrectionTypeLabel('CustomType');
      expect(label).toBe('CustomType');
    });
  });

  describe('UI State', () => {
    it('should show correct status for grammatically correct text', async () => {
      vi.spyOn(grammarService, 'checkGrammar').mockReturnValue(of(mockCorrectResponse));
      
      component.inputText.set('كِتَابٌ');
      component.checkGrammar();
      await fixture.whenStable();

      expect(component.result()?.isCorrect).toBe(true);
    });

    it('should show issues for incorrect text', async () => {
      vi.spyOn(grammarService, 'checkGrammar').mockReturnValue(of(mockIncorrectResponse));
      
      component.inputText.set('كتاب');
      component.checkGrammar();
      await fixture.whenStable();

      expect(component.result()?.isCorrect).toBe(false);
      expect(component.result()?.issues.length).toBeGreaterThan(0);
    });

    it('should show corrections when available', async () => {
      vi.spyOn(grammarService, 'checkGrammar').mockReturnValue(of(mockIncorrectResponse));
      
      component.inputText.set('كتاب');
      component.checkGrammar();
      await fixture.whenStable();

      expect(component.result()?.corrections.length).toBeGreaterThan(0);
    });
  });
});
