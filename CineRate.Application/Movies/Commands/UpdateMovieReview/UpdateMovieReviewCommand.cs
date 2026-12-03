using MediatR;

namespace CineRate.Application.Movies.Commands.UpdateMovieReview
{
    public class UpdateMovieReviewCommand : IRequest<bool>
    {
        #region Properties

        public int ReviewId { get; set; }

        public int UserId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; } = string.Empty;

        #endregion
    }
}