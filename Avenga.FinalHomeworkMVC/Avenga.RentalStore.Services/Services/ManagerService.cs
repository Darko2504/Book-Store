using Avenga.RentalStore.DataAccess.UoW;
using Avenga.RentalStore.Domain;
using Avenga.RentalStore.Services.Dtos;
using Avenga.RentalStore.Services.Services.Interfaces;
using Avenga.RentalStore.Mappers;


namespace Avenga.RentalStore.Services.Services
{
    public class ManagerService : IManagerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ManagerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Create movie using mapper
        public void Create(UpsertDto dto)
        {
            var movie = dto.ToEntity(); // <-- MovieMapper converts DTO to entity
            _unitOfWork.Movie.Create(movie);
            _unitOfWork.Save();
        }

        // Delete manager
        public void Delete(int id)
        {
            _unitOfWork.Movie.Delete(id);
            _unitOfWork.Save();
        }

        // Get manager by password (no mapping needed, returning entity is fine)
        public Manager GetManagerByPassword(string password)
        {
            return _unitOfWork.Manager.getManagerByPassword(password);
        }

        // Update movie using mapper
        public void Update(UpsertDto dto)
        {
            var movie = dto.ToEntity(); // <-- MovieMapper
            _unitOfWork.Manager.Update(movie);
            _unitOfWork.Save();
        }
    }
}
