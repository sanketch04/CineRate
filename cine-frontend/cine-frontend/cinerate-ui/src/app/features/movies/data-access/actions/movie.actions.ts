
import { createActionGroup, emptyProps, props } from '@ngrx/store';

import { Movie } from '../../../../core/models/movie.model';
import { TmdbMovieDetails } from '../../../../core/models/tmdb-movie-details.model';

export const MovieActions = createActionGroup({
  source: 'Movies',

  events: {
    // READ: All movies
    'Load Movies': emptyProps(),
    'Load Movies Success': props<{ movies: Movie[] }>(),
    'Load Movies Failure': props<{ error: string }>(),

    // READ: Basic movie details
    'Load Movie Details': props<{ movieId: number }>(),
    'Load Movie Details Success': props<{ movie: Movie }>(),
    'Load Movie Details Failure': props<{ error: string }>(),

    // READ: Movie details with TMDB and CineRate reviews
    'Load Movie Details With Reviews': props<{
      movieId: number;
      page: number;
    }>(),

    'Load Movie Details With Reviews Success': props<{
      details: TmdbMovieDetails;
    }>(),

    'Load Movie Details With Reviews Failure': props<{
      error: string;
    }>(),

    // CREATE
    'Create Movie': props<{ formData: FormData }>(),
    'Create Movie Success': emptyProps(),
    'Create Movie Failure': props<{ error: string }>(),

    // UPDATE
    'Update Movie': props<{
      movieId: number;
      formData: FormData;
    }>(),
    'Update Movie Success': emptyProps(),
    'Update Movie Failure': props<{ error: string }>(),

    // DELETE
    'Delete Movie': props<{ movieId: number }>(),
    'Delete Movie Success': props<{ movieId: number }>(),
    'Delete Movie Failure': props<{ error: string }>(),

    // SELECTION
    'Select Movie': props<{ movieId: number }>(),
    'Clear Selected Movie': emptyProps(),
  },
});
