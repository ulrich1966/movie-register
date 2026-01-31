using Newtonsoft.Json;

namespace MovieLibrary.Model.DataAccessLayer
{
    public class StaffDAO
    {
        public int Id { get; set; }
        public String MovieTitle { get; set; } = null!;
        public PersonDAO? Director { get; set; } = null!;
        public PersonDAO? CoDirector { get; set; } = null!;
        public PersonDAO? Script { get; set; } = null!;
        public PersonDAO? Production { get; set; } = null!;
        public PersonDAO? Music { get; set; } = null!;
        public PersonDAO? Camera { get; set; } = null!;
        public PersonDAO? Cut { get; set; } = null!;

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }

    }
}
