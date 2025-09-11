using Avenga.RentalStore.DataAccess.Data;
using Avenga.RentalStore.DataAccess.Repository;
using Microsoft.Identity.Client;

namespace Avenga.RentalStore.DataAccess.UoW
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDbContext _db;

        public IManagerRepository Manager { get; private set; }
        public IUserRepository User { get; private set; }
        public IRentalRepository Rental { get; private set; }
        public IMovieRepository Movie { get; private set; }

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Manager = new ManagerRepository(_db);
            User = new UserRepository(_db);
            Rental = new RentalRepository(_db);
            Movie = new MovieRepository(_db);
        }

        public void Save()
        {

            _db.SaveChanges();
        }
    }
}
