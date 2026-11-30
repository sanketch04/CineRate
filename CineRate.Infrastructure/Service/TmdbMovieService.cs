
using System.Net.Http.Headers;
using System.Text.Json;

using CineRate.Application.Common.DTOs.Tmdb;
using CineRate.Application.Common.Interfaces;
using CineRate.Infrastructure.Configuration;

using Microsoft.Extensions.Options;

namespace CineRate.Infrastructure.Services
{
    public class TmdbMovieService : ITmdbMovieService
    {
        #region Fields

        private readonly HttpClient _httpClient;

        #endregion

        #region Ctor

        public TmdbMovieService(
            HttpClient httpClient,
            IOptions<TmdbOptions> tmdbOptions)
        {
            _httpClient = httpClient;

            var options = tmdbOptions.Value;

            if (string.IsNullOrWhiteSpace(options.ReadAccessToken))
            {
                throw new InvalidOperationException(
                    "TMDB ReadAccessToken is missing. " +
                    "Configure it using User Secrets.");
            }

            _httpClient.BaseAddress =
                new Uri(options.BaseUrl);

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    options.ReadAccessToken);

            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue(
                    "application/json"));
        }

        #endregion

        #region Search Movies

        public async Task<List<TmdbMovieSearchResponseDto>> SearchMoviesAsync(
            string title,
            int? year = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return new List<TmdbMovieSearchResponseDto>();
            }

            string encodedTitle =
                Uri.EscapeDataString(title.Trim());

            string requestUrl =
                $"search/movie?query={encodedTitle}" +
                "&include_adult=false&language=en-US";

            if (year.HasValue)
            {
                requestUrl += $"&year={year.Value}";
            }

            using HttpResponseMessage response =
                await _httpClient.GetAsync(
                    requestUrl,
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                string errorResponse =
                    await response.Content.ReadAsStringAsync(
                        cancellationToken);

                throw new HttpRequestException(
                    $"TMDB request failed. " +
                    $"Status: {(int)response.StatusCode}. " +
                    $"Details: {errorResponse}");
            }

            await using Stream stream =
                await response.Content.ReadAsStreamAsync(
                    cancellationToken);

            var result =
                await JsonSerializer.DeserializeAsync
                    <TmdbMovieSearchResultDto>(
                    stream,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    },
                    cancellationToken);

            return result?.Results
                ?? new List<TmdbMovieSearchResponseDto>();
        }
        public async Task<TmdbMovieDetailsDto> GetMovieDetailsAsync(
                    int tmdbMovieId,
                    CancellationToken cancellationToken = default)
        {
            if (tmdbMovieId <= 0)
            {
                throw new ArgumentException(
                    "TMDB movie ID must be greater than zero.",
                    nameof(tmdbMovieId));
            }

            string requestUrl =
                $"movie/{tmdbMovieId}?language=en-US";

            using HttpResponseMessage response =
                await _httpClient.GetAsync(
                    requestUrl,
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                string errorResponse =
                    await response.Content.ReadAsStringAsync(
                        cancellationToken);

                throw new HttpRequestException(
                    $"TMDB movie details request failed. " +
                    $"Status: {(int)response.StatusCode}. " +
                    $"Details: {errorResponse}");
            }

            await using Stream stream =
                await response.Content.ReadAsStreamAsync(
                    cancellationToken);

            var result =
                await JsonSerializer.DeserializeAsync
                    <TmdbMovieDetailsDto>(
                    stream,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    },
                    cancellationToken);

            if (result == null)
            {
                throw new InvalidOperationException(
                    "TMDB returned an empty movie details response.");
            }

            return result;
        }

        #endregion

        #region Get Movie Reviews

        public async Task<TmdbMovieReviewsResultDto> GetMovieReviewsAsync(
            int tmdbMovieId,
            int page = 1,
            CancellationToken cancellationToken = default)
        {
            if (tmdbMovieId <= 0)
            {
                throw new ArgumentException(
                    "TMDB movie ID must be greater than zero.",
                    nameof(tmdbMovieId));
            }

            if (page <= 0)
            {
                throw new ArgumentException(
                    "Review page must be greater than zero.",
                    nameof(page));
            }

            string requestUrl =
                $"movie/{tmdbMovieId}/reviews" +
                $"?language=en-US&page={page}";

            using HttpResponseMessage response =
                await _httpClient.GetAsync(
                    requestUrl,
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                string errorResponse =
                    await response.Content.ReadAsStringAsync(
                        cancellationToken);

                throw new HttpRequestException(
                    $"TMDB movie reviews request failed. " +
                    $"Status: {(int)response.StatusCode}. " +
                    $"Details: {errorResponse}");
            }

            await using Stream stream =
                await response.Content.ReadAsStreamAsync(
                    cancellationToken);

            var result =
                await JsonSerializer.DeserializeAsync
                    <TmdbMovieReviewsResultDto>(
                    stream,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    },
                    cancellationToken);

            if (result == null)
            {
                throw new InvalidOperationException(
                    "TMDB returned an empty movie reviews response.");
            }

            return result;
        }

        #endregion

    }
}
