using Avenga.RentalStore.Domain;
using Avenga.RentalStore.Services.Dtos;

namespace Avenga.RentalStore.Mappers
{
    public static class MovieMapper
    {
        public static MoviesDto ToMoviesDto(this Movie movie)
        {
            if (movie == null) return null;

            return new MoviesDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Genre = movie.Genre,
                IsAvailable = movie.IsAvailable,
                ImagePath = movie.ImagePath
            };
        }

        public static MovieDetailsDto ToDetailsDto(this Movie movie)
        {
            if (movie == null) return null;

            return new MovieDetailsDto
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
        }

        public static DeleteMovieDto ToDeleteDto(this Movie movie)
        {
            if (movie == null) return null;

            return new DeleteMovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Genre = movie.Genre,
                Quantity = movie.Quantity
            };
        }

        // UpsertDto -> Movie Entity
        public static Movie ToEntity(this UpsertDto dto)
        {
            if (dto == null) return null;

            return new Movie
            {
                Id = dto.Id,
                Title = dto.Title,
                Genre = dto.Genre,
                Length = dto.Length,
                AgeRestriction = dto.AgeRestriction,
                Quantity = dto.Quantity,
                ReleaseDate = dto.ReleaseDate,
                Language = dto.Language,
                IsAvailable = dto.IsAvailable,
                ImagePath = dto.ImagePath
            };
        }

        // Movie Entity -> UpsertDto
        public static UpsertDto ToUpsertDto(this Movie movie)
        {
            if (movie == null) return null;

            return new UpsertDto
            {
                Id = movie.Id,
                Title = movie.Title,
                ReleaseDate = movie.ReleaseDate,
                Genre = movie.Genre,
                Language = movie.Language,
                Length = movie.Length,
                AgeRestriction = movie.AgeRestriction,
                Quantity = movie.Quantity,
                IsAvailable = movie.IsAvailable,
                ImagePath = movie.ImagePath
            };
        }
    }
}
