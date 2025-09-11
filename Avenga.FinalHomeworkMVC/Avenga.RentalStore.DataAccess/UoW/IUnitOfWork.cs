using Avenga.RentalStore.DataAccess.Repository;

namespace Avenga.RentalStore.DataAccess.UoW
{
    public interface IUnitOfWork
    {
        IManagerRepository Manager { get; }
        IUserRepository User { get; }
        IRentalRepository Rental { get; }
        IMovieRepository Movie { get; }
        void Save();
    }
}
