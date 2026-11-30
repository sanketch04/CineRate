
namespace CineRate.Infrastructure.Configuration
{
    public class TmdbOptions
    {
        #region Properties

        public const string SectionName = "Tmdb";

        public string BaseUrl { get; set; }
            = "https://api.themoviedb.org/3/";

        public string ReadAccessToken { get; set; }
            = string.Empty;

        #endregion
    }
}
