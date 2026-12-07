import { createActionGroup, emptyProps, props } from '@ngrx/store';
import { Movie } from '../../../../core/models/movie.model';

export const MovieActions = createActionGroup({
  source: 'Movies',
  events: {
    'Load Movies': emptyProps(),
    'Load Movies Success': props<{ movies: Movie[] }>(),
    'Load Movies Failure': props<{ error: string }>(),

    'Load Movie Details': props<{ movieId: number }>(),
    'Load Movie Details Success': props<{ movie: Movie }>(),
    'Load Movie Details Failure': props<{ error: string }>(),

    'Select Movie': props<{ movieId: number }>(),

    'Clear Selected Movie': emptyProps(),
  },
});