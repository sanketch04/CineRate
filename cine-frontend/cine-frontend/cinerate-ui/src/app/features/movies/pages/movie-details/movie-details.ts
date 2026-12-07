
import {
  Component,
  OnInit,
  inject,
  DestroyRef
} from '@angular/core';

import { AsyncPipe } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { Store } from '@ngrx/store';

import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { map, filter, distinctUntilChanged } from 'rxjs';

import { MovieState } from '../../data-access/movie.state';
import { MovieActions } from '../../data-access/actions/movie.actions';

import {
  selectSelectedMovie,
  selectMoviesLoading,
  selectMoviesError
} from '../../data-access/selectors/movie.selectors';

import { ReviewList } from '../../../reviews/components/review-list/review-list';

import { getPosterUrl } from '../../../../core/utils/image-url.util';

@Component({
  selector: 'app-movie-details',
  standalone: true,
  imports: [AsyncPipe, ReviewList],
  templateUrl: './movie-details.html'
})
export class MovieDetails implements OnInit {

  private store = inject(Store<{ movies: MovieState }>);
  private route = inject(ActivatedRoute);
  private destroyRef = inject(DestroyRef);

  movie$ = this.store.select(selectSelectedMovie);
  loading$ = this.store.select(selectMoviesLoading);
  error$ = this.store.select(selectMoviesError);

  ngOnInit(): void {

    this.route.paramMap.pipe(

      map(params => Number(params.get('id'))),

      filter(movieId =>
        Number.isInteger(movieId) && movieId > 0
      ),

      distinctUntilChanged(),

      takeUntilDestroyed(this.destroyRef)

    ).subscribe(movieId => {

      console.log('Loading movie ID:', movieId);

      this.store.dispatch(
        MovieActions.loadMovieDetails({ movieId })
      );

    });

  }

  getPosterUrl(posterPath: string | null): string {
    return getPosterUrl(posterPath);
  }
}
