using Avenga.RentalStore.Services.Services.Interfaces;

namespace Avenga.RentalStore.Services.ServiceUoW
{
    public interface IServiceUnitOfWork
    {
        IMovieService Movies { get; }
        IRentalService Rentals { get; }
        IUserService Users { get; }
        IManagerService Managers { get; }
    }
}
