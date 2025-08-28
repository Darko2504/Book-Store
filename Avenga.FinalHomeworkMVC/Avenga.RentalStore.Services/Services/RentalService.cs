using Avenga.RentalStore.DataAccess.Repository;
using Avenga.RentalStore.Domain;
using Avenga.RentalStore.Services.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.Services.Services
{
    public class RentalService : IRentalService
    {
        private readonly IRentalRepository _rentalRepository;

        public RentalService(IRentalRepository rentalRepository)
        {
            _rentalRepository = rentalRepository;
        }
        public bool RentMovie(int movieId, int userId)
        {
            return _rentalRepository.Rent(movieId, userId);
        }
        public IEnumerable<Rental> GetActiveRentalsByUser(int userId)
        {
            return _rentalRepository.GetActiveRentalsByUser(userId);
        }
        
        public bool ReturnRental(int rentalId, int userId)
        {
            return _rentalRepository.ReturnRental(rentalId, userId);
        }
    }
}
