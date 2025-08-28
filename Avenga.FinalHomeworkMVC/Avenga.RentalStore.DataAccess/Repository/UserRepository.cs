using Avenga.RentalStore.DataAccess.Data;
using Avenga.RentalStore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.DataAccess.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _db;

        public UserRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public User GetUserByCardNumber(string cardNumber)
        {
            return _db.Users.FirstOrDefault(u => u.CardNumber == cardNumber);
        }
        public void Login(string cardNumber)
        {
            var user = _db.Users.FirstOrDefault(u => u.CardNumber == cardNumber);
        }

    }
}
