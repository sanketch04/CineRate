
import {
  Component,
  OnInit,
  DestroyRef,
  inject
} from '@angular/core';

import { AsyncPipe, DatePipe } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { Store } from '@ngrx/store';

import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  map,
  filter,
  distinctUntilChanged
} from 'rxjs';

import { MovieState } from '../../data-access/movie.state';
import { MovieActions } from '../../data-access/actions/movie.actions';

import {
  selectMovieDetails,
  selectMovieDetailsLoading,
  selectMovieDetailsError
} from '../../data-access/selectors/movie.selectors';

import { ReviewList } from '../../../reviews/components/review-list/review-list';

@Component({
  selector: 'app-movie-details',
  standalone: true,
  imports: [
    AsyncPipe,
    DatePipe,
    ReviewList
  ],
  templateUrl: './movie-details.html'
})
export class MovieDetails implements OnInit {

  // Dependencies
  private readonly store = inject(Store<{ movies: MovieState }>);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);

  // NgRx Selectors
  readonly movieDetails$ = this.store.select(selectMovieDetails);
  readonly loading$ = this.store.select(selectMovieDetailsLoading);
  readonly error$ = this.store.select(selectMovieDetailsError);

  // Component Initialization
  ngOnInit(): void {

    this.route.paramMap.pipe(

      map(params => Number(params.get('id'))),

      filter(movieId =>
        Number.isInteger(movieId) && movieId > 0
      ),

      distinctUntilChanged(),

      takeUntilDestroyed(this.destroyRef)

    ).subscribe(movieId => {

      this.loadMovieDetails(movieId, 1);

    });

  }

  // Load Movie Details and Reviews
  loadMovieDetails(movieId: number, page: number): void {

    this.store.dispatch(
      MovieActions.loadMovieDetailsWithReviews({
        movieId,
        page
      })
    );

  }

  // TMDB Poster URL
  getTmdbPosterUrl(posterPath: string | null): string {

    if (!posterPath) {
      return '';
    }

    return `https://image.tmdb.org/t/p/w500${posterPath}`;

  }

  // TMDB Backdrop URL
  getTmdbBackdropUrl(backdropPath: string | null): string {

    if (!backdropPath) {
      return '';
    }

    return `https://image.tmdb.org/t/p/w1280${backdropPath}`;

  }

  // Next Review Page
  nextPage(
    movieId: number,
    currentPage: number,
    totalPages: number
  ): void {

    if (currentPage < totalPages) {
      this.loadMovieDetails(movieId, currentPage + 1);
    }

  }

  // Previous Review Page
  previousPage(movieId: number, currentPage: number): void {

    if (currentPage > 1) {
      this.loadMovieDetails(movieId, currentPage - 1);
    }

  }

}
