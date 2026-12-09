
import { EntityState } from '@ngrx/entity';

import { Movie } from '../../../core/models/movie.model';
import { TmdbMovieDetails } from '../../../core/models/tmdb-movie-details.model';

export interface MovieState extends EntityState<Movie> {
  // Movie listing
  loading: boolean;
  error: string | null;

  // Movie create, update and delete
  saving: boolean;
  saveError: string | null;

  // Selected movie
  selectedMovieId: number | null;

  // Combined movie details and reviews

  movieDetails: TmdbMovieDetails | null;
  detailsLoading: boolean;
  detailsError: string | null;
}
