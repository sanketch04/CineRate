
import { createReducer, on } from '@ngrx/store';
import { createEntityAdapter } from '@ngrx/entity';

import { Movie } from '../../../../core/models/movie.model';
import { MovieState } from '../movie.state';
import { MovieActions } from '../actions/movie.actions';

export const movieAdapter = createEntityAdapter<Movie>({
  selectId: movie => movie.id,
  sortComparer: (a, b) => a.title.localeCompare(b.title)
});

export const initialMovieState: MovieState =
  movieAdapter.getInitialState({

    loading: false,
    error: null,

    saving: false,
    saveError: null,

    selectedMovieId: null

  });

export const movieReducer = createReducer<MovieState>(
  initialMovieState,

  // Load all movies
  on(MovieActions.loadMovies, state => ({
    ...state,
    loading: true,
    error: null
  })),

  on(MovieActions.loadMoviesSuccess, (state, { movies }) =>
    movieAdapter.setAll(movies, {
      ...state,
      loading: false,
      error: null
    })
  ),

  on(MovieActions.loadMoviesFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Load movie details
  on(MovieActions.loadMovieDetails, state => ({
    ...state,
    loading: true,
    error: null,
    selectedMovieId: null
  })),

  on(MovieActions.loadMovieDetailsSuccess, (state, { movie }) =>
    movieAdapter.upsertOne(movie, {
      ...state,
      loading: false,
      error: null,
      selectedMovieId: movie.id
    })
  ),

  on(MovieActions.loadMovieDetailsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Create movie
  on(MovieActions.createMovie, state => ({
    ...state,
    saving: true,
    saveError: null
  })),

  on(MovieActions.createMovieSuccess, state => ({
    ...state,
    saving: false,
    saveError: null
  })),

  on(MovieActions.createMovieFailure, (state, { error }) => ({
    ...state,
    saving: false,
    saveError: error
  })),

  // Update movie
  on(MovieActions.updateMovie, state => ({
    ...state,
    saving: true,
    saveError: null
  })),

  on(MovieActions.updateMovieSuccess, state => ({
    ...state,
    saving: false,
    saveError: null
  })),

  on(MovieActions.updateMovieFailure, (state, { error }) => ({
    ...state,
    saving: false,
    saveError: error
  })),

  // Select movie
  on(MovieActions.selectMovie, (state, { movieId }) => ({
    ...state,
    selectedMovieId: movieId
  })),

  // Clear selection
  on(MovieActions.clearSelectedMovie, state => ({
    ...state,
    selectedMovieId: null
  }))
);
