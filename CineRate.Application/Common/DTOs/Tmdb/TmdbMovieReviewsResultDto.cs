
using System.Text.Json.Serialization;

namespace CineRate.Application.Common.DTOs.Tmdb
{
    public class TmdbMovieReviewsResultDto
    {
        #region Properties

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("page")]
        public int Page { get; set; }

        [JsonPropertyName("results")]
        public List<TmdbMovieReviewDto> Results { get; set; }
            = new List<TmdbMovieReviewDto>();

        [JsonPropertyName("total_pages")]
        public int TotalPages { get; set; }

        [JsonPropertyName("total_results")]
        public int TotalResults { get; set; }

        #endregion
    }
}
