
using MediatR;

namespace CineRate.Application.Movies.Commands.DeleteMovie
{
    public class DeleteCommand:IRequest<int>
    {
        #region Properties

        public int Id { get; set; }= 0;

        #endregion
    }
}
