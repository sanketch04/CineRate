
import { createFeatureSelector, createSelector } from '@ngrx/store';

import { MovieState } from '../movie.state';
import { movieAdapter } from '../reducers/movie.reducer';

// Get Movies feature state
export const selectMovieState =
  createFeatureSelector<MovieState>('movies');

// Connect Entity Adapter selectors to Movies feature state
const {
  selectAll,
  selectEntities,
  selectIds,
  selectTotal
} = movieAdapter.getSelectors(selectMovieState);

// Get all movies
export const selectAllMovies = selectAll;

// Get movie entities
export const selectMovieEntities = selectEntities;

// Get movie IDs
export const selectMovieIds = selectIds;

// Get total movie count
export const selectMovieTotal = selectTotal;

// Get loading status
export const selectMoviesLoading = createSelector(
  selectMovieState,
  (state) => state.loading
);

// Get error
export const selectMoviesError = createSelector(
  selectMovieState,
  (state) => state.error
);

// Get selected movie ID
export const selectSelectedMovieId = createSelector(
  selectMovieState,
  (state) => state.selectedMovieId
);

// Get selected movie
export const selectSelectedMovie = createSelector(
  selectMovieEntities,
  selectSelectedMovieId,
  (entities, selectedMovieId) =>
    selectedMovieId === null
      ? null
      : entities[selectedMovieId] ?? null
);
