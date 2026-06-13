import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./features/login/login.component').then((m) => m.LoginComponent)
  },
  {
    path: 'converter',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/converter/converter.component').then((m) => m.ConverterComponent)
  },
  {
    path: 'categories',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/categories/categories.component').then((m) => m.CategoriesComponent)
  },
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'converter'
  },
  {
    path: '**',
    redirectTo: 'converter'
  }
];
