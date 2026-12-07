import { createFeatureSelector, createSelector } from '@ngrx/store';

import { ReviewState } from '../review.state';

export const selectReviewState =
  createFeatureSelector<ReviewState>('reviews');

export const selectReviewsData = createSelector(
  selectReviewState,
  state => state.reviewsData
);

export const selectMovieReviews = createSelector(
  selectReviewsData,
  data => data?.reviews ?? []
);

export const selectAverageRating = createSelector(
  selectReviewsData,
  data => data?.averageRating ?? 0
);

export const selectTotalReviews = createSelector(
  selectReviewsData,
  data => data?.totalReviews ?? 0
);

export const selectReviewPage = createSelector(
  selectReviewsData,
  data => data?.page ?? 1
);

export const selectReviewPageSize = createSelector(
  selectReviewsData,
  data => data?.pageSize ?? 10
);

export const selectReviewsLoading = createSelector(
  selectReviewState,
  state => state.loading
);

export const selectReviewSubmitting = createSelector(
  selectReviewState,
  state => state.submitting
);

export const selectReviewError = createSelector(
  selectReviewState,
  state => state.error
);

export const selectReviewSubmitError = createSelector(
  selectReviewState,
  state => state.submitError
);