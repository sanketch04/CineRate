import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  CreateMovieReviewRequest,
  MovieReviewsResponse
} from '../models/movie-review.model';

import { API_CONSTANTS } from '../../core/constants/api.constants';

@Injectable({
  providedIn: 'root'
})
export class ReviewService {

  private http = inject(HttpClient);

  // Get reviews for a particular movie
  getMovieReviews(
    movieId: number,
    page: number,
    pageSize: number
  ): Observable<MovieReviewsResponse> {

    const params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    return this.http.get<MovieReviewsResponse>(
      `${API_CONSTANTS.BASE_URL}/api/movies/${movieId}/reviews`,
      { params }
    );
  }

  // Submit a new review
  createMovieReview(
    movieId: number,
    request: CreateMovieReviewRequest
  ): Observable<void> {

    return this.http.post<void>(
      `${API_CONSTANTS.BASE_URL}/api/movies/${movieId}/reviews`,
      request
    );
  }
}