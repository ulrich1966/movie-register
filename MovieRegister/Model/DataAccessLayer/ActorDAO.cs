using Newtonsoft.Json;

namespace MovieLibrary.Model.DataAccessLayer
{


    public class ActorDAO : PersonDAO
    {
        public int? Id { get; set; }

        public ActorDAO() : base() { }

        public ActorDAO(string firstName, string name) : base(firstName, name)
        {
        }

        public List<MovieDAO>? Movies { get; set; }

        public List<MovieDAO> GetMovies()
        {
            if (null == Movies)
            {
                Movies = new();
            }
            return Movies;
        }

        public void AddMovie(MovieDAO movie)
        {
            GetMovies().Add(movie);
            movie.AddActor(this);

        }

        public void RemoveMovie(MovieDAO movie)
        {
            GetMovies().Remove(movie);
            movie.RemoveActor(this);
        }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }
    }

}