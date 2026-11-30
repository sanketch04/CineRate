
using CineRate.Application.Common.DTOs.Tmdb;

namespace CineRate.Application.Common.Interfaces
{
    public interface ITmdbMovieService
    {
        #region Search Movies

        Task<List<TmdbMovieSearchResponseDto>> SearchMoviesAsync(
            string title,
            int? year = null,
            CancellationToken cancellationToken = default);

        #endregion

        #region Get Movie Details

        Task<TmdbMovieDetailsDto> GetMovieDetailsAsync(
            int tmdbMovieId,
            CancellationToken cancellationToken = default);

        #endregion

        #region Get Movie Reviews

        Task<TmdbMovieReviewsResultDto> GetMovieReviewsAsync(
            int tmdbMovieId,
            int page = 1,
            CancellationToken cancellationToken = default);

        #endregion
    }
}
