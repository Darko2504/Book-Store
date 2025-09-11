using Avenga.RentalStore.Services.Dtos;
using Avenga.RentalStore.Services.ServiceUoW;
using Avenga.RentalStore.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace Avenga.RentalStore.Controllers
{
    public class ManagerController : Controller
    {
        private readonly IServiceUnitOfWork _services;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ManagerController(IServiceUnitOfWork services, IWebHostEnvironment webHostEnvironment)
        {
            _services = services;
            _webHostEnvironment = webHostEnvironment;
        }

        // -------------------- LOGIN --------------------
        [HttpGet]
        public IActionResult ManagerLogIn()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ManagerLogIn(string password)
        {
            var manager = _services.Managers.GetManagerByPassword(password);
            if (manager == null)
            {
                ViewBag.Error = "Invalid password.";
                return View();
            }

            // redirect with managerId in query string
            return RedirectToAction("Index", "Movie", new { managerId = manager.Id });
        }

        // -------------------- LOGOUT --------------------
        [HttpPost]
        public IActionResult Logout()
        {
            // just redirect back with managerId = 0
            return RedirectToAction("Index", "Movie", new { managerId = 0, userId = 0 });
        }

        // -------------------- CREATE --------------------
        [HttpGet]
        public IActionResult Create(int managerId)
        {
            if (managerId <= 0) return RedirectToAction("ManagerLogIn");

            ViewBag.ManagerId = managerId;
            return View();
        }

        [HttpPost]
        public IActionResult Create(UpsertDto dto, IFormFile imageFile, int managerId)
        {
            if (managerId <= 0) return RedirectToAction("ManagerLogIn");

            // Handle image upload
            if (imageFile != null)
            {
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                string fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                string moviePath = Path.Combine(wwwRootPath, "images", "movies");

                if (!Directory.Exists(moviePath))
                    Directory.CreateDirectory(moviePath);

                using var fileStream = new FileStream(Path.Combine(moviePath, fileName), FileMode.Create);
                imageFile.CopyTo(fileStream);

                dto.ImagePath = "/images/movies/" + fileName;
            }

            dto.IsAvailable = dto.Quantity > 0;

            _services.Managers.Create(dto);

            return RedirectToAction("Index", "Movie", new { managerId });
        }

        // -------------------- UPDATE --------------------
        [HttpGet]
        public IActionResult Update(int id, int managerId)
        {
            if (managerId <= 0) return RedirectToAction("ManagerLogIn");

            var movie = _services.Movies.GetById(id);
            if (movie == null) return NotFound();

            var dto = movie.ToUpsertDto();
            ViewBag.ManagerId = managerId;

            return View("UpdateMovie", dto);
        }

        [HttpPost]
        public IActionResult UpdateMovie(UpsertDto dto, int managerId)
        {
            if (managerId <= 0) return RedirectToAction("ManagerLogIn");

            var existingMovie = _services.Movies.GetById(dto.Id);
            if (existingMovie != null)
                dto.ImagePath = existingMovie.ImagePath;

            dto.IsAvailable = dto.Quantity > 0;

            _services.Managers.Update(dto);

            TempData["Success"] = "Movie updated successfully.";
            return RedirectToAction("Index", "Movie", new { managerId });
        }

        // -------------------- DELETE --------------------
        [HttpGet]
        public IActionResult DeleteMovie(int id, int managerId)
        {
            if (managerId <= 0) return RedirectToAction("ManagerLogIn");

            var movie = _services.Movies.GetById(id);
            if (movie == null) return NotFound();

            var dto = movie.ToDeleteDto();
            ViewBag.ManagerId = managerId;
            ViewBag.MovieId = id;   // ✅ Pass the movie id to the view

            return View(dto);
        }

        [HttpPost]
        public IActionResult DeleteMovieConfirmed(int id, int managerId)
        {
            if (managerId <= 0) return RedirectToAction("ManagerLogIn");

            _services.Managers.Delete(id);
            TempData["Success"] = "Movie deleted successfully.";
            return RedirectToAction("Index", "Movie", new { managerId });
        }
    }
}
