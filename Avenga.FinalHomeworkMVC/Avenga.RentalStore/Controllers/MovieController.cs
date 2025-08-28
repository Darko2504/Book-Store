using Avenga.RentalStore.DataAccess.Data;
using Avenga.RentalStore.DataAccess.Repository;
using Avenga.RentalStore.Domain;
using Avenga.RentalStore.Services.Dtos;
using Avenga.RentalStore.Services.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Avenga.RentalStore.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IRentalService _rentalService;
        private readonly IUserService _userService;
        private readonly IManagerService _managerService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public MovieController(IMovieService movieService, IRentalService rentalService, IUserService userService, IManagerService managerService, IWebHostEnvironment webHostEnvironment)
        {
            _movieService = movieService;
            _rentalService = rentalService;
            _userService = userService;
            _managerService = managerService;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index(int userId, int managerId)
        {
            List<MoviesDto> movies = _movieService.GetMovies().ToList();
            ViewBag.UserId = userId;
            ViewBag.ManagerId = managerId;
            return View(movies);
        }

        [HttpGet]
        public IActionResult ManagerLogIn()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ManagerLogIn(string password)
        {
            var manager = _managerService.GetManagerByPassword(password);
            if (manager == null)
            {
                ViewBag.Error = "Invalid password.";
                return View();
            }
            return RedirectToAction("Index", new { managerId = manager.Id});
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string cardNumber)
        {
            var user = _userService.GetUserByCardNumber(cardNumber);
            if (user == null)
            {
                ViewBag.Error = "Invalid card number.";
                return View();
            }
            return RedirectToAction("Index", new { userId = user.Id});
        }

        [HttpPost]
        public IActionResult Logout()
        {
            return RedirectToAction("Index", new { userId = 0 , managerId = 0 });
        }
        [HttpGet]
        public IActionResult Create(int managerId)
        {
            ViewBag.ManagerId = managerId;
            return View();
        }

        [HttpPost]
        public IActionResult Create(UpsertDto dto, IFormFile ImageFile, int managerId)
        {
            string wwwRootPath = _webHostEnvironment.WebRootPath;
            if (ImageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                string moviePath = Path.Combine(wwwRootPath, "images", "movies");
                if (!Directory.Exists(moviePath))
                {
                    Directory.CreateDirectory(moviePath);
                }
                using (var fileStream = new FileStream(Path.Combine(moviePath, fileName), FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }
                dto.ImagePath = "/images/movies/" + fileName;
            }
            dto.IsAvailable = dto.Quantity > 0;
            _managerService.Create(dto);
            return RedirectToAction("Index", new { managerId });
        }

        [HttpGet]
        public IActionResult Update(int id, int managerId)
        {
            var movie = _movieService.GetById(id);
            if (movie == null)
            {
                return NotFound();
            }
            var dto = new UpsertDto
            {
                Id = movie.Id,
                Title = movie.Title,
                ReleaseDate = movie.ReleaseDate,
                AgeRestriction = movie.AgeRestriction,
                IsAvailable = movie.IsAvailable,
                Genre = movie.Genre,
                Language = movie.Language,
                Length = movie.Length,
                Quantity = movie.Quantity,
                ImagePath = movie.ImagePath
            };
            ViewBag.MovieId = id;
            return View("UpdateMovie", dto);
        }

        [HttpPost]
        public IActionResult UpdateMovie(UpsertDto dto, int managerId)
        {
            var existingMovie = _movieService.GetById(dto.Id);
            if (existingMovie != null)
            {
                dto.ImagePath = existingMovie.ImagePath;
            }
            dto.IsAvailable = dto.Quantity > 0;
            _managerService.Update(dto);
            TempData["Success"] = "Movie updated successfully.";
            return RedirectToAction("Index", new { managerId });
        }

        [HttpGet]
        public IActionResult DeleteMovie(int id, int managerId)
        {
            var movie = _movieService.GetById(id);
            if (movie == null)
            {
                return NotFound();
            }
            var dto = new DeleteMovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Genre = movie.Genre,
                Quantity = movie.Quantity
            };
            ViewBag.MovieId = id;
            return View(dto);
        }

        [HttpPost]
        public IActionResult DeleteMovieConfirmed(int id, int managerId)
        {
            _managerService.Delete(id);
            TempData["Success"] = "Movie deleted successfully.";
            return RedirectToAction("Index", new { managerId });
        }

        public IActionResult Details(int id, int userId, int managerId) 
        {
            MovieDetailsDto movieDets = _movieService.ShowMovieDets(id);
            ViewBag.UserId = userId;
            ViewBag.ManagerId = managerId;
            return View(movieDets);
        }

        [HttpPost]
        public IActionResult Rent(int movieId, int userId)
        {
            var success = _rentalService.RentMovie(movieId, userId);
            if (!success)
            {
                TempData["Error"] = "Movie is not available for rent.";
            }
            return RedirectToAction("Details", new { id = movieId, userId });
        }

        public IActionResult Return(int userId)
        {
            var rentals = _rentalService.GetActiveRentalsByUser(userId);
            ViewBag.UserId = userId;
            return View(rentals);
        }

        [HttpPost]
        public IActionResult ReturnMovie(int rentalId, int userId)
        {
            _rentalService.ReturnRental(rentalId, userId);
            return RedirectToAction("Return", new { userId });
        }
    }
}

