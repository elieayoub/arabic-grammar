import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { GrammarService } from './grammar.service';
import { GrammarCheckResponse, HarakatInfo, GrammarRulesResponse } from '../models/grammar.models';

describe('GrammarService', () => {
  let service: GrammarService;
  let httpMock: HttpTestingController;
  const apiUrl = 'http://localhost:5236/api/grammar';

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        GrammarService
      ]
    });
    service = TestBed.inject(GrammarService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('checkGrammar', () => {
    it('should send POST request to check grammar', () => {
      const text = 'مرحبا';
      const mockResponse: GrammarCheckResponse = {
        originalText: 'مرحبا',
        correctedText: 'مَرْحَبَا',
        textWithHarakat: 'مَرْحَبَا',
        isCorrect: false,
        issues: [],
        appliedRules: [],
        corrections: []
      };

      service.checkGrammar(text).subscribe(response => {
        expect(response).toEqual(mockResponse);
      });

      const req = httpMock.expectOne(`${apiUrl}/check`);
      expect(req.request.method).toBe('POST');
      expect(req.request.body).toEqual({ text });
      req.flush(mockResponse);
    });

    it('should handle empty text', () => {
      const text = '';
      const mockResponse: GrammarCheckResponse = {
        originalText: '',
        correctedText: '',
        textWithHarakat: '',
        isCorrect: true,
        issues: [],
        appliedRules: [],
        corrections: []
      };

      service.checkGrammar(text).subscribe(response => {
        expect(response.isCorrect).toBe(true);
        expect(response.issues.length).toBe(0);
      });

      const req = httpMock.expectOne(`${apiUrl}/check`);
      req.flush(mockResponse);
    });

    it('should return issues for text with grammar problems', () => {
      const text = 'كتاب';
      const mockResponse: GrammarCheckResponse = {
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
        appliedRules: [],
        corrections: [{
          originalWord: 'كتاب',
          correctedWord: 'كِتَابٌ',
          explanation: 'Added harakat',
          explanationArabic: 'تمت إضافة الحركات',
          correctionType: 'HarakatAdded'
        }]
      };

      service.checkGrammar(text).subscribe(response => {
        expect(response.isCorrect).toBe(false);
        expect(response.issues.length).toBe(1);
        expect(response.issues[0].issueType).toBe('MissingHarakat');
        expect(response.corrections.length).toBe(1);
      });

      const req = httpMock.expectOne(`${apiUrl}/check`);
      req.flush(mockResponse);
    });

    it('should handle HTTP error', () => {
      const text = 'test';
      let errorOccurred = false;

      service.checkGrammar(text).subscribe({
        next: () => { /* should not be called */ },
        error: (error) => {
          errorOccurred = true;
          expect(error.status).toBe(500);
        }
      });

      const req = httpMock.expectOne(`${apiUrl}/check`);
      req.flush('Server error', { status: 500, statusText: 'Internal Server Error' });
    });
  });

  describe('getHarakatInfo', () => {
    it('should send GET request to fetch harakat info', () => {
      const mockHarakat: HarakatInfo[] = [
        {
          character: 'َ',
          name: 'Fatha',
          nameArabic: 'فَتْحَة',
          description: 'Short a vowel',
          descriptionArabic: 'حركة قصيرة',
          sound: 'a'
        },
        {
          character: 'ُ',
          name: 'Damma',
          nameArabic: 'ضَمَّة',
          description: 'Short u vowel',
          descriptionArabic: 'حركة قصيرة',
          sound: 'u'
        }
      ];

      service.getHarakatInfo().subscribe(harakat => {
        expect(harakat.length).toBe(2);
        expect(harakat[0].name).toBe('Fatha');
        expect(harakat[1].name).toBe('Damma');
      });

      const req = httpMock.expectOne(`${apiUrl}/harakat`);
      expect(req.request.method).toBe('GET');
      req.flush(mockHarakat);
    });

    it('should handle empty harakat list', () => {
      service.getHarakatInfo().subscribe(harakat => {
        expect(harakat).toEqual([]);
      });

      const req = httpMock.expectOne(`${apiUrl}/harakat`);
      req.flush([]);
    });
  });

  describe('getGrammarRules', () => {
    it('should send GET request to fetch grammar rules', () => {
      const mockRules: GrammarRulesResponse = {
        categories: [
          {
            name: 'Harakat',
            nameArabic: 'الحركات',
            description: 'Vowel marks',
            descriptionArabic: 'علامات الحركات',
            rules: [
              {
                rule: 'Fatha indicates short a',
                ruleArabic: 'الفتحة تدل على صوت الألف القصير'
              }
            ]
          }
        ]
      };

      service.getGrammarRules().subscribe(rules => {
        expect(rules.categories.length).toBe(1);
        expect(rules.categories[0].name).toBe('Harakat');
      });

      const req = httpMock.expectOne(`${apiUrl}/rules`);
      expect(req.request.method).toBe('GET');
      req.flush(mockRules);
    });
  });
});
