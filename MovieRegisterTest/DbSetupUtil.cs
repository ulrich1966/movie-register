using MovieLibrary.Model.DataAccessLayer;
using Newtonsoft.Json.Linq;
using System.Collections;

namespace MovieDAOLibrary.Util
{
    public class DbSetupUtil
    {
        private const string MOV_1 = "Ocean’s Eleven";
        private const string MOV_2 = "Ocean’s 12";
        private const string MOV_3 = "Ocean’s 13";
        private const string MOV_4 = "Ocean’s 8";
        private const string PLOT = "Lorem ipsum dolor sit amet, consetetur sadipscing elitr, sed diam nonumy eirmod tempor invidunt ut labore et dolore magna aliquyam erat, sed diam voluptua.At vero eos et accusam et justo duo dolores et ea rebum.Stet clita kasd gubergren, no sea takimata sanctus est Lorem ipsum dolor sit amet. Lorem ipsum dolor sit amet, consetetur sadipscing elitr, sed diam nonumy eirmod tempor invidunt ut labore et dolore magna aliquyam erat, sed diam voluptua.At vero eos et accusam et justo duo dolores et ea rebum. Stet clita kasd gubergren, no sea takimata sanctus est Lorem ipsum dolor sit amet.";
        private const string DESCRIPTION = "Lorem ipsum dolor sit amet, consetetur sadipscing elitr, sed diam nonumy eirmod tempor invidunt ut labore et dolore magna aliquyam erat, sed diam voluptua.At vero eos et accusam et justo duo dolores et ea rebum.Stet clita kasd gubergren, no sea takimata sanctus est Lorem ipsum dolor sit amet. Lorem ipsum dolor sit amet, consetetur sadipscing elitr, sed diam nonumy eirmod tempor invidunt ut labore et dolore magna aliquyam erat, sed diam voluptua.At vero eos et accusam et justo duo dolores et ea rebum. Stet clita kasd gubergren, no sea takimata sanctus est Lorem ipsum dolor sit amet.";
        private static ArrayList GenreList = new() { "Abenteuer", "Action", "Dokumentar", "Drama", "Erotic", "Fantasy", "Biografie", "Komödie", "Horror", "Krieg", "Krimi", "Liebesfilm", "Musik", "Science-Fiction", "Thriller", "Western", "Roamze" };
        //private static ArrayList ActorList = new() { ("George", "Clooney"), ("Matt", "Damon"), ("Andy", "García"), ("Brad", "Pitt"), ("Julia", "Roberts"), ("Don", "Cheadle"), ("Elliott", "Gould"), ("Bernie", "Mac"), ("Carl", "Reiner"), ("Casey", "Affleck"), ("Scott", "Caan"), ("Eddie", "Jemison"), ("Shaobo", "Qin") };
        private static ArrayList ActorList = new() { "{'fn': 'George', 'ln': 'Clooney'}", "{'fn': 'Matt', 'ln': 'Damon'}", "{'fn': 'Andy', 'ln': 'García'}", "{'fn': 'Brad', 'ln': 'Pitt'}", "{'fn': 'Julia', 'ln': 'Roberts'}", "{'fn': 'Don', 'ln': 'Cheadle'}", "{'fn': 'Elliott', 'ln': 'Gould'}", "{'fn': 'Bernie', 'ln': 'Mac'}", "{'fn': 'Carl', 'ln': 'Reiner'}", "{'fn': 'Casey', 'ln': 'Affleck'}", "{'fn': 'Scott', 'ln': 'Caan'}", "{'fn': 'Eddie', 'ln': 'Jemison'}" };
        private static List<GenreDAO> genres = [];
        private static List<ActorDAO> actors = [];
        private static Dictionary<string, StaffDAO> staff = [];
        private static List<MovieDAO> movies = [];

        private static DbSetupUtil Instance = null;

        public static DbSetupUtil GetInstance()
        {
            if (Instance == null)
            {
                Instance = new DbSetupUtil();
                Instance.CreateGenres();
                Instance.CreateActors();
                Instance.CreateStaff();
                Instance.CreateMovis();
            }
            return Instance;
        }
        private void CreateGenres()
        {
            if (genres.Count > 0)
                return;

            int i = 1;
            foreach (var item in GenreList)
            {
                genres.Add(new GenreDAO() { Id = i, Name = (string)item, Descrition = DESCRIPTION });
                i++;
            }
        }

