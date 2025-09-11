using Avenga.RentalStore.Domain;

namespace Avenga.RentalStore.DataAccess.Repository
{
    public interface IMovieRepository : IRepository<Movie>
    {
        void Update(Movie entity);

    }
}
