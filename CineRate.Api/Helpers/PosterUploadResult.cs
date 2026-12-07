using System;
using System.IO;
using System.Threading.Tasks;

namespace CineRate.API.Helpers
{
    public class PosterUploadResult : IAsyncDisposable
    {
        #region Properties

        public Stream? PosterStream { get; }

        public string? PosterExtension { get; }

        public string? ErrorMessage { get; }

        public bool IsValid =>
            string.IsNullOrWhiteSpace(ErrorMessage);

        #endregion

        #region Ctor

        public PosterUploadResult(
            Stream? posterStream,
            string? posterExtension,
            string? errorMessage)
        {
            PosterStream = posterStream;
            PosterExtension = posterExtension;
            ErrorMessage = errorMessage;
        }

        #endregion

        #region Dispose

        public async ValueTask DisposeAsync()
        {
            if (PosterStream != null)
            {
                await PosterStream.DisposeAsync();
            }
        }

        #endregion
    }
}