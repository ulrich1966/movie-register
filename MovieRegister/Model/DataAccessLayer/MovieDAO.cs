using Newtonsoft.Json;

namespace MovieLibrary.Model.DataAccessLayer
{


    public class MovieDAO
    {
        public int Id { get; set; }
        public string? Title { get; set; } = null!;
        public List<GenreDAO>? Genres { get; set; } = null!;
        public int? FSK { get; set; } = null!;
        public int? ReleaseYear { get; set; } = null!;
        public StaffDAO? Staff { get; set; } = null!;
        public List<ActorDAO>? Actors { get; set; } = null!;
        public string? Plot { get; set; } = null!;
        public int? Runtime { get; set; } = null!;

        public List<ActorDAO> GetActors()
        {
            if (null == Actors)
            {
                Actors = new();
            }
            return Actors;
        }
        public List<GenreDAO> GetGenres()
        {
            if (null == Genres)
            {
                Genres = new();
            }
            return Genres;
        }

        public void AddActor(ActorDAO model)
        {
            GetActors().Add(model);
            model.AddMovie(this);
        }

        public void RemoveActor(ActorDAO model)
        {
            GetActors().Remove(model);
            model.RemoveMovie(this);
        }

        public void AddGenre(GenreDAO model)
        {
            GetGenres().Add(model);
        }

        public void RemoveGenres(GenreDAO model)
        {
            GetGenres().Remove(model);
        }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }
    }
}