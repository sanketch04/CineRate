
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

export const selectAllMovies = selectAll;

export const selectMovieEntities = selectEntities;

export const selectMovieIds = selectIds;

export const selectMovieTotal = selectTotal;

export const selectMoviesLoading = createSelector(
  selectMovieState,
  (state) => state.loading
);

export const selectMoviesError = createSelector(
  selectMovieState,
  (state) => state.error
);

export const selectSelectedMovieId = createSelector(
  selectMovieState,
  (state) => state.selectedMovieId
);

export const selectSelectedMovie = createSelector(
  selectMovieEntities,
  selectSelectedMovieId,
  (entities, selectedMovieId) =>
    selectedMovieId === null
      ? null
      : entities[selectedMovieId] ?? null
);

export const selectMovieSaving = createSelector(
  selectMovieState,
  state => state.saving
);

export const selectMovieSaveError = createSelector(selectMovieState, (state) => state.saveError);