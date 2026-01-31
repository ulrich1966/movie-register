using MovieLibrary.Model.DataAccessLayer;

namespace MovieRegister.Service
{


    public interface IGenreService
    {
        GenreDAO Create(GenreDAO model);
        List<GenreDAO> Read();
        GenreDAO Read(int id);
        GenreDAO Update(GenreDAO model);
        void Delete(GenreDAO model);

        GenreDAO findByName(string name);
    }
}