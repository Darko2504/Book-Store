using Avenga.RentalStore.DataAccess.Data;
using Avenga.RentalStore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.DataAccess.Repository
{
    public class ManagerRepository : IManagerRepository
    {
        private readonly ApplicationDbContext _db;
        public ManagerRepository(ApplicationDbContext db)
        {
            _db = db;   
        }
        public void Create(Movie entity)
        {
            _db.Movies.Add(entity);
            _db.SaveChanges();  
        }

        public void Delete(int id)
        {
            var movie = _db.Movies.FirstOrDefault(x => x.Id == id);
            _db.Movies.Remove(movie);
            _db.SaveChanges();
        }

        public Manager getManagerByPassword(string password)
        {
            return _db.Managers.FirstOrDefault(x => x.ManagerPassword == password);
        }

        public void Update(Movie entity)
        {
            var trackedMovie = _db.Movies.Local.FirstOrDefault(x => x.Id == entity.Id);
            if (trackedMovie != null)
            {
                _db.Entry(trackedMovie).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
            }
            _db.Movies.Update(entity);
            _db.SaveChanges();
        }


    }
}
