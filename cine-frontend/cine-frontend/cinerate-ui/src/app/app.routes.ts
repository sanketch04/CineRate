
import { Routes } from '@angular/router';

import { authGuard } from './Auth/guards/auth.guard';
import { adminGuard } from './Auth/guards/admin.guard';

import { guestGuard } from './Auth/guards/guest.guard';

export const routes: Routes = [

  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },

  {
    path: 'home',
    loadComponent: () =>
      import('./features/home/pages/home/home')
        .then(m => m.Home)
  },

  {
    path: 'movies/:id',
    loadComponent: () =>
      import('./features/movies/pages/movie-details/movie-details')
        .then(m => m.MovieDetails)
  },

  // Guest-only routes.
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./Auth/pages/login/login')
        .then(m => m.Login)
  },

  {
    path: 'register',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./Auth/pages/register/register')
        .then(m => m.Register)
  },

  // Admin-only routes.
  {
    path: 'admin/movies',
    canActivate: [authGuard, adminGuard],
    loadComponent: () =>
      import('../app/features/movies/pages/movie-management/movie-management')
        .then(m => m.MovieManagement)
  },

  {
    path: '**',
    redirectTo: 'home'
  }

];
