using MovieLibrary.Model.DataAccessLayer;

namespace MovieRegister.Service
{

    public interface IMovieService
    {
        MovieDAO Create(MovieDAO model);
        List<MovieDAO> Read();
        Task<List<MovieDAO>> ReadAsync();
        MovieDAO Read(int id);
        MovieDAO ReadAsync(int id);
        MovieDAO Update(MovieDAO model);
        void Delete(MovieDAO model);
        MovieDAO findByTitle(string title);
    }
}
