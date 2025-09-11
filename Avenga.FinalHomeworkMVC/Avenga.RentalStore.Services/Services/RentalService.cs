using Avenga.RentalStore.DataAccess.UoW;
using Avenga.RentalStore.Domain;
using Avenga.RentalStore.Services.Services.Interfaces;

namespace Avenga.RentalStore.Services.Services
{
    public class RentalService : IRentalService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RentalService(IUnitOfWork unitOfWork)
        {
            
            _unitOfWork = unitOfWork;
        }
        public bool RentMovie(int movieId, int userId)
        {
            return _unitOfWork.Rental.Rent(movieId, userId);

        }
        public IEnumerable<Rental> GetActiveRentalsByUser(int userId)
        {
            return _unitOfWork.Rental.GetActiveRentalsByUser(userId);
        }
        
        public bool ReturnRental(int rentalId, int userId)
        {
            return _unitOfWork.Rental.ReturnRental(rentalId, userId);
        }
    }
}
