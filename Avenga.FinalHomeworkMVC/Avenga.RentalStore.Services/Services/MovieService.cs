using Avenga.RentalStore.DataAccess.UoW;
using Avenga.RentalStore.Domain;
using Avenga.RentalStore.Services.Dtos;
using Avenga.RentalStore.Services.Services.Interfaces;
using Avenga.RentalStore.Mappers;


namespace Avenga.RentalStore.Services.Services
{
    public class MovieService : IMovieService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MovieService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Movie GetById(int id)
        {
            return _unitOfWork.Movie.GetById(id);
        }

        public IEnumerable<MoviesDto> GetMovies()
        {
            // Use the mapper instead of manual mapping
            var movies = _unitOfWork.Movie.GetAll();
            return movies?.Select(m => m.ToMoviesDto()).ToList() ?? new List<MoviesDto>();
        }

        public MovieDetailsDto ShowMovieDets(int id)
        {
            var movie = _unitOfWork.Movie.GetById(id);
            if (movie == null)
                throw new KeyNotFoundException($"Movie with id {id} not found.");

            return movie.ToDetailsDto(); // <-- MovieMapper
        }
    }
}
