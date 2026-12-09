export interface Movie {
  id: number;
  title: string;
  directorName: string;
  releaseYear: number;
  genre: string;
  description: string;
  createdAtUtc: string;
  updatedAtUtc: string | null;
  posterUrl: string | null;
  tmdbMovieId: number | null;
}