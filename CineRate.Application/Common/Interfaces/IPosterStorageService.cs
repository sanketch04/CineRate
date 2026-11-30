
namespace CineRate.Application.Common.Interfaces
{
    public interface IPosterStorageService
    {
        #region Save Poster

        Task<string> SavePosterAsync(Stream posterStream, string fileExtension,
            CancellationToken cancellationToken);

        Task DeletePosterAsync(string posterUrl, CancellationToken cancellationToken);

        #endregion
    }
}
