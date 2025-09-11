using Avenga.RentalStore.Services.Services.Interfaces;

namespace Avenga.RentalStore.Services.ServiceUoW
{
    public class ServiceUnitOfWork : IServiceUnitOfWork
    {
        public IMovieService Movies { get; }
        public IRentalService Rentals { get; }
        public IUserService Users { get; }
        public IManagerService Managers { get; }

        public ServiceUnitOfWork(
            IMovieService movieService,
            IRentalService rentalService,
            IUserService userService,
            IManagerService managerService)
        {
            Movies = movieService;
            Rentals = rentalService;
            Users = userService;
            Managers = managerService;
        }
    }
}
