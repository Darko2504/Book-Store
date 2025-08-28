using Avenga.RentalStore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.DataAccess.Repository
{
    public interface IRentalRepository
    {
        bool Rent(int movieId, int userId);
        public bool ReturnRental(int rentalId, int userId);
        IEnumerable<Rental> GetActiveRentalsByUser(int userId);

    }
}
