using CineRate.Application.Common.DTOs;
using MediatR;

namespace CineRate.Application.Movies.Queries.GetById
{
    public class GetMovieByIdQuery:IRequest<MovieResponseDto?>
    {
        public GetMovieByIdQuery(int id)
        {
            Id = id;
        }
        #region Properties

        public int Id { get; set; }

        #endregion

    }
}
