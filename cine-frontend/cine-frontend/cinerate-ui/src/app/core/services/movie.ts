
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Movie } from '../models/movie.model';
import { TmdbMovieDetails } from '../models/tmdb-movie-details.model';
import { API_CONSTANTS } from '../constants/api.constants';

@Injectable({
  providedIn: 'root',
})
export class MovieService {
  #http = inject(HttpClient);

  #moviesUrl = `${API_CONSTANTS.BASE_URL}${API_CONSTANTS.MOVIES}`;

  #movieUrl(movieId: number): string {
    return `${this.#moviesUrl}/${movieId}`;
  }

  #createFormDataUrl(): string {
    return this.#moviesUrl;
  }

  // Get all movies
  getAllMovies(): Observable<Movie[]> {
    return this.#http.get<Movie[]>(this.#moviesUrl);
  }

  // Get movie by ID
  getMovieById(movieId: number): Observable<Movie> {
    return this.#http.get<Movie>(this.#movieUrl(movieId));
  }

  // Get movie details TMDB
  getMovieDetailsWithReviews(movieId: number, page: number = 1): Observable<TmdbMovieDetails> {
    return this.#http.get<TmdbMovieDetails>(`${this.#movieUrl(movieId)}/tmdb`, {
      params: {
        page: page,
      },
    });
  }

  // Create movie
  createMovie(formData: FormData): Observable<unknown> {
    return this.#http.post<unknown>(this.#createFormDataUrl(), formData);
  }

  // Update movie
  updateMovie(movieId: number, formData: FormData): Observable<void> {
    return this.#http.put<void>(this.#movieUrl(movieId), formData);
  }

  // Delete movie
  deleteMovie(movieId: number): Observable<void> {
    return this.#http.delete<void>(this.#movieUrl(movieId));
  }
}
