using Avenga.RentalStore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.DataAccess.Repository
{
    public interface IManagerRepository 
    {
        void Create(Movie entity);
        void Update(Movie entity);
        void Delete(int id);
        Manager getManagerByPassword(string password);
    }
}
