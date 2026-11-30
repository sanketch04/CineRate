
using System.Text.Json.Serialization;

namespace CineRate.Application.Common.DTOs.Tmdb
{
    public class TmdbReviewAuthorDetailsDto
    {
        #region Properties

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("username")]
        public string? Username { get; set; }

        [JsonPropertyName("avatar_path")]
        public string? AvatarPath { get; set; }

        [JsonPropertyName("rating")]
        public double? Rating { get; set; }

        #endregion
    }
}
