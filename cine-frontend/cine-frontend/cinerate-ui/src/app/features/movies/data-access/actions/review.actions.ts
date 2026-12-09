import { createActionGroup, emptyProps, props } from '@ngrx/store';

import {
  CreateMovieReviewRequest,
  MovieReviewsResponse
} from '../../../../core/models/movie-review.model';

export const ReviewActions = createActionGroup({
  source: 'Reviews',

  events: {
    'Load Movie Reviews': props<{
      movieId: number;
      page: number;
      pageSize: number;
    }>(),

    'Load Movie Reviews Success': props<{
      response: MovieReviewsResponse;
    }>(),

    'Load Movie Reviews Failure': props<{
      error: string;
    }>(),

    'Create Movie Review': props<{
      movieId: number;
      request: CreateMovieReviewRequest;
      page: number;
      pageSize: number;
    }>(),

    'Create Movie Review Success': props<{
      movieId: number;
      page: number;
      pageSize: number;
    }>(),

    'Create Movie Review Failure': props<{
      error: string;
    }>(),
  },
});