
export interface CreateMovieReviewRequest {
  rating: number;
  comment: string;
}

export interface ReviewUser {
  id: number;
  displayName: string;
  profileImageUrl: string | null;
}

export interface MovieReview {
  id: number;
  movieId: number;
  rating: number;
  comment: string;
  createdAtUtc: string;
  updatedAtUtc: string | null;
  user: ReviewUser;
}

export interface MovieReviewsResponse {
  movieId: number;
  averageRating: number;
  totalReviews: number;
  page: number;
  pageSize: number;
  reviews: MovieReview[];
}