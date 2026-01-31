using MovieDAOLibrary.Util;
using MovieLibrary.Model.DataAccessLayer;

namespace MovieRegister.Service
{

    public class GenreService : IGenreService
    {

        private static DbSetupUtil? dataUtil = null!;

        public GenreService()
        {
            dataUtil = DbSetupUtil.GetInstance();
        }

        public GenreDAO Create(GenreDAO model)
        {
            return model;
        }

        public void Delete(GenreDAO model)
        {
        }

        public List<GenreDAO>? Read()
        {
            return dataUtil.GetGenres();
        }

        public GenreDAO? Read(int id)
        {
            return dataUtil.GetGenres().Where(g => g.Id == id).First();
        }

        public GenreDAO Update(GenreDAO model)
        {
            return model;
        }

        public GenreDAO? findByName(string name)
        {
            return dataUtil.GetGenres().Where(g => name.Equals(g.Name)).First();
        }
    }
}