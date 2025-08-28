using Avenga.RentalStore.DataAccess.Repository;
using Avenga.RentalStore.Domain;
using Avenga.RentalStore.Services.Dtos;
using Avenga.RentalStore.Services.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.Services.Services
{
    public class ManagerService : IManagerService
    {
        private readonly IManagerRepository _managerRepository;
        public ManagerService(IManagerRepository managerRepository)
        {
            _managerRepository = managerRepository;
        }

        public void Create(UpsertDto entity)
        {
            
            var movie = new Movie
            {
                Id = entity.Id,
                Title = entity.Title,
                Genre = entity.Genre,
                Language = entity.Language,
                AgeRestriction = entity.AgeRestriction,
                IsAvailable = entity.IsAvailable,
                Length = entity.Length,
                Quantity = entity.Quantity,
                ImagePath = entity.ImagePath
            };
            _managerRepository.Create(movie);
        }

        public void Delete(int id)
        {
            _managerRepository.Delete(id);
        }

        public Manager GetManagerByPassword(string password)
        {
           return _managerRepository.getManagerByPassword(password);
        }

        public void Update(UpsertDto entity)
        {
            var movie = new Movie
            {
                Id = entity.Id,
                Title = entity.Title,
                Genre = entity.Genre,
                Language = entity.Language,
                AgeRestriction = entity.AgeRestriction,
                IsAvailable = entity.IsAvailable,
                Length = entity.Length,
                Quantity = entity.Quantity,
                ImagePath = entity.ImagePath
            };
            _managerRepository.Update(movie);
        }
    }
}