        private void CreateStaff()
        {
            if (staff.Count > 0)
                return;

            StaffDAO model = new()
            {
                Id = 1,
                MovieTitle = MOV_1,
                Director = new PersonDAO("Steven", "Soderbergh"),
                CoDirector = new PersonDAO("", ""),
                Script = new PersonDAO("Ted", "Griffin"),
                Production = new PersonDAO("Jerry", "Weintraub"),
                Music = new PersonDAO("David", "Holmes"),
                Camera = new PersonDAO("Steven", "Soderbergh"),
                Cut = new PersonDAO("Stephen", "Mirrione")
            };


            if (!staff.ContainsKey(MOV_1))
            {
                staff.Add(MOV_1, model);
            }

            model = new()
            {
                Id = 2,
                MovieTitle = MOV_2,
                Director = new PersonDAO("Steven", "Soderbergh"),
                CoDirector = new PersonDAO("", ""),
                Script = new PersonDAO("George", "Nolfi"),
                Production = new PersonDAO("Jerry", "Weintraub"),
                Music = new PersonDAO("David", "Holmes"),
                Camera = new PersonDAO("Steven", "Soderbergh"),
                Cut = new PersonDAO("Stephen", "Mirrione")
            };

            if (!staff.ContainsKey(MOV_2))
            {
                staff.Add(MOV_2, model);
            }

            model = new()
            {
                Id = 3,
                MovieTitle = MOV_3,
                Director = new PersonDAO("Steven", "Soderbergh"),
                CoDirector = new PersonDAO("", ""),
                Script = new PersonDAO("Brian / David", "Koppelman / Levien"),
                Production = new PersonDAO("Jerry", "Weintraub"),
                Music = new PersonDAO("David", "Holmes"),
                Camera = new PersonDAO("Steven", "Soderbergh"),
                Cut = new PersonDAO("Stephen", "Mirrione")
            };

            if (!staff.ContainsKey(MOV_3))
            {
                staff.Add(MOV_3, model);
            }

            model = new()
            {
                Id = 1,
                MovieTitle = MOV_4,
                Director = new PersonDAO("Gary", "Ross"),
                CoDirector = new PersonDAO("", ""),
                Script = new PersonDAO("Gary / Olivia", "Ross / Milch"),
                Production = new PersonDAO("Steven / Susan", "Soderbergh / Ekins"),
                Music = new PersonDAO("Daniel", "Pemberton"),
                Camera = new PersonDAO("Eigil", "Bryld"),
                Cut = new PersonDAO("Juliette", "Welfling")
            };

            if (!staff.ContainsKey(MOV_4))
            {
                staff.Add(MOV_4, model);
            }
        }

        private void CreateActors()
        {
            if (actors.Count > 0)
                return;

            foreach (var item in ActorList)
            {
                JObject obj = JObject.Parse((string)item);
                int i = 1;

                ActorDAO model = new()
                {
                    Id = i,
                    FirstName = (string)obj["fn"],
                    Name = (string)obj["ln"],
                };

                i++;
                actors.Add(model);
            }

        }

        private void CreateMovis()
        {
            if (movies.Count > 0)
                return;

            MovieDAO model = new()
            {
                Id = 1,
                Title = MOV_1,
                ReleaseYear = 2001,
                Genres = null,
                FSK = 12,
                Staff = GetStaffOfKey("Ocean’s Eleven"),
                Actors = null,
                Plot = PLOT,
                Runtime = 116
            };

            movies.Add(model);

            model = new()
            {
                Id = 2,
                Title = MOV_2,
                ReleaseYear = 2004,
                Genres = null,
                FSK = 12,
                Staff = GetStaffOfKey("Ocean’s 12"),
                Actors = null,
                Plot = PLOT,
                Runtime = 120
            };

            movies.Add(model);

            model = new()
            {
                Id = 3,
                Title = MOV_3,
                ReleaseYear = 2007,
                Genres = null,
                FSK = 12,
                Staff = GetStaffOfKey("Ocean’s 13"),
                Actors = null,
                Plot = PLOT,
                Runtime = 122
            };

            movies.Add(model);

            model = new()
            {
                Id = 4,
                Title = MOV_4,
                ReleaseYear = 2018,
                Genres = null,
                FSK = 12,
                Staff = GetStaffOfKey("Ocean’s 8"),
                Actors = null,
                Plot = PLOT,
                Runtime = 110
            };

            movies.Add(model);
        }

        public List<GenreDAO> GetGenres()
        {
            return genres;
        }

        public StaffDAO GetStaffOfKey(string key)
        {
            if (staff.ContainsKey(key))
            {
                foreach (var item in staff)
                {
                    if (item.Key.Equals(key))
                    {
                        return item.Value;
                    }
                }
            }
            return null;
        }

        public List<StaffDAO> GetStaff()
        {
            return staff.Values.ToList();
        }

        public List<ActorDAO> GetActors()
        {
            return actors;
        }
        public List<MovieDAO> GetMovies()
        {
            return movies;
        }

        public void SetUp()
        {
            // no implementation needed
        }
    }
}