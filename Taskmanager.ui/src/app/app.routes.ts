import { Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },

  // Rotas públicas
  { path: 'login', loadComponent: () => import('./auth/login/login.component').then(m => m.LoginComponent) },
  { path: 'register', loadComponent: () => import('./auth/register/register.component').then(m => m.RegisterComponent) },

  // Rotas autenticadas com Layout
  {
    path: '',
    loadComponent: () => import('./core/layout/layout.component').then(m => m.LayoutComponent),
    canActivate: [AuthGuard],
    children: [
      {
        path: 'tasks',
        loadComponent: () => import('./tasks/task-list/task-list.component').then(m => m.TaskListComponent)
      },
      {
        path: 'tasks/new',
        loadComponent: () => import('./tasks/task-form/task-form.component').then(m => m.TaskFormComponent)
      },
      {
        path: 'tasks/edit/:id',
        loadComponent: () => import('./tasks/task-form/task-form.component').then(m => m.TaskFormComponent)
      },
      { path: '', redirectTo: 'tasks', pathMatch: 'full' }
    ]
  },

  // Fallback
  { path: '**', redirectTo: '/login' }
];
