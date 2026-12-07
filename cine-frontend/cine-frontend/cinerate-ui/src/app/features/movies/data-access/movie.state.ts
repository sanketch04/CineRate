
import { EntityState } from '@ngrx/entity';
import { Movie } from '../../../core/models/movie.model';

export interface MovieState extends EntityState<Movie> {

  loading: boolean;
  error: string | null;

  saving: boolean;
  saveError: string | null;

  selectedMovieId: number | null;

}

