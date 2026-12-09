import {
  ApplicationConfig,
  provideBrowserGlobalErrorListeners,
  isDevMode
} from '@angular/core';

import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { provideStore } from '@ngrx/store';
import { provideEffects } from '@ngrx/effects';
import { provideStoreDevtools } from '@ngrx/store-devtools';

import { routes } from './app.routes';

import { movieReducer } from './features/movies/data-access/reducers/movie.reducer';
import { MovieEffects } from './features/movies/data-access/effects/movie.effects';
import { reviewReducer } from './features/movies/data-access/reducers/review.reducer';
import { ReviewEffects } from './features/movies/data-access/effects/review.effects';
import { authInterceptor } from './Auth/interceptors/auth.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),

    provideRouter(routes),
    provideHttpClient(
      withInterceptors([authInterceptor])
    ),

    provideStore({
      movies: movieReducer,
      reviews: reviewReducer,
    }),

    provideEffects([MovieEffects, ReviewEffects]),

    provideStoreDevtools({
      maxAge: 25,
      logOnly: !isDevMode(),
    }),
  ],
};