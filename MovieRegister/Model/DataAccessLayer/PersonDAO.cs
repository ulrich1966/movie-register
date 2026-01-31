using Newtonsoft.Json;

namespace MovieLibrary.Model.DataAccessLayer
{
    public class PersonDAO
    {
        public int Id { get; set; }
        public string? Name { get; set; } = null!;
        public string? FirstName { get; set; } = null!;

        public PersonDAO() { }

        public PersonDAO(String name, String firstName)
        {
            Name = name;
            FirstName = firstName;
        }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }
    }

}