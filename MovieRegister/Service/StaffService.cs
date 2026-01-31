
using MovieDAOLibrary.Util;
using MovieLibrary.Model.DataAccessLayer;

namespace MovieRegister.Service
{


    public class StaffService : IStaffService
    {
        private static DbSetupUtil dataUtil = null!;

        public StaffService()
        {
            dataUtil = DbSetupUtil.GetInstance();
        }

        public StaffDAO Create(StaffDAO model)
        {
            throw new NotImplementedException();
        }

        public List<StaffDAO> Read()
        {
            return dataUtil.GetStaff();
        }

        public async Task<List<StaffDAO>> ReadAsync()
        {
            return Read();
        }

        public StaffDAO? Read(int id)
        {
            if (0 != id)
            {
                return dataUtil.GetStaff().FirstOrDefault(s => s.Id == id);
            }
            return null;
        }

        public StaffDAO Update(StaffDAO model)
        {
            throw new NotImplementedException();
        }

        public void Delete(StaffDAO model)
        {
            throw new NotImplementedException();
        }

        public StaffDAO? FindByTitle(string title)
        {
            if (null != title)
            {
                return dataUtil.GetStaff().FirstOrDefault(s => s.MovieTitle == title);
            }
            return null;
        }
    }
}
