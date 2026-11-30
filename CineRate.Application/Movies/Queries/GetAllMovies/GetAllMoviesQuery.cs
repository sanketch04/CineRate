using CineRate.Application.Common.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineRate.Application.Movies.Queries.GetAllMovies
{
    public class GetAllMoviesQuery:IRequest<List<MovieResponseDto>>
    {
    }
}
