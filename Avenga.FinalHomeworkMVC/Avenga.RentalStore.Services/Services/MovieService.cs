using Avenga.RentalStore.DataAccess.Repository;
using Avenga.RentalStore.Domain;
using Avenga.RentalStore.Services.Dtos;
using Avenga.RentalStore.Services.Enums;
using Avenga.RentalStore.Services.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.Services.Services
{
    public class MovieService : IMovieService
    {

        private readonly IRepository<Movie> _movieRepository;

        public MovieService(IRepository<Movie> movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public Movie GetById(int id)
        {
            return _movieRepository.GetById(id);

        }

        public IEnumerable<MoviesDto> GetMovies()
        {
            
            var movieDto = new List<MoviesDto>();
            IEnumerable<Movie> movies = _movieRepository.GetAll();
            if (movies != null && movies.ToList().Count > 0)
            {
                foreach (var movie in movies)
                {
                    movieDto.Add(new MoviesDto
                    {
                        Id = movie.Id,
                        Title = movie.Title,
                        Genre = movie.Genre,
                        IsAvailable = movie.IsAvailable,
                        ImagePath = movie.ImagePath
                    });
                }
                return movieDto;
            }
            return movieDto;
        }

        public MovieDetailsDto ShowMovieDets(int id)
        {
            var movie = _movieRepository.GetById(id);

            if (movie != null)
            {
                var movieDetailed = new MovieDetailsDto 
                {
                    Id = movie.Id,
                    Title = movie.Title,
                    Genre = movie.Genre,
                    Length = movie.Length,
                    AgeRestriction = movie.AgeRestriction,
                    Quantity = movie.Quantity,
                    ReleaseDate = movie.ReleaseDate,
                    Language = movie.Language,
                    ImagePath = movie.ImagePath
                };
                return movieDetailed;
            }
            throw new KeyNotFoundException($"Movie with id {id} not found."); ;

        }

    }
}
