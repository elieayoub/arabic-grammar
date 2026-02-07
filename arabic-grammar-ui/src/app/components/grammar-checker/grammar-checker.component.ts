import { Component, OnInit, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { GrammarService } from '../../services/grammar.service';
import {
  GrammarCheckResponse,
  HarakatInfo,
  GrammarRulesResponse,
  AppliedRule,
  GrammarIssue
} from '../../models/grammar.models';

@Component({
  selector: 'app-grammar-checker',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './grammar-checker.component.html',
  styleUrl: './grammar-checker.component.scss'
})
export class GrammarCheckerComponent implements OnInit {
  inputText = signal('');
  isLoading = signal(false);
  result = signal<GrammarCheckResponse | null>(null);
  harakatList = signal<HarakatInfo[]>([]);
  grammarRules = signal<GrammarRulesResponse | null>(null);
  activeTab = signal<'checker' | 'harakat' | 'rules'>('checker');
  errorMessage = signal<string | null>(null);

  passedRules = computed(() => {
    const rules = this.result()?.appliedRules.filter(r => r.passed) ?? [];
    const seen = new Set<string>();
    return rules.filter(rule => {
      const key = `${rule.ruleName}-${rule.category}`;
      if (seen.has(key)) return false;
      seen.add(key);
      return true;
    });
  });

  failedRules = computed(() => {
    const rules = this.result()?.appliedRules.filter(r => !r.passed) ?? [];
    const seen = new Set<string>();
    return rules.filter(rule => {
      const key = `${rule.ruleName}-${rule.category}`;
      if (seen.has(key)) return false;
      seen.add(key);
      return true;
    });
  });

  constructor(private grammarService: GrammarService) {}

  ngOnInit(): void {
    this.loadHarakatInfo();
    this.loadGrammarRules();
  }

  loadHarakatInfo(): void {
    this.grammarService.getHarakatInfo().subscribe({
      next: (data) => this.harakatList.set(data),
      error: (err) => console.error('Failed to load harakat info:', err)
    });
  }

  loadGrammarRules(): void {
    this.grammarService.getGrammarRules().subscribe({
      next: (data) => this.grammarRules.set(data),
      error: (err) => console.error('Failed to load grammar rules:', err)
    });
  }

  checkGrammar(): void {
    const text = this.inputText();
    if (!text.trim()) {
      this.errorMessage.set('الرجاء إدخال نص للتحقق - Please enter text to check');
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set(null);
    this.result.set(null);

    this.grammarService.checkGrammar(text).subscribe({
      next: (response) => {
        this.result.set(response);
        this.isLoading.set(false);
      },
      error: (err) => {
        this.errorMessage.set('فشل في التحقق من القواعد - Failed to check grammar. Please ensure the API is running.');
        this.isLoading.set(false);
        console.error('Grammar check failed:', err);
      }
    });
  }

  clearText(): void {
    this.inputText.set('');
    this.result.set(null);
    this.errorMessage.set(null);
  }

  insertHaraka(haraka: string): void {
    this.inputText.update(text => text + haraka);
  }

  setActiveTab(tab: 'checker' | 'harakat' | 'rules'): void {
    this.activeTab.set(tab);
  }

  getIssueIcon(issueType: string): string {
    switch (issueType) {
      case 'ConsecutiveHarakat':
      case 'OrphanHaraka':
        return '⚠️';
      case 'MissingShadda':
      case 'ShaddaPosition':
        return '🔤';
      case 'TanwinPosition':
        return '📝';
      case 'TaaMarbutaPosition':
        return '✏️';
      default:
        return '❌';
    }
  }

  getCategoryIcon(category: string): string {
    switch (category) {
      case 'Harakat':
        return '🔤';
      case 'Tanwin':
        return '📝';
      case 'Al-Shamsiyya/Qamariyya':
        return '☀️🌙';
      case 'Hamza':
        return '✨';
      case 'Shadda':
        return '⚡';
      case 'Taa Marbuta':
        return '✏️';
      case 'Sentence Structure':
        return '📖';
      default:
        return '📋';
    }
  }

  getCorrectionTypeLabel(correctionType: string): string {
    switch (correctionType) {
      case 'HarakatAdded':
        return 'حركات | Harakat';
      case 'ShaddaAdded':
        return 'شدة | Shadda';
      case 'ConsecutiveHarakatFixed':
        return 'إصلاح التتابع | Fixed';
      case 'GrammarCorrection':
        return 'تصحيح | Correction';
      default:
        return correctionType;
    }
  }

  copyToClipboard(text: string): void {
    navigator.clipboard.writeText(text).then(() => {
      // Show brief success feedback
      const originalText = 'نسخ | Copy';
      const successText = 'تم النسخ ✓ | Copied!';
      // Could add a toast notification here if needed
      console.log('Text copied to clipboard');
    }).catch(err => {
      console.error('Failed to copy text:', err);
    });
  }

  getDistinctAppliedRules(): AppliedRule[] {
    const rules = this.result()?.appliedRules ?? [];
    const seen = new Set<string>();
    return rules.filter(rule => {
      const key = `${rule.ruleName}-${rule.passed}`;
      if (seen.has(key)) {
        return false;
      }
      seen.add(key);
      return true;
    });
  }
}
