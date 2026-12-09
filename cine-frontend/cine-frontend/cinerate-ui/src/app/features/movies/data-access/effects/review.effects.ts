import { Injectable, inject } from '@angular/core';
import { Actions, createEffect, ofType } from '@ngrx/effects';
import { ApiErrorService } from '../../../../core/services/api-error.service';

import {
  catchError,
  map,
  of,
  switchMap,
  exhaustMap
} from 'rxjs';

import { ReviewService } from '../../../../core/services/review.service';
import { ReviewActions } from '../actions/review.actions';

@Injectable()
export class ReviewEffects {
  private apiErrorService = inject(ApiErrorService);
  private actions$ = inject(Actions);
  private reviewService = inject(ReviewService);

  // Load reviews for a movie
  loadMovieReviews$ = createEffect(() =>
    this.actions$.pipe(
      ofType(ReviewActions.loadMovieReviews),

      switchMap(({ movieId, page, pageSize }) =>
        this.reviewService.getMovieReviews(movieId, page, pageSize).pipe(
          map((response) =>
            ReviewActions.loadMovieReviewsSuccess({
              response,
            }),
          ),

          catchError((error) =>
            of(
              ReviewActions.loadMovieReviewsFailure({
                error: this.apiErrorService.getMessage(
                  error,
                  'We could not load the reviews. Please try again.',
                ),
              }),
            ),
          ),
        ),
      ),
    ),
  );

  // Submit a new review
  createMovieReview$ = createEffect(() =>
    this.actions$.pipe(
      ofType(ReviewActions.createMovieReview),

      exhaustMap(({ movieId, request, page, pageSize }) =>
        this.reviewService.createMovieReview(movieId, request).pipe(
          map(() =>
            ReviewActions.createMovieReviewSuccess({
              movieId,
              page,
              pageSize,
            }),
          ),

          catchError((error) =>
            of(
              ReviewActions.createMovieReviewFailure({
                error: this.apiErrorService.getMessage(
                  error,
                  'We could not submit your review. Please try again.',
                ),
              }),
            ),
          ),
        ),
      ),
    ),
  );

  // Reload reviews after successful submission
  reloadReviewsAfterCreate$ = createEffect(() =>
    this.actions$.pipe(
      ofType(ReviewActions.createMovieReviewSuccess),

      map(({ movieId, page, pageSize }) =>
        ReviewActions.loadMovieReviews({
          movieId,
          page,
          pageSize,
        }),
      ),
    ),
  );
}
