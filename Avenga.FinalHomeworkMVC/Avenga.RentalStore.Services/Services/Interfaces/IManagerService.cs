using Avenga.RentalStore.Domain;
using Avenga.RentalStore.Services.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.Services.Services.Interfaces
{
    public interface IManagerService
    {
        void Create(UpsertDto entity);
        void Update(UpsertDto entity);
        void Delete(int id);
        Manager GetManagerByPassword(string password);
    }
}
