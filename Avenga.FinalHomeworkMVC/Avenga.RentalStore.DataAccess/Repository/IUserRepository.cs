using Avenga.RentalStore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.DataAccess.Repository
{
    public interface IUserRepository
    {
        User GetUserByCardNumber(string cardNumber);
        void Login(string cardNumber);

    }
}
