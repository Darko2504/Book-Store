using Avenga.RentalStore.Domain;
using Avenga.RentalStore.Services.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avenga.RentalStore.DataAccess.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Cast> Casts { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<Manager> Managers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Manager>().HasData
                (
                new Manager { Id = 1, FirstName = "Alice", LastName = "Johnson", ManagerPassword = "1234" },
                new Manager { Id = 2, FirstName = "Bob", LastName = "Smith", ManagerPassword = "2345" },
                new Manager { Id = 3, FirstName = "Carol", LastName = "Davis", ManagerPassword = "3456" },
                new Manager { Id = 4, FirstName = "David", LastName = "Miller", ManagerPassword = "4567" },
                new Manager { Id = 5, FirstName = "Eva", LastName = "Taylor", ManagerPassword = "5678" },
                new Manager { Id = 6, FirstName = "Frank", LastName = "Anderson", ManagerPassword = "6789" },
                new Manager { Id = 7, FirstName = "Grace", LastName = "Brown", ManagerPassword = "7890" },
                new Manager { Id = 8, FirstName = "Henry", LastName = "Wilson", ManagerPassword = "8901" },
                new Manager { Id = 9, FirstName = "Ivy", LastName = "Moore", ManagerPassword = "9012" },
                new Manager { Id = 10, FirstName = "Jack", LastName = "Thomas", ManagerPassword = "1012" }
                );

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, FullName = "Alice Smith", Age = 25, CardNumber = "1234-5678", CreatedOn = DateTime.Now.AddMonths(-6), IsSubscriptionExpired = false, SubscriptionType = SubscriptionType.Monthly },
                new User { Id = 2, FullName = "Bob Johnson", Age = 30, CardNumber = "2345-6789", CreatedOn = DateTime.Now.AddMonths(-8), IsSubscriptionExpired = true, SubscriptionType = SubscriptionType.Yearly },
                new User { Id = 3, FullName = "Charlie Brown", Age = 22, CardNumber = "3456-7890", CreatedOn = DateTime.Now.AddYears(-1), IsSubscriptionExpired = false, SubscriptionType = SubscriptionType.Monthly },
                new User { Id = 4, FullName = "Diana Prince", Age = 28, CardNumber = "4567-8901", CreatedOn = DateTime.Now.AddMonths(-3), IsSubscriptionExpired = false, SubscriptionType = SubscriptionType.Yearly },
                new User { Id = 5, FullName = "Eve Torres", Age = 35, CardNumber = "5678-9012", CreatedOn = DateTime.Now.AddYears(-2), IsSubscriptionExpired = true, SubscriptionType = SubscriptionType.Monthly },
                new User { Id = 6, FullName = "Frank Castle", Age = 40, CardNumber = "6789-0123", CreatedOn = DateTime.Now.AddMonths(-10), IsSubscriptionExpired = false, SubscriptionType = SubscriptionType.Yearly },
                new User { Id = 7, FullName = "Grace Hopper", Age = 29, CardNumber = "7890-1234", CreatedOn = DateTime.Now.AddMonths(-5), IsSubscriptionExpired = false, SubscriptionType = SubscriptionType.Monthly },
                new User { Id = 8, FullName = "Hank Pym", Age = 33, CardNumber = "8901-2345", CreatedOn = DateTime.Now.AddMonths(-1), IsSubscriptionExpired = true, SubscriptionType = SubscriptionType.Yearly },
                new User { Id = 9, FullName = "Ivy League", Age = 21, CardNumber = "9012-3456", CreatedOn = DateTime.Now.AddMonths(-7), IsSubscriptionExpired = false, SubscriptionType = SubscriptionType.Monthly },
                new User { Id = 10, FullName = "Jake Long", Age = 27, CardNumber = "0123-4567", CreatedOn = DateTime.Now.AddMonths(-4), IsSubscriptionExpired = true, SubscriptionType = SubscriptionType.Yearly }
                );
            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 1, Title = "Skyfall", Genre = Genre.Action, Language = Language.English, IsAvailable = true, ReleaseDate = new DateTime(2012, 10, 23), Length = new TimeSpan(2, 23, 0), AgeRestriction = 13, Quantity = 5, ImagePath = "/images/movies/action.jpg" },
                new Movie { Id = 2, Title = "Parasite", Genre = Genre.Drama, Language = Language.German, IsAvailable = true, ReleaseDate = new DateTime(2019, 5, 30), Length = new TimeSpan(2, 12, 0), AgeRestriction = 18, Quantity = 3, ImagePath = "/images/movies/drama.jpg" },
                new Movie { Id = 3, Title = "Avengers", Genre = Genre.SciFi, Language = Language.English, IsAvailable = false, ReleaseDate = new DateTime(2012, 4, 11), Length = new TimeSpan(2, 23, 0), AgeRestriction = 13, Quantity = 0, ImagePath = "/images/movies/sci-fi.jpg" },
                new Movie { Id = 4, Title = "Interstellar", Genre = Genre.SciFi, Language = Language.English, IsAvailable = true, ReleaseDate = new DateTime(2014, 11, 7), Length = new TimeSpan(2, 49, 0), AgeRestriction = 10, Quantity = 4, ImagePath = "/images/movies/sci-fi.jpg" },
                new Movie { Id = 5, Title = "The Shining", Genre = Genre.Horror, Language = Language.English, IsAvailable = true, ReleaseDate = new DateTime(1980, 5, 23), Length = new TimeSpan(2, 26, 0), AgeRestriction = 18, Quantity = 2, ImagePath = "/images/movies/horrorr.jpg" },
                new Movie { Id = 6, Title = "Amélie", Genre = Genre.Comedy, Language = Language.French, IsAvailable = true, ReleaseDate = new DateTime(2001, 4, 25), Length = new TimeSpan(2, 2, 0), AgeRestriction = 12, Quantity = 3, ImagePath = "/images/movies/comedy.jpg" },
                new Movie { Id = 7, Title = "Life Is Beautiful", Genre = Genre.Drama, Language = Language.German, IsAvailable = false, ReleaseDate = new DateTime(1997, 12, 20), Length = new TimeSpan(1, 56, 0), AgeRestriction = 13, Quantity = 0, ImagePath = "/images/movies/drama.jpg" },
                new Movie { Id = 8, Title = "Get Out", Genre = Genre.Horror, Language = Language.English, IsAvailable = true, ReleaseDate = new DateTime(2017, 2, 24), Length = new TimeSpan(1, 44, 0), AgeRestriction = 17, Quantity = 6, ImagePath = "/images/movies/horrorr.jpg" },
                new Movie { Id = 9, Title = "Inception", Genre = Genre.Action, Language = Language.English, IsAvailable = true, ReleaseDate = new DateTime(2010, 7, 16), Length = new TimeSpan(2, 28, 0), AgeRestriction = 13, Quantity = 7, ImagePath = "/images/movies/action.jpg" },
                new Movie { Id = 10, Title = "Pan's Labyrinth", Genre = Genre.Drama, Language = Language.Spanish, IsAvailable = true, ReleaseDate = new DateTime(2006, 10, 11), Length = new TimeSpan(1, 58, 0), AgeRestriction = 15, Quantity = 2, ImagePath = "/images/movies/drama.jpg" }
            );
            modelBuilder.Entity<Cast>().HasData(
                new Cast { Id = 1, MovieId = 1, Name = "Daniel Craig", Part = Part.Actor },
                new Cast { Id = 2, MovieId = 2, Name = "Sam Mendes", Part = Part.Camera },
                new Cast { Id = 3, MovieId = 2, Name = "Song Kang-ho", Part = Part.Actor },
                new Cast { Id = 4, MovieId = 3, Name = "Bong Joon-ho", Part = Part.Sound },
                new Cast { Id = 5, MovieId = 4, Name = "Robert Downey Jr.", Part = Part.Actor },
                new Cast { Id = 6, MovieId = 7, Name = "Joss Whedon", Part = Part.Director },
                new Cast { Id = 7, MovieId = 8, Name = "Matthew McConaughey", Part = Part.Visuals },
                new Cast { Id = 8, MovieId = 9, Name = "Christopher Nolan", Part = Part.Other },
                new Cast { Id = 9, MovieId = 3, Name = "Jack Nicholson", Part = Part.Actor },
                new Cast { Id = 10, MovieId = 6, Name = "Stanley Kubrick", Part = Part.Director }
                );
            modelBuilder.Entity<Rental>().HasData(
                new Rental { Id = 1, MovieId = 1, UserId = 1, RentedOn = DateTime.Now.AddDays(-10), ReturnedOn = DateTime.Now.AddDays(-5) },
                new Rental { Id = 2, MovieId = 2, UserId = 2, RentedOn = DateTime.Now.AddDays(-8), ReturnedOn = DateTime.Now.AddDays(-2) },
                new Rental { Id = 3, MovieId = 3, UserId = 3, RentedOn = DateTime.Now.AddDays(-7), ReturnedOn = DateTime.Now.AddDays(-1) },
                new Rental { Id = 4, MovieId = 4, UserId = 4, RentedOn = DateTime.Now.AddDays(-5), ReturnedOn = DateTime.Now },
                new Rental { Id = 5, MovieId = 5, UserId = 5, RentedOn = DateTime.Now.AddDays(-12), ReturnedOn = DateTime.Now.AddDays(-7) },
                new Rental { Id = 6, MovieId = 6, UserId = 6, RentedOn = DateTime.Now.AddDays(-3), ReturnedOn = DateTime.Now },
                new Rental { Id = 7, MovieId = 7, UserId = 7, RentedOn = DateTime.Now.AddDays(-4), ReturnedOn = DateTime.Now.AddDays(-1) },
                new Rental { Id = 8, MovieId = 8, UserId = 8, RentedOn = DateTime.Now.AddDays(-2), ReturnedOn = DateTime.Now },
                new Rental { Id = 9, MovieId = 9, UserId = 9, RentedOn = DateTime.Now.AddDays(-6), ReturnedOn = DateTime.Now.AddDays(-2) },
                new Rental { Id = 10, MovieId = 10, UserId = 10, RentedOn = DateTime.Now.AddDays(-1), ReturnedOn = DateTime.Now }
               );
        }
    }
}
