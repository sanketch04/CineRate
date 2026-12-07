using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Linq;

namespace CineRate.API.Helpers
{
    public static class PosterUploadHelper
    {
        #region Constants

        private static readonly string[] AllowedExtensions =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        #endregion

        #region Prepare Poster

        public static PosterUploadResult Prepare(IFormFile? poster)
        {
            // Step 1: No poster uploaded.
            if (poster == null || poster.Length == 0)
            {
                return new PosterUploadResult(
                    null,
                    null,
                    null);
            }

            // Step 2: Get file extension.
            var extension = Path.GetExtension(
                poster.FileName).ToLowerInvariant();

            // Step 3: Validate extension.
            if (!AllowedExtensions.Contains(extension))
            {
                return new PosterUploadResult(
                    null,
                    null,
                    "Only JPG, JPEG, PNG, and WEBP posters are allowed.");
            }

            // Step 4: Open stream.
            var posterStream = poster.OpenReadStream();

            return new PosterUploadResult(
                posterStream,
                extension,
                null);
        }

        #endregion
    }
}