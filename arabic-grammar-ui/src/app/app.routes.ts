import { Routes } from '@angular/router';
import { GrammarCheckerComponent } from './components/grammar-checker/grammar-checker.component';

export const routes: Routes = [
  { path: '', component: GrammarCheckerComponent },
  { path: '**', redirectTo: '' }
];
