using Avenga.RentalStore.DataAccess.Data;
using Avenga.RentalStore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.DataAccess.Repository
{
    public class RentalRepository : IRentalRepository
    {
        private readonly ApplicationDbContext _db;

        public RentalRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public bool ReturnRental(int rentalId, int userId)
        {
            var rental = _db.Rentals.FirstOrDefault(r => r.Id == rentalId && r.UserId == userId && r.ReturnedOn == DateTime.MinValue);
            if (rental == null) return false;
            rental.ReturnedOn = DateTime.Now;
            var movie = _db.Movies.FirstOrDefault(m => m.Id == rental.MovieId);
            if (movie != null)
            {
                movie.Quantity++;
                if (movie.Quantity > 0)
                {
                    movie.IsAvailable = true;
                }
            }
            _db.SaveChanges();

            return true;
        }

       
        public bool Rent(int movieId, int userId)
        {
            var movie = _db.Movies.SingleOrDefault(x => x.Id == movieId);
            if (movie == null || movie.Quantity <= 0)
            {
                return false;
            }

            var rental = new Rental
            {
                MovieId = movieId,
                UserId = userId,
                RentedOn = DateTime.Now,
                ReturnedOn = DateTime.MinValue
            };

            _db.Rentals.Add(rental);
            movie.Quantity--;
            if (movie.Quantity == 0)
            {
                movie.IsAvailable = false;
            }
            _db.SaveChanges();
            return true;
        }
        public IEnumerable<Rental> GetActiveRentalsByUser(int userId)
        {
            return _db.Rentals.Where(r => r.UserId == userId && r.ReturnedOn == DateTime.MinValue).ToList();
        }
    }
}
