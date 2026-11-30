
using CineRate.Application.Common.Interfaces;

namespace CineRate.Infrastructure.Repositories
{
    public class PosterStorageService : IPosterStorageService
    {
        #region Fields

        private readonly string _posterFolderPath;

        #endregion

        #region Ctor

        public PosterStorageService(string posterFolderPath)
        {
            _posterFolderPath = posterFolderPath;
        }

        #endregion

        #region Save Poster

        public async Task<string> SavePosterAsync(
            Stream posterStream,
            string fileExtension,
            CancellationToken cancellationToken)
        {
            Directory.CreateDirectory(_posterFolderPath);

            var fileName = $"{Guid.NewGuid()}{fileExtension}";

            var filePath = Path.Combine(_posterFolderPath,fileName);

            await using (var fileStream = new FileStream(
                filePath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                81920,
                true))
            {
                await posterStream.CopyToAsync(fileStream,cancellationToken);
            }

            return $"/uploads/posters/{fileName}";
        }

        #region Delete Poster

        public Task DeletePosterAsync(string posterUrl,CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(posterUrl))
            {
                return Task.CompletedTask;
            }

            var fileName = Path.GetFileName(posterUrl);

            if (string.IsNullOrWhiteSpace(fileName))
            {
                return Task.CompletedTask;
            }

            var filePath = Path.Combine(_posterFolderPath,fileName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            return Task.CompletedTask;
        }

        #endregion

        #endregion
    }
}
