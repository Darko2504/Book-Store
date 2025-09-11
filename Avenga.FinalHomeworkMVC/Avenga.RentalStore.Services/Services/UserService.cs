using Avenga.RentalStore.DataAccess.UoW;
using Avenga.RentalStore.Domain;
using Avenga.RentalStore.Services.Services.Interfaces;

namespace Avenga.RentalStore.Services.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public User GetUserByCardNumber(string cardNumber)
        {
            return _unitOfWork.User.GetUserByCardNumber(cardNumber);
        }
    }
}
