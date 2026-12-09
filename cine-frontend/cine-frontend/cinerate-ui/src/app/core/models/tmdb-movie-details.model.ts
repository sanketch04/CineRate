
export interface TmdbMovieReview {
  id: string;
  author: string;
  content: string;
  created_at: string;
  url: string;

  author_details: {
    name: string;
    username: string;
    avatar_path: string | null;
    rating: number | null;
  };
}

export interface CineRateMovieReview {
  id: number;
  userId: number;
  userName: string;
  rating: number;
  comment: string;
  createdAtUtc: string;
}

export interface TmdbMovieDetails {
  // CineRate and TMDB IDs
  cineRateMovieId: number;
  tmdbMovieId: number;

  // Movie information
  title: string;
  overview: string | null;
  releaseDate: string | null;
  runtime: number | null;
  posterPath: string | null;
  backdropPath: string | null;
  voteAverage: number;
  voteCount: number;
  popularity: number;
  genres: string[];

  // TMDB reviews
  reviews: TmdbMovieReview[];
  reviewPage: number;
  totalReviewPages: number;
  totalReviews: number;

  // CineRate reviews
  cineRateReviews: CineRateMovieReview[];
  cineRateReviewCount: number;
  cineRateAverageRating: number;
}
