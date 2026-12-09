
import {
  Component,
  Input,
  OnInit,
  inject
} from '@angular/core';

import {
  AsyncPipe,
  DatePipe,
} from '@angular/common';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { Store } from '@ngrx/store';

import { MovieReview } from '../../../../core/models/movie-review.model';
import { TmdbMovieReview } from '../../../../core/models/tmdb-movie-details.model';

import { ReviewState } from '../../../movies/data-access/review.state';
import { ReviewActions } from '../../../movies/data-access/actions/review.actions';

import {
  selectMovieReviews,
  selectAverageRating,
  selectTotalReviews,
  selectReviewsLoading,
  selectReviewSubmitting,
  selectReviewError,
  selectReviewSubmitError
} from '../../../movies/data-access/selectors/review.selectors';

interface UnifiedReview {
  id: string;
  author: string;
  rating: number | null;
  comment: string;
  createdAt: string;
}

@Component({
  selector: 'app-review-list',
  standalone: true,
  imports: [AsyncPipe, DatePipe, ReactiveFormsModule],
  templateUrl: './review-list.html',
  styleUrl: './review-list.scss',
})
export class ReviewList implements OnInit {
  // Component Inputs
  @Input({ required: true }) movieId!: number;

  @Input() tmdbReviews: TmdbMovieReview[] = [];

  @Input() tmdbVoteAverage = 0;

  @Input() tmdbVoteCount = 0;

  @Input() tmdbReviewCount = 0;

  // Dependency Injection
  private store = inject(Store<{ reviews: ReviewState }>);
  private fb = inject(FormBuilder);

  // NgRx Selectors
  reviews$ = this.store.select(selectMovieReviews);
  averageRating$ = this.store.select(selectAverageRating);
  totalReviews$ = this.store.select(selectTotalReviews);

  loading$ = this.store.select(selectReviewsLoading);
  submitting$ = this.store.select(selectReviewSubmitting);

  error$ = this.store.select(selectReviewError);
  submitError$ = this.store.select(selectReviewSubmitError);

  // Pagination
  currentPage = 1;
  pageSize = 10;

  // Expanded Reviews
  expandedReviewIds = new Set<string>();

  // Review Form
  reviewForm = this.fb.nonNullable.group({
    rating: [5, [Validators.required, Validators.min(1), Validators.max(5)]],
    comment: ['', [Validators.required, Validators.minLength(5)]],
  });

  // Component Initialization
  ngOnInit(): void {
    this.loadReviews();
  }

  // Load CineRate Reviews
  loadReviews(): void {
    this.store.dispatch(
      ReviewActions.loadMovieReviews({
        movieId: this.movieId,
        page: this.currentPage,
        pageSize: this.pageSize,
      }),
    );
  }

  // Combine CineRate and TMDB Reviews
  getCombinedReviews(
    cineRateReviews: MovieReview[],
    importedReviews: TmdbMovieReview[],
  ): UnifiedReview[] {
    const ownReviews: UnifiedReview[] = cineRateReviews.map((review) => ({
      id: `cinerate-${review.id}`,
      author: review.user?.displayName || 'CineRate User',
      rating: review.rating,
      comment: review.comment,
      createdAt: review.createdAtUtc,
    }));

    const additionalReviews: UnifiedReview[] = importedReviews.map((review) => ({
      id: `review-${review.id}`,
      author: review.author || 'CineRate User',
      rating:
        review.author_details?.rating != null
          ? Math.round((review.author_details.rating / 2) * 10) / 10
          : null,
      comment: review.content,
      createdAt: review.created_at,
    }));

    return [...ownReviews, ...additionalReviews].sort(
      (a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime(),
    );
  }

  // Calculate Combined Average Rating
  getCombinedAverageRating(cineRateAverage: number, cineRateCount: number): number {
    const tmdbAverage = this.tmdbVoteAverage / 2;
    const tmdbCount = this.tmdbVoteCount;

    const totalRatings = tmdbCount + cineRateCount;

    if (totalRatings === 0) {
      return 0;
    }

    const combinedTotal = tmdbAverage * tmdbCount + cineRateAverage * cineRateCount;

    return Math.round((combinedTotal / totalRatings) * 100) / 100;
  }

  // Calculate Rating Percentage
  getCombinedRatingPercentage(cineRateAverage: number, cineRateCount: number): number {
    const percentage = (this.getCombinedAverageRating(cineRateAverage, cineRateCount) / 5) * 100;

    return Math.min(100, Math.max(0, percentage));
  }

  // Get Total Ratings Count
  getCombinedRatingCount(cineRateCount: number): number {
    return this.tmdbVoteCount + cineRateCount;
  }

  // Get Total Written Reviews Count
  getCombinedReviewCount(cineRateCount: number): number {
    return this.tmdbReviewCount + cineRateCount;
  }

  // Expand or Collapse Review
  toggleReview(reviewId: string): void {
    if (this.expandedReviewIds.has(reviewId)) {
      this.expandedReviewIds.delete(reviewId);
    } else {
      this.expandedReviewIds.add(reviewId);
    }
  }

  isReviewExpanded(reviewId: string): boolean {
    return this.expandedReviewIds.has(reviewId);
  }

  // Submit CineRate Review
  submitReview(): void {
    if (this.reviewForm.invalid) {
      this.reviewForm.markAllAsTouched();
      return;
    }

    this.store.dispatch(
      ReviewActions.createMovieReview({
        movieId: this.movieId,
        request: this.reviewForm.getRawValue(),
        page: this.currentPage,
        pageSize: this.pageSize,
      }),
    );
  }

  // Next Page
  nextPage(): void {
    this.currentPage++;
    this.expandedReviewIds.clear();
    this.loadReviews();
  }

  // Previous Page
  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
      this.expandedReviewIds.clear();
      this.loadReviews();
    }
  }
}
