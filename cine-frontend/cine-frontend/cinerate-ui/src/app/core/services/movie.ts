import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Movie } from '../models/movie.model';
import { API_CONSTANTS } from '../constants/api.constants';

@Injectable({
  providedIn: 'root'
})
export class MovieService {

  private http = inject(HttpClient);

getAllMovies(): Observable<Movie[]> {
  return this.http.get<Movie[]>(
    `${API_CONSTANTS.BASE_URL}${API_CONSTANTS.MOVIES}`
  );
  
}

getMovieById(movieId: number): Observable<Movie> {
  return this.http.get<Movie>(
    `${API_CONSTANTS.BASE_URL}${API_CONSTANTS.MOVIES}/${movieId}`
  );
}
}