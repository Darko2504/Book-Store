using Avenga.RentalStore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.Services.Services.Interfaces
{
    public interface IUserService
    {
        User GetUserByCardNumber(string cardNumber);

    }
}
