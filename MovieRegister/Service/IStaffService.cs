using MovieLibrary.Model.DataAccessLayer;

namespace MovieRegister.Service
{
    public interface IStaffService
    {

        StaffDAO Create(StaffDAO model);
        List<StaffDAO> Read();
        StaffDAO Read(int id);
        StaffDAO Update(StaffDAO model);
        void Delete(StaffDAO model);
        StaffDAO FindByTitle(string title);
    }
}