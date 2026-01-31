using MovieLibrary.Model.DataAccessLayer;

namespace MovieRegister.Service
{
    public interface IPersonService
    {
        PersonDAO Create(PersonDAO model);
        List<PersonDAO> Read();
        PersonDAO Read(int id);
        PersonDAO Update(PersonDAO model);
        bool Delete(PersonDAO model);
        List<PersonDAO> findByFirstName(string name);
        List<PersonDAO> findByName(string name);
        List<PersonDAO> findByFirstNameAndName(string firstNname, string name);
    }
}
