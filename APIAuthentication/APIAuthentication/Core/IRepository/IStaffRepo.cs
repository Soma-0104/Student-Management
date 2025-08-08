using APIAuthentication.Models.Staff;

namespace APIAuthentication.Core.IRepository
{
    public interface IStaffRepo
    {
        void AddStaff(Staff staff);
        Staff GetStaffByLoginInput(string email,string Password);
        List<Staff> GetAllStaff();

        Staff GetStaffByNameOrEmail(string staff_Name,string email);
    }
}
