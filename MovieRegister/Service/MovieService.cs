

using Microsoft.AspNetCore.Components;
using Microsoft.Identity.Client;
using MovieDAOLibrary.Util;
using MovieLibrary.Model.DataAccessLayer;

namespace MovieRegister.Service
{
    public class MovieService : IMovieService
    {
        private static DbSetupUtil? dataUtil = null;
        public StaffService? StaffServ { get; set; } = null!;

        public MovieService()
        {
            StaffServ = new();
            dataUtil = DbSetupUtil.GetInstance();
        }
     
        public MovieDAO Create(MovieDAO movie)
        {
            return movie;
        }

        public async Task<List<MovieDAO>> ReadAsync()
        {
            return Read();
        }

        public List<MovieDAO> Read()
        {
            List<MovieDAO> list = dataUtil.GetMovies();
            list.ForEach(m =>
            {
                if (null == m.Genres || m.Genres.Count == 0)
                {
                    var genres = DbSetupUtil.GetInstance().GetGenres().ToList();
                    m.AddGenre(genres.Where(g => ("Action").Equals(g.Name)).First());
                    m.AddGenre(genres.Where(g => ("Komödie").Equals(g.Name)).First());
                    m.AddGenre(genres.Where(g => ("Roamze").Equals(g.Name)).First());
                    dataUtil.GetActors().ForEach(a => m.AddActor(a));
                    if (null != StaffServ)
                    {
                        var stf = StaffServ.FindByTitle(m.Title);

                        if (null == stf)
                        {
                            throw new ArgumentNullException($"StaffService {m.Title} nicht gefunden");
                        }
                        else
                        {
                            m.Staff = stf;
                        }

                    }
                    else
                    {
                        throw new ArgumentNullException("staffSev", "StaffService is null");
                    }
                }
            });
            return list;
        }

        public MovieDAO? Read(int id)
        {
            return dataUtil.GetMovies().Where(m => m.Id == id).First();
        }
        public MovieDAO ReadAsync(int id)
        {
            return Read(id);
        }

        public MovieDAO Update(MovieDAO movie)
        {
            return movie;
        }

        public void Delete(MovieDAO model)
        {
            throw new NotImplementedException();
        }

        public MovieDAO? findByTitle(string title)
        {
            return dataUtil.GetMovies().Where(m => title.Equals(m.Title)).First();
        }
    }
}


/*
 * ServiceCollection services = new ();
services.AddSingleton<IMessageWriter, MessageWriter>();
using ServiceProvider provider = services.BuildServiceProvider();

// The code below, following the IoC pattern, is typically only aware of the IMessageWriter interface, not the implementation.
IMessageWriter messageWriter = provider.GetService<IMessageWriter>()!;
messageWriter.Write("Hello");

public interface IMessageWriter
{
    void Write(string message);
}

internal class MessageWriter : IMessageWriter
{
    public void Write(string message)
    {
        Console.WriteLine($"MessageWriter.Write(message: \"{message}\")");
    }
}
 */