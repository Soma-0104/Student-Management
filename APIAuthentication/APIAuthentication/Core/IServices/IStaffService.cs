using APIAuthentication.Models.Staff;

namespace APIAuthentication.Core.IServices
{
    public interface IStaffService
    {
        void AddStaff(Staff staff);
        Staff GetStaffByLoginInput(string Email,string Password); 
        List<Staff> GetAllStaff();
        Staff GetStaffByNameOrEmail(string staff_Name, string email);

    }
}
