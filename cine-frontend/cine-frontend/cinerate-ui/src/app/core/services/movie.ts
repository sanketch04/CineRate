
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Movie } from '../models/movie.model';
import { API_CONSTANTS } from '../constants/api.constants';

@Injectable({
  providedIn: 'root'
})
export class MovieService {

  #http = inject(HttpClient);

  #moviesUrl = `${API_CONSTANTS.BASE_URL}${API_CONSTANTS.MOVIES}`;

  // Get all movies
  getAllMovies(): Observable<Movie[]> {
    return this.#http.get<Movie[]>(this.#moviesUrl);
  }

  // Get movie by ID
  getMovieById(movieId: number): Observable<Movie> {
    return this.#http.get<Movie>(
      `${this.#moviesUrl}/${movieId}`
    );
  }

  // Create movie
  createMovie(formData: FormData): Observable<unknown> {
    return this.#http.post<unknown>(
      this.#moviesUrl,
      formData
    );
  }

  // Update movie
  updateMovie(
    movieId: number,
    formData: FormData
  ): Observable<unknown> {
    return this.#http.put<unknown>(
      `${this.#moviesUrl}/${movieId}`,
      formData
    );
  }

}
