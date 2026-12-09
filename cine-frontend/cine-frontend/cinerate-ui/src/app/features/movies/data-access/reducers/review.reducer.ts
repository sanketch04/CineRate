import { createReducer, on } from '@ngrx/store';

import {
  ReviewState,
  initialReviewState
} from '../review.state';

import { ReviewActions } from '../actions/review.actions';

export const reviewReducer = createReducer<ReviewState>(

  initialReviewState,

  // Loading reviews
  on(ReviewActions.loadMovieReviews, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  // Reviews loaded successfully
  on(ReviewActions.loadMovieReviewsSuccess, (state, { response }) => ({
    ...state,
    reviewsData: response,
    loading: false,
    error: null
  })),

  // Loading failed
  on(ReviewActions.loadMovieReviewsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Creating review
  on(ReviewActions.createMovieReview, (state) => ({
    ...state,
    submitting: true,
    submitError: null
  })),

  // Review created
  on(ReviewActions.createMovieReviewSuccess, (state) => ({
    ...state,
    submitting: false,
    submitError: null
  })),

  // Creating review failed
  on(ReviewActions.createMovieReviewFailure, (state, { error }) => ({
    ...state,
    submitting: false,
    submitError: error
  }))

);