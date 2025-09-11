using Avenga.RentalStore.Services.ServiceUoW;
using Microsoft.AspNetCore.Mvc;

namespace Avenga.RentalStore.Controllers
{
    public class RentalController : Controller
    {
        private readonly IServiceUnitOfWork _services;

        public RentalController(IServiceUnitOfWork services)
        {
            _services = services;
        }

        [HttpPost]
        public IActionResult Rent(int movieId, int userId)
        {
            var success = _services.Rentals.RentMovie(movieId, userId);
            if (!success)
            {
                TempData["Error"] = "Movie is not available for rent.";
            }
            return RedirectToAction("Details", "Movie", new { id = movieId, userId });
        }

        public IActionResult Return(int userId)
        {
            var rentals = _services.Rentals.GetActiveRentalsByUser(userId);
            ViewBag.UserId = userId;
            return View(rentals);
        }

        [HttpPost]
        public IActionResult ReturnMovie(int rentalId, int userId)
        {
            _services.Rentals.ReturnRental(rentalId, userId);
            return RedirectToAction("Return", new { userId });
        }
    }
}
