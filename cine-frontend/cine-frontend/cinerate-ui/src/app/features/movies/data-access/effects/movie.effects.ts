import { Injectable, inject } from '@angular/core';

import { Actions, createEffect, ofType } from '@ngrx/effects';

import { catchError, map, of, switchMap } from 'rxjs';

import { MovieService } from '../../../../core/services/movie';

import { MovieActions } from '../actions/movie.actions';

@Injectable()
export class MovieEffects {

  #actions$ = inject(Actions);
  #movieService = inject(MovieService);

 loadMovies$ = createEffect(() =>
  this.#actions$.pipe(
    ofType(MovieActions.loadMovies),

    switchMap(() => {
      console.log('1. Load Movies action received');

      return this.#movieService.getAllMovies().pipe(

        map((movies) => {
          console.log('2. API response received:', movies);
          console.log('3. Movies count:', movies.length);

          return MovieActions.loadMoviesSuccess({ movies });
        }),

        catchError((error) => {
          console.error('API ERROR:', error);

          return of(
            MovieActions.loadMoviesFailure({
              error: error?.error?.message
                || error?.message
                || 'Failed to load movies.'
            })
          );
        })
      );
    })
  )
);

  // Load a particular movie
loadMovieDetails$ = createEffect(() =>
  this.#actions$.pipe(

    ofType(MovieActions.loadMovieDetails),

    switchMap(({ movieId }) =>
      this.#movieService.getMovieById(movieId).pipe(

        map(movie =>
          MovieActions.loadMovieDetailsSuccess({ movie })
        ),

        catchError(error =>
          of(
            MovieActions.loadMovieDetailsFailure({
              error: error?.error?.message
                || error?.message
                || 'Unable to load movie details.'
            })
          )
        )

      )
    )
  )
);

}