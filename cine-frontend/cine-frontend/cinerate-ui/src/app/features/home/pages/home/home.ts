import { Component, OnInit, inject } from '@angular/core';
import { AsyncPipe } from '@angular/common';
import { Observable } from 'rxjs';

import { Store } from '@ngrx/store';

import { Movie } from '../../../../core/models/movie.model';
import { MovieState } from '../../../movies/data-access/movie.state';

import { MovieCard } from '../../../../shared/components/movie-card/movie-card';

import { MovieActions } from '../../../movies/data-access/actions/movie.actions';

import {
  selectAllMovies,
  selectMoviesLoading,
  selectMoviesError
} from '../../../movies/data-access/selectors/movie.selectors';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [MovieCard, AsyncPipe],
  templateUrl: './home.html',
  styleUrl: './home.scss'
})
export class Home implements OnInit {

  private store = inject(
    Store<{ movies: MovieState }>
  );

  movies$: Observable<Movie[]> =
    this.store.select(selectAllMovies);

  loading$: Observable<boolean> =
    this.store.select(selectMoviesLoading);

  error$: Observable<string | null> =
    this.store.select(selectMoviesError);

  ngOnInit(): void {
    this.store.dispatch(MovieActions.loadMovies());
  }
}