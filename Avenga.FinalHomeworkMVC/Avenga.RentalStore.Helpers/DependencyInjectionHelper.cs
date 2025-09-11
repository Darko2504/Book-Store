using Avenga.RentalStore.DataAccess.Data;
using Avenga.RentalStore.DataAccess.Repository;
using Avenga.RentalStore.DataAccess.UoW;
using Avenga.RentalStore.Services.Services;
using Avenga.RentalStore.Services.Services.Interfaces;
using Avenga.RentalStore.Services.ServiceUoW;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Avenga.RentalStore.Helpers
{
    public class DependencyInjectionHelper
    {
        public static void InjectDbContext(IServiceCollection service)
        {
            service.AddDbContext<ApplicationDbContext>(x => x.UseSqlServer("Server=DARKOTUF\\SQLEXPRESS;Database=NotesAppNew;Trusted_Connection=True;TrustServerCertificate=True;"));
        }

        public static void InjectRepositories(IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }

        public static void InjectServices(IServiceCollection services)
        {
            services.AddScoped<IMovieService, MovieService>();
            services.AddScoped<IRentalService, RentalService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IManagerService, ManagerService>();
            services.AddScoped<IServiceUnitOfWork, ServiceUnitOfWork>();
        }


    }
}
