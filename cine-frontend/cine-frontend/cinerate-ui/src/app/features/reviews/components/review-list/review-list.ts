
import {
  Component,
  Input,
  OnInit,
  inject
} from '@angular/core';

import { AsyncPipe, DatePipe } from '@angular/common';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { Store } from '@ngrx/store';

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

@Component({
  selector: 'app-review-list',
  standalone: true,
  imports: [
    AsyncPipe,
    DatePipe,
    ReactiveFormsModule
  ],
  templateUrl: './review-list.html',
  styleUrl: './review-list.scss'
})
export class ReviewList implements OnInit {

  @Input({ required: true }) movieId!: number;

  private store = inject(Store<{ reviews: ReviewState }>);
  private fb = inject(FormBuilder);

  reviews$ = this.store.select(selectMovieReviews);
  averageRating$ = this.store.select(selectAverageRating);
  totalReviews$ = this.store.select(selectTotalReviews);

  loading$ = this.store.select(selectReviewsLoading);
  submitting$ = this.store.select(selectReviewSubmitting);

  error$ = this.store.select(selectReviewError);
  submitError$ = this.store.select(selectReviewSubmitError);

  currentPage = 1;
  pageSize = 10;

  reviewForm = this.fb.nonNullable.group({
    rating: [5, [
      Validators.required,
      Validators.min(1),
      Validators.max(5)
    ]],
    comment: ['', [
      Validators.required,
      Validators.minLength(5)
    ]]
  });

  ngOnInit(): void {
    this.loadReviews();
  }

  loadReviews(): void {
    this.store.dispatch(
      ReviewActions.loadMovieReviews({
        movieId: this.movieId,
        page: this.currentPage,
        pageSize: this.pageSize
      })
    );
  }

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
        pageSize: this.pageSize
      })
    );
  }

  nextPage(): void {
    this.currentPage++;
    this.loadReviews();
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
      this.loadReviews();
    }
  }
}
