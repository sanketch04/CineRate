
import { createFeatureSelector, createSelector } from '@ngrx/store';

import { MovieState } from '../movie.state';
import { movieAdapter } from '../reducers/movie.reducer';

export const selectMovieState =
  createFeatureSelector<MovieState>('movies');

const {
  selectAll,
  selectEntities,
  selectIds,
  selectTotal
} = movieAdapter.getSelectors(selectMovieState);

// All movies
export const selectAllMovies = selectAll;

export const selectMovieEntities = selectEntities;

export const selectMovieIds = selectIds;

export const selectMovieTotal = selectTotal;

// Movie listing loading and error
export const selectMoviesLoading = createSelector(
  selectMovieState,
  state => state.loading
);

export const selectMoviesError = createSelector(
  selectMovieState,
  state => state.error
);

// Selected movie
export const selectSelectedMovieId = createSelector(
  selectMovieState,
  state => state.selectedMovieId
);

export const selectSelectedMovie = createSelector(
  selectMovieEntities,
  selectSelectedMovieId,
  (entities, selectedMovieId) =>
    selectedMovieId === null
      ? null
      : entities[selectedMovieId] ?? null
);

// Movie saving
export const selectMovieSaving = createSelector(
  selectMovieState,
  state => state.saving
);

export const selectMovieSaveError = createSelector(
  selectMovieState,
  state => state.saveError
);

// Combined movie details and reviews
export const selectMovieDetails = createSelector(
  selectMovieState,
  state => state.movieDetails
);

export const selectMovieDetailsLoading = createSelector(
  selectMovieState,
  state => state.detailsLoading
);

export const selectMovieDetailsError = createSelector(
  selectMovieState,
  state => state.detailsError
);

// TMDB reviews
export const selectTmdbReviews = createSelector(
  selectMovieDetails,
  details => details?.reviews ?? []
);

// CineRate reviews
export const selectCineRateReviews = createSelector(
  selectMovieDetails,
  details => details?.cineRateReviews ?? []
);

// CineRate review summary
export const selectCineRateReviewCount = createSelector(
  selectMovieDetails,
  details => details?.cineRateReviewCount ?? 0
);

export const selectCineRateAverageRating = createSelector(
  selectMovieDetails,
  details => details?.cineRateAverageRating ?? 0
);
