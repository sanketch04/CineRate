import { Component, Input, OnInit } from '@angular/core';
import { Movie } from '../../../core/models/movie.model';
import { getPosterUrl } from '../../../core/utils/image-url.util';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-movie-card',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './movie-card.html',
  styleUrl: './movie-card.scss',
})
export class MovieCard {
  
  @Input({ required: true }) movie!: Movie;

  get posterImageUrl(): string {
    return getPosterUrl(this.movie.posterUrl);
  }
}