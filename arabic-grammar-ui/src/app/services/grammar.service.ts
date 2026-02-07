import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  GrammarCheckRequest,
  GrammarCheckResponse,
  HarakatInfo,
  GrammarRulesResponse
} from '../models/grammar.models';

@Injectable({
  providedIn: 'root'
})
export class GrammarService {
  private readonly apiUrl = 'http://localhost:5236/api/grammar';

  constructor(private http: HttpClient) {}

  checkGrammar(text: string): Observable<GrammarCheckResponse> {
    const request: GrammarCheckRequest = { text };
    return this.http.post<GrammarCheckResponse>(`${this.apiUrl}/check`, request);
  }

  getHarakatInfo(): Observable<HarakatInfo[]> {
    return this.http.get<HarakatInfo[]>(`${this.apiUrl}/harakat`);
  }

  getGrammarRules(): Observable<GrammarRulesResponse> {
    return this.http.get<GrammarRulesResponse>(`${this.apiUrl}/rules`);
  }
}
