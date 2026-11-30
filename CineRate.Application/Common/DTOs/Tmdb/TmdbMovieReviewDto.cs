
using System.Text.Json.Serialization;

namespace CineRate.Application.Common.DTOs.Tmdb
{
    public class TmdbMovieReviewDto
    {
        #region Properties

        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("author")]
        public string Author { get; set; } = string.Empty;

        [JsonPropertyName("author_details")]
        public TmdbReviewAuthorDetailsDto AuthorDetails { get; set; }
            = new TmdbReviewAuthorDetailsDto();

        [JsonPropertyName("content")]
        public string Content { get; set; } = string.Empty;

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        #endregion
    }
}
