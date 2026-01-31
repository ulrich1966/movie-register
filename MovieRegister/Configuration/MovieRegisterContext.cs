using Microsoft.EntityFrameworkCore;
using MovieLibrary.Model.DataAccessLayer;

namespace MovieRegister.Configuration
{
    public class MovieRegisterContext : DbContext
    {
        public DbSet<ActorDAO> Actors => Set<ActorDAO>();
        public DbSet<GenreDAO> Genres => Set<GenreDAO>();
        public DbSet<MovieDAO> Movies => Set<MovieDAO>();
        public DbSet<StaffDAO> Staffs => Set<StaffDAO>();
        public DbSet<PersonDAO> Persons => Set<PersonDAO>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            Console.WriteLine("OnModelCreating called in MovieRegisterContext");
            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            Console.WriteLine("OnConfiguring called in MovieRegisterContext");
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseInMemoryDatabase("MovieRegisterDB");
        }
    }
}
