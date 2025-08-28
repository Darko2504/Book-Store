using Avenga.RentalStore.Domain;
using Avenga.RentalStore.Services.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.Services.Services.Interfaces
{
    public interface IMovieService
    {
        IEnumerable<MoviesDto> GetMovies();
        MovieDetailsDto ShowMovieDets(int id);
        Movie GetById(int id);

    }
}
