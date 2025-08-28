using Avenga.RentalStore.DataAccess.Data;
using Avenga.RentalStore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.DataAccess.Repository
{
    public class MovieRepository : IRepository<Movie>
    {
        private readonly ApplicationDbContext _db;

        public MovieRepository(ApplicationDbContext db)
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
            var movie = _db.Movies.SingleOrDefault(x => x.Id == id);

            if (movie != null)
            {
                _db.Movies.Remove(movie);
                _db.SaveChanges();
            }
        }

        public IEnumerable<Movie> GetAll()
        {
            return _db.Movies;
        }

        public Movie GetById(int id)
        {
            return _db.Movies.SingleOrDefault(x => x.Id == id);
        }

        public void Update(Movie entity)
        {
            _db.Movies.Update(entity);
            _db.SaveChanges();
        }
       
        
    }
}
