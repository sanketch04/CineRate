
import { createReducer, on } from '@ngrx/store';
import { createEntityAdapter } from '@ngrx/entity';

import { Movie } from '../../../../core/models/movie.model';
import { MovieState } from '../movie.state';
import { MovieActions } from '../actions/movie.actions';

export const movieAdapter = createEntityAdapter<Movie>({
  selectId: (movie) => movie.id,
  sortComparer: (a, b) => a.title.localeCompare(b.title)
});

export const initialMovieState: MovieState =
  movieAdapter.getInitialState({
    loading: false,
    error: null,
    selectedMovieId: null
  });

export const movieReducer = createReducer<MovieState>(

  initialMovieState,

  // Load all movies
  on(MovieActions.loadMovies, (state) => ({
    ...state,
    loading: true,
    error: null
  })),

  // Load movies successfully
  on(MovieActions.loadMoviesSuccess, (state, { movies }) =>
    movieAdapter.setAll(movies, {
      ...state,
      loading: false,
      error: null
    })
  ),

  // Load movies failed
  on(MovieActions.loadMoviesFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Start loading movie details
    on(MovieActions.loadMovieDetails, (state) => ({
      ...state,
      loading: true,
      error: null,
      selectedMovieId: null
    })),

  // Load one movie successfully
  on(MovieActions.loadMovieDetailsSuccess, (state, { movie }) =>
    movieAdapter.upsertOne(movie, {
      ...state,
      loading: false,
      error: null,
      selectedMovieId: movie.id
    })
  ),

  // Load movie details failed
  on(MovieActions.loadMovieDetailsFailure, (state, { error }) => ({
    ...state,
    loading: false,
    error
  })),

  // Select movie
  on(MovieActions.selectMovie, (state, { movieId }) => ({
    ...state,
    selectedMovieId: movieId
  })),

  // Clear selected movie
  on(MovieActions.clearSelectedMovie, (state) => ({
    ...state,
    selectedMovieId: null
  }))

);
