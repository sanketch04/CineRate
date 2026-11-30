using System.Collections.Generic;

namespace CineRate.Application.Common.DTOs.Tmdb
{
    public class TmdbMovieSearchResultDto
    {
        #region Properties

        public List<TmdbMovieSearchResponseDto> Results { get; set; }
            = new List<TmdbMovieSearchResponseDto>();

        #endregion
    }
}