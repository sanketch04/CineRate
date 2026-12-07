using MediatR;

namespace CineRate.Application.Movies.Commands.DeleteMovieReview
{
    public class DeleteMovieReviewCommand : IRequest<bool>
    {
        #region Properties

        public int ReviewId { get; set; }

        public int UserId { get; set; }

        #endregion
    }
}