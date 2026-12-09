
import {
  Component,
  OnInit,
  OnDestroy,
  inject
} from '@angular/core';

import { AsyncPipe } from '@angular/common';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { Store } from '@ngrx/store';
import { Actions, ofType } from '@ngrx/effects';
import { Subject, takeUntil } from 'rxjs';

import { Movie } from '../../../../core/models/movie.model';
import { MovieState } from '../../data-access/movie.state';

import { MovieActions } from '../../data-access/actions/movie.actions';

import {
  selectAllMovies,
  selectMoviesLoading,
  selectMoviesError,
  selectMovieSaving,
  selectMovieSaveError
} from '../../data-access/selectors/movie.selectors';

import { getPosterUrl } from '../../../../core/utils/image-url.util';

@Component({
  selector: 'app-movie-management',
  standalone: true,
  imports: [
    AsyncPipe,
    ReactiveFormsModule
  ],
  templateUrl: './movie-management.html',
  styleUrl: './movie-management.scss'
})
export class MovieManagement implements OnInit, OnDestroy {

    private clearBlobPreview(): void {
      if (this.posterPreview?.startsWith('blob:')) {
        URL.revokeObjectURL(this.posterPreview);
      }
    }

  #fb = inject(FormBuilder);

  #store = inject(Store<{ movies: MovieState }>);

  #actions$ = inject(Actions);

  #destroy$ = new Subject<void>();

  // Store selectors
  movies$ = this.#store.select(selectAllMovies);

  loading$ = this.#store.select(selectMoviesLoading);

  error$ = this.#store.select(selectMoviesError);

  saving$ = this.#store.select(selectMovieSaving);

  saveError$ = this.#store.select(selectMovieSaveError);

  // Form
  movieForm = this.#fb.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    directorName: ['', Validators.required],
    releaseYear: [
      new Date().getFullYear(),
      [Validators.required, Validators.min(1888), Validators.max(2100)]
    ],
    genre: ['', Validators.required],
    description: ['', Validators.required]
  });

  // Component state
  selectedMovie: Movie | null = null;

  selectedPoster: File | null = null;

  posterPreview: string | null = null;

  successMessage = '';

  constructor() {}

  ngOnInit(): void {

    this.#store.dispatch(MovieActions.loadMovies());

    // Handle successful create
    this.#actions$
      .pipe(
        ofType(MovieActions.createMovieSuccess),
        takeUntil(this.#destroy$)
      )
      .subscribe(() => {
        this.resetForm();
        this.successMessage = 'Movie created successfully.';
      });

    // Handle successful update
    this.#actions$
      .pipe(
        ofType(MovieActions.updateMovieSuccess),
        takeUntil(this.#destroy$)
      )
      .subscribe(() => {
        this.resetForm();
        this.successMessage = 'Movie updated successfully.';
      });

    // Handle successful delete
    this.#actions$
      .pipe(
        ofType(MovieActions.deleteMovieSuccess),
        takeUntil(this.#destroy$)
      )
      .subscribe(() => {
        this.successMessage = 'Movie deleted successfully.';
      });
  }

  // Poster selection
  onPosterSelected(event: Event): void {
    this.clearBlobPreview();

    const input = event.target as HTMLInputElement;

    const file = input.files?.[0];

    if (!file) {
      return;
    }

    const allowedTypes = ['image/jpeg', 'image/png', 'image/webp'];

    if (!allowedTypes.includes(file.type)) {
      this.successMessage = '';
      this.movieForm.setErrors({ invalidPoster: true });
      input.value = '';
      return;
    }

    if (file.size > 5 * 1024 * 1024) {
      this.movieForm.setErrors({ posterTooLarge: true });
      input.value = '';
      return;
    }

    this.movieForm.setErrors(null);

    this.selectedPoster = file;

    this.posterPreview = URL.createObjectURL(file);
  }

  // Create movie
  submitMovie(): void {

    if (this.movieForm.invalid) {
      this.movieForm.markAllAsTouched();
      return;
    }

    if (!this.selectedMovie && !this.selectedPoster) {
      this.movieForm.setErrors({ posterRequired: true });
      return;
    }

    const formData = this.buildFormData();

    if (this.selectedMovie) {

      this.#store.dispatch(
        MovieActions.updateMovie({
          movieId: this.selectedMovie.id,
          formData
        })
      );

    } else {

      this.#store.dispatch(
        MovieActions.createMovie({ formData })
      );

    }
  }

  // Prepare multipart form data
  private buildFormData(): FormData {

    const formData = new FormData();

    const value = this.movieForm.getRawValue();

    formData.append('Title', value.title.trim());

    formData.append(
      'DirectorName',
      value.directorName.trim()
    );

    formData.append(
      'ReleaseYear',
      value.releaseYear.toString()
    );

    formData.append('Genre', value.genre.trim());

    formData.append(
      'Description',
      value.description.trim()
    );

    if (this.selectedPoster) {
      formData.append('Poster', this.selectedPoster);
    }

    return formData;
  }

  // Load movie into edit form
  editMovie(movie: Movie): void {

    this.selectedMovie = movie;

    this.movieForm.patchValue({
      title: movie.title,
      directorName: movie.directorName,
      releaseYear: movie.releaseYear,
      genre: movie.genre,
      description: movie.description
    });

    this.selectedPoster = null;

    this.posterPreview = movie.posterUrl
      ? getPosterUrl(movie.posterUrl)
      : null;

    this.successMessage = '';

    window.scrollTo({
      top: 0,
      behavior: 'smooth'
    });
  }

  // Delete movie
  deleteMovie(movie: Movie): void {

    const confirmed = window.confirm(
      `Are you sure you want to delete "${movie.title}"?`
    );

    if (!confirmed) {
      return;
    }

    this.#store.dispatch(
      MovieActions.deleteMovie({
        movieId: movie.id
      })
    );
  }

  // Reset form
  resetForm(): void {

    this.selectedMovie = null;

    this.selectedPoster = null;

    this.posterPreview = null;

    this.movieForm.reset({
      title: '',
      directorName: '',
      releaseYear: new Date().getFullYear(),
      genre: '',
      description: ''
    });

    this.movieForm.setErrors(null);
  }

  // Poster URL
  getPosterUrl(path: string | null): string {
    return getPosterUrl(path);
  }

  ngOnDestroy(): void {

    if (this.posterPreview?.startsWith('blob:')) {
      URL.revokeObjectURL(this.posterPreview);
    }

    this.#destroy$.next();
    this.#destroy$.complete();
  }

}
