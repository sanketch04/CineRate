
using System.Text.Json.Serialization;

namespace CineRate.Application.Common.DTOs.Tmdb
{
    public class TmdbGenreDto
    {
        #region Properties

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        #endregion
    }
}
