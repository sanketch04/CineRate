
using CineRate.Application.Common.DTOs.Tmdb;
using MediatR;

namespace CineRate.Application.Movies.Queries.GetTmdbMovieDetails
{
    public class GetTmdbMovieDetailsQuery
        : IRequest<TmdbMovieDetailsResponseDto?>
    {
        #region Ctor

        public GetTmdbMovieDetailsQuery(
            int cineRateMovieId,
            int reviewPage = 1)
        {
            CineRateMovieId = cineRateMovieId;
            ReviewPage = reviewPage;
        }

        #endregion

        #region Properties

        public int CineRateMovieId { get; set; }

        public int ReviewPage { get; set; }

        #endregion
    }
}
