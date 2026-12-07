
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

import { ReviewService } from '../../../../core/services/review.service';
import { ReviewActions } from '../actions/review.actions';

@Injectable()
export class ReviewEffects {

  private actions$ = inject(Actions);
  private reviewService = inject(ReviewService);

  // Load reviews for a movie
  loadMovieReviews$ = createEffect(() =>
    this.actions$.pipe(

      ofType(ReviewActions.loadMovieReviews),

      switchMap(({ movieId, page, pageSize }) =>
        this.reviewService.getMovieReviews(
          movieId,
          page,
          pageSize
        ).pipe(

          map(response =>
            ReviewActions.loadMovieReviewsSuccess({
              response
            })
          ),

          catchError(error =>
            of(
              ReviewActions.loadMovieReviewsFailure({
                error: error?.error?.message
                  || error?.message
                  || 'Unable to load reviews.'
              })
            )
          )

        )
      )
    )
  );

  // Submit a new review
  createMovieReview$ = createEffect(() =>
    this.actions$.pipe(

      ofType(ReviewActions.createMovieReview),

      exhaustMap(({ movieId, request, page, pageSize }) =>
        this.reviewService.createMovieReview(
          movieId,
          request
        ).pipe(

          map(() =>
            ReviewActions.createMovieReviewSuccess({
              movieId,
              page,
              pageSize
            })
          ),

          catchError(error =>
            of(
              ReviewActions.createMovieReviewFailure({
                error: error?.error?.message
                  || error?.message
                  || 'Unable to submit your review.'
              })
            )
          )

        )
      )
    )
  );

  // Reload reviews after successful submission
  reloadReviewsAfterCreate$ = createEffect(() =>
    this.actions$.pipe(

      ofType(ReviewActions.createMovieReviewSuccess),

      map(({ movieId, page, pageSize }) =>
        ReviewActions.loadMovieReviews({
          movieId,
          page,
          pageSize
        })
      )

    )
  );

}
