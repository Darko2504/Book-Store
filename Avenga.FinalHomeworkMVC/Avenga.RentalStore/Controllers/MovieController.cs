using Avenga.RentalStore.Services.ServiceUoW;
using Microsoft.AspNetCore.Mvc;

namespace Avenga.RentalStore.Controllers
{
    public class MovieController : Controller
    {
        private readonly IServiceUnitOfWork _services;

        public MovieController(IServiceUnitOfWork services)
        {
            _services = services;
        }

        public IActionResult Index(int userId, int managerId)
        {
            var movies = _services.Movies.GetMovies().ToList();
            ViewBag.UserId = userId;
            ViewBag.ManagerId = managerId;
            return View(movies);
        }

        public IActionResult Details(int id, int userId, int managerId)
        {
            var movieDets = _services.Movies.ShowMovieDets(id);
            ViewBag.UserId = userId;
            ViewBag.ManagerId = managerId;
            return View(movieDets);
        }
    }
}

