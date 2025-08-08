using APIAuthentication.Core.IRepository;
using APIAuthentication.Core.IServices;
using APIAuthentication.Models.Staff;

namespace APIAuthentication.Services
{
    public class StaffService : IStaffService
    {
        private readonly IStaffRepo _staffRepo;
        public StaffService(IStaffRepo staffRepo)
        {
            _staffRepo = staffRepo;
        }

        public void AddStaff(Staff staff)
        {
            _staffRepo.AddStaff(staff);
        }

        public List<Staff> GetAllStaff()
        {
            return _staffRepo.GetAllStaff();
        }

        public Staff GetStaffByLoginInput(string email,string Password)
        {
            return _staffRepo.GetStaffByLoginInput(email,Password);
        }

        public Staff GetStaffByNameOrEmail(string staff_Name, string email)
        {
            return _staffRepo.GetStaffByNameOrEmail(staff_Name,email);
        }
    }
}
