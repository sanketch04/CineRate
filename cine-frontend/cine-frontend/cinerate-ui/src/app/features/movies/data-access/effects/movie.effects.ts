
import { Injectable, inject } from '@angular/core';

import {
  Actions,
  createEffect,
  ofType
} from '@ngrx/effects';

import { catchError, map, of, switchMap, exhaustMap } from 'rxjs';

import { MovieService } from '../../../../core/services/movie';
import { MovieActions } from '../actions/movie.actions';
import { ApiErrorService } from '../../../../core/services/api-error.service';

@Injectable()
export class MovieEffects {
  #apiErrorService = inject(ApiErrorService);
  #actions$ = inject(Actions);
  #movieService = inject(MovieService);

  // READ: Get all movies
  loadMovies$ = createEffect(() =>
    this.#actions$.pipe(
      ofType(MovieActions.loadMovies),

      switchMap(() =>
        this.#movieService.getAllMovies().pipe(
          map((movies) => MovieActions.loadMoviesSuccess({ movies })),

          catchError((error) =>
            of(
              MovieActions.loadMoviesFailure({
                error: this.getErrorMessage(error, 'Failed to load movies.'),
              }),
            ),
          ),
        ),
      ),
    ),
  );

  // READ: Get basic movie details
  loadMovieDetails$ = createEffect(() =>
    this.#actions$.pipe(
      ofType(MovieActions.loadMovieDetails),

      switchMap(({ movieId }) =>
        this.#movieService.getMovieById(movieId).pipe(
          map((movie) => MovieActions.loadMovieDetailsSuccess({ movie })),

          catchError((error) =>
            of(
              MovieActions.loadMovieDetailsFailure({
                error: this.getErrorMessage(error, 'Unable to load movie details.'),
              }),
            ),
          ),
        ),
      ),
    ),
  );

  // READ: Get movie details with TMDB and CineRate reviews
  loadMovieDetailsWithReviews$ = createEffect(() =>
    this.#actions$.pipe(
      ofType(MovieActions.loadMovieDetailsWithReviews),

      switchMap(({ movieId, page }) =>
        this.#movieService.getMovieDetailsWithReviews(movieId, page).pipe(
          map((details) =>
            MovieActions.loadMovieDetailsWithReviewsSuccess({
              details,
            }),
          ),

          catchError((error) =>
            of(
              MovieActions.loadMovieDetailsWithReviewsFailure({
                error: this.getErrorMessage(error, 'Unable to load movie details and reviews.'),
              }),
            ),
          ),
        ),
      ),
    ),
  );

  // CREATE
  createMovie$ = createEffect(() =>
    this.#actions$.pipe(
      ofType(MovieActions.createMovie),

      exhaustMap(({ formData }) =>
        this.#movieService.createMovie(formData).pipe(
          map(() => MovieActions.createMovieSuccess()),

          catchError((error) =>
            of(
              MovieActions.createMovieFailure({
                error: this.getErrorMessage(error, 'Unable to create movie.'),
              }),
            ),
          ),
        ),
      ),
    ),
  );

  // UPDATE
  updateMovie$ = createEffect(() =>
    this.#actions$.pipe(
      ofType(MovieActions.updateMovie),

      exhaustMap(({ movieId, formData }) =>
        this.#movieService.updateMovie(movieId, formData).pipe(
          map(() => MovieActions.updateMovieSuccess()),

          catchError((error) =>
            of(
              MovieActions.updateMovieFailure({
                error: this.getErrorMessage(error, 'Unable to update movie.'),
              }),
            ),
          ),
        ),
      ),
    ),
  );

  // DELETE
  deleteMovie$ = createEffect(() =>
    this.#actions$.pipe(
      ofType(MovieActions.deleteMovie),

      exhaustMap(({ movieId }) =>
        this.#movieService.deleteMovie(movieId).pipe(
          map(() => MovieActions.deleteMovieSuccess({ movieId })),

          catchError((error) =>
            of(
              MovieActions.deleteMovieFailure({
                error: this.getErrorMessage(error, 'Unable to delete movie.'),
              }),
            ),
          ),
        ),
      ),
    ),
  );

  // Refresh list after CREATE, UPDATE or DELETE
  refreshMoviesAfterMutation$ = createEffect(() =>
    this.#actions$.pipe(
      ofType(
        MovieActions.createMovieSuccess,
        MovieActions.updateMovieSuccess,
        MovieActions.deleteMovieSuccess,
      ),

      map(() => MovieActions.loadMovies()),
    ),
  );

  // Error message helper
  private getErrorMessage(error: unknown, fallback: string): string {
    return this.#apiErrorService.getMessage(error, fallback);
  }
}
