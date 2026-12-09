
import { createReducer, on } from '@ngrx/store';
import { createEntityAdapter } from '@ngrx/entity';

import { Movie } from '../../../../core/models/movie.model';
import { MovieState } from '../movie.state';
import { MovieActions } from '../actions/movie.actions';

export const movieAdapter = createEntityAdapter<Movie>({
  selectId: movie => movie.id,
  sortComparer: (a, b) => a.title.localeCompare(b.title)
});

export const initialMovieState: MovieState = movieAdapter.getInitialState({
  // Movie listing
  loading: false,
  error: null,

  // Movie mutations
  saving: false,
  saveError: null,

  // Selection
  selectedMovieId: null,

  // Combined movie details
  movieDetails: null,
  detailsLoading: false,
  detailsError: null,
});

export const movieReducer = createReducer<MovieState>(
  initialMovieState,

  // READ: All movies
  on(MovieActions.loadMovies, (state) => ({
    ...state,
    loading: true,
    error: null,
  })),

  on(MovieActions.loadMoviesSuccess, (state, { movies }) =>
    movieAdapter.setAll(movies, {
      ...state,
      loading: false,
      error: null,
    }),
  ),

  on(MovieActions.loadMoviesFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error,
  })),

  // READ: Basic movie details
  on(MovieActions.loadMovieDetails, (state) => ({
    ...state,
    loading: true,
    error: null,
    selectedMovieId: null,
  })),

  on(MovieActions.loadMovieDetailsSuccess, (state, { movie }) =>
    movieAdapter.upsertOne(movie, {
      ...state,
      loading: false,
      error: null,
      selectedMovieId: movie.id,
    }),
  ),

  on(MovieActions.loadMovieDetailsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error,
  })),

  // READ: Combined movie details and reviews
  on(MovieActions.loadMovieDetailsWithReviews, (state) => ({
    ...state,
    detailsLoading: true,
    detailsError: null,
    movieDetails: null,
  })),

  on(MovieActions.loadMovieDetailsWithReviewsSuccess, (state, { details }) => ({
    ...state,
    movieDetails: details,
    detailsLoading: false,
    detailsError: null,
  })),

  on(MovieActions.loadMovieDetailsWithReviewsFailure, (state, { error }) => ({
    ...state,
    detailsLoading: false,
    detailsError: error,
  })),

  // CREATE
  on(MovieActions.createMovie, (state) => ({
    ...state,
    saving: true,
    saveError: null,
  })),

  on(MovieActions.createMovieSuccess, (state) => ({
    ...state,
    saving: false,
    saveError: null,
  })),

  on(MovieActions.createMovieFailure, (state, { error }) => ({
    ...state,
    saving: false,
    saveError: error,
  })),

  // UPDATE
  on(MovieActions.updateMovie, (state) => ({
    ...state,
    saving: true,
    saveError: null,
  })),

  on(MovieActions.updateMovieSuccess, (state) => ({
    ...state,
    saving: false,
    saveError: null,
  })),

  on(MovieActions.updateMovieFailure, (state, { error }) => ({
    ...state,
    saving: false,
    saveError: error,
  })),

  // DELETE
  on(MovieActions.deleteMovie, (state) => ({
    ...state,
    saving: true,
    saveError: null,
  })),

  on(MovieActions.deleteMovieSuccess, (state, { movieId }) => ({
    ...movieAdapter.removeOne(movieId, state),
    saving: false,
    saveError: null,
    selectedMovieId: state.selectedMovieId === movieId ? null : state.selectedMovieId,
    movieDetails: state.movieDetails?.cineRateMovieId === movieId ? null : state.movieDetails,
  })),

  on(MovieActions.deleteMovieFailure, (state, { error }) => ({
    ...state,
    saving: false,
    saveError: error,
  })),

  // SELECTION
  on(MovieActions.selectMovie, (state, { movieId }) => ({
    ...state,
    selectedMovieId: movieId,
  })),

  on(MovieActions.clearSelectedMovie, (state) => ({
    ...state,
    selectedMovieId: null,
    movieDetails: null,
    detailsError: null,
  })),
);
