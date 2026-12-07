import { MovieReviewsResponse } from '../../../core/models/movie-review.model';

export interface ReviewState {
  reviewsData: MovieReviewsResponse | null;
  loading: boolean;
  submitting: boolean;
  error: string | null;
  submitError: string | null;
}

export const initialReviewState: ReviewState = {
  reviewsData: null,
  loading: false,
  submitting: false,
  error: null,
  submitError: null
};