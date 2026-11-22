
import { Routes } from '@angular/router';
import { MainLayout } from './core/layout/main-layout/main-layout';

export const routes: Routes = [
  {
    path: '',
    component: MainLayout,
    children: [
      {
        path: '',
        redirectTo: 'products',
        pathMatch: 'full'
      },
      {
        path: 'products',
        loadComponent: () =>
          import('./features/products/products').then(
            m => m.Products
          )
      },
      {
        path: 'materials',
        loadComponent: () =>
          import('./features/materials/materials').then(
            m => m.Materials
          )
      }
    ]
  },
  {
    path: '**',
    redirectTo: 'products'
  }
];
