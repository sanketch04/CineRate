
import { Injectable, inject } from '@angular/core';

import {
  Actions,
  createEffect,
  ofType
} from '@ngrx/effects';

import {
  catchError,
  map,
  of,
  switchMap,
  exhaustMap
} from 'rxjs';

import { MovieService } from '../../../../core/services/movie';
import { MovieActions } from '../actions/movie.actions';

@Injectable()
export class MovieEffects {

  #actions$ = inject(Actions);
  #movieService = inject(MovieService);

  // Load all movies
  loadMovies$ = createEffect(() =>
    this.#actions$.pipe(
      ofType(MovieActions.loadMovies),

      switchMap(() =>
        this.#movieService.getAllMovies().pipe(
          map(movies =>
            MovieActions.loadMoviesSuccess({ movies })
          ),

          catchError(error =>
            of(MovieActions.loadMoviesFailure({
              error: this.getErrorMessage(
                error,
                'Failed to load movies.'
              )
            }))
          )
        )
      )
    )
  );

  // Load movie details
  loadMovieDetails$ = createEffect(() =>
    this.#actions$.pipe(
      ofType(MovieActions.loadMovieDetails),

      switchMap(({ movieId }) =>
        this.#movieService.getMovieById(movieId).pipe(
          map(movie =>
            MovieActions.loadMovieDetailsSuccess({ movie })
          ),

          catchError(error =>
            of(MovieActions.loadMovieDetailsFailure({
              error: this.getErrorMessage(
                error,
                'Unable to load movie details.'
              )
            }))
          )
        )
      )
    )
  );

  // Create movie
  createMovie$ = createEffect(() =>
    this.#actions$.pipe(
      ofType(MovieActions.createMovie),

      exhaustMap(({ formData }) =>
        this.#movieService.createMovie(formData).pipe(
          map(() => MovieActions.createMovieSuccess()),

          catchError(error =>
            of(MovieActions.createMovieFailure({
              error: this.getErrorMessage(
                error,
                'Unable to create movie.'
              )
            }))
          )
        )
      )
    )
  );

  // Update movie
  updateMovie$ = createEffect(() =>
    this.#actions$.pipe(
      ofType(MovieActions.updateMovie),

      exhaustMap(({ movieId, formData }) =>
        this.#movieService.updateMovie(movieId, formData).pipe(
          map(() => MovieActions.updateMovieSuccess()),

          catchError(error =>
            of(MovieActions.updateMovieFailure({
              error: this.getErrorMessage(
                error,
                'Unable to update movie.'
              )
            }))
          )
        )
      )
    )
  );

  // Refresh movie list after successful mutations
  refreshMoviesAfterMutation$ = createEffect(() =>
    this.#actions$.pipe(
      ofType(
        MovieActions.createMovieSuccess,
        MovieActions.updateMovieSuccess
      ),
      map(() => MovieActions.loadMovies())
    )
  );

  private getErrorMessage(
    error: any,
    fallback: string
  ): string {
    return error?.error?.message
      || error?.error?.title
      || error?.message
      || fallback;
  }

}
