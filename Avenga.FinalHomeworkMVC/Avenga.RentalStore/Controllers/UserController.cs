using Avenga.RentalStore.Services.ServiceUoW;
using Microsoft.AspNetCore.Mvc;

namespace Avenga.RentalStore.Controllers
{
    public class UserController : Controller
    {
        private readonly IServiceUnitOfWork _services;

        public UserController(IServiceUnitOfWork services)
        {
            _services = services;
        }

       [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string cardNumber)
        {
            var user = _services.Users.GetUserByCardNumber(cardNumber);
            if (user == null)
            {
                ViewBag.Error = "Invalid card number.";
                return View();
            }
            return RedirectToAction("Index", "Movie", new { userId = user.Id});
        }

        [HttpPost]
        public IActionResult Logout()
        {
            return RedirectToAction("Index", "Movie",  new { userId = 0, managerId = 0 });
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
