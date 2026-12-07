
import { createActionGroup, emptyProps, props } from '@ngrx/store';
import { Movie } from '../../../../core/models/movie.model';

export const MovieActions = createActionGroup({
  source: 'Movies',

  events: {

    // Read
    'Load Movies': emptyProps(),
    'Load Movies Success': props<{ movies: Movie[] }>(),
    'Load Movies Failure': props<{ error: string }>(),

    'Load Movie Details': props<{ movieId: number }>(),
    'Load Movie Details Success': props<{ movie: Movie }>(),
    'Load Movie Details Failure': props<{ error: string }>(),

    // Create
    'Create Movie': props<{ formData: FormData }>(),
    'Create Movie Success': emptyProps(),
    'Create Movie Failure': props<{ error: string }>(),

    // Update
    'Update Movie': props<{
      movieId: number;
      formData: FormData;
    }>(),
    'Update Movie Success': emptyProps(),
    'Update Movie Failure': props<{ error: string }>(),

    // Selection
    'Select Movie': props<{ movieId: number }>(),
    'Clear Selected Movie': emptyProps()

  }
});
