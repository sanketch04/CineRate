
import { Routes } from '@angular/router';

export const routes: Routes = [

    // Default route
    {
        path: '',
        redirectTo: 'home',
        pathMatch: 'full'
    },

    // Home page
    {
        path: 'home',
        loadComponent: () =>
            import('./features/home/pages/home/home')
                .then(m => m.Home)
    },

    // Movie details page
    {
        path: 'movies/:id',
        loadComponent: () =>
            import('./features/movies/pages/movie-details/movie-details')
        .then(m => m.MovieDetails)
    },
    
    // Always keep wildcard route LAST
    {
        path: '**',
        redirectTo: 'home'
    }

];
