using Avenga.RentalStore.Services.Enums;

namespace Avenga.RentalStore.Services.Dtos
{
    public class MoviesDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public Genre Genre { get; set; }
        public bool IsAvailable { get; set; }
        public string? ImagePath { get; set; }
    }
}
