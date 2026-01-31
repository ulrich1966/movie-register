using Newtonsoft.Json;

namespace MovieLibrary.Model.DataAccessLayer
{
    public class GenreDAO
    {
        public int? Id { get; set; }
        public string? Name { get; set; } = null!;
        public string? Descrition { get; set; } = null!;

        public GenreDAO() { }

        public GenreDAO(string name)
        {
            Name = name;
        }


        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }
    }
}
