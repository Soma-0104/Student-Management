using APIAuthentication.Core.IRepository;
using APIAuthentication.Core.IServices;
using APIAuthentication.Models.Staff;
using APIAuthentication.Repository.DataUtilities;
using Dapper;
using MathNet.Numerics.Financial;
using Microsoft.Data.SqlClient;
using System.Data;

namespace APIAuthentication.Repository
{
    public class StaffRepo : IStaffRepo
    {
        private readonly IDbConnection _db;
        private readonly IEncryptionService _encryptionService;

        public StaffRepo(IConfiguration configuration,IEncryptionService encryptionService)
        {
            _db = new SqlConnection(configuration.GetConnectionString("DefaultConnection"));
            _encryptionService = encryptionService;
        }
        #region Add Staff
        public void AddStaff(Staff staff)
        {
            staff.Password = _encryptionService.EncryptData(staff.Password);
            
            staff.Hashed_Password = PasswordHasher.Hash(staff.Password);
            _db.Execute(SQLQueryConstants.AddStaffQuery, staff);
            
        }
        #endregion

        #region Get All Staff
        public List<Staff> GetAllStaff()
        {
            return _db.Query<Staff>(SQLQueryConstants.GetAllStaffQuery).ToList();
        }
        #endregion

        #region Get staff by login
        public Staff GetStaffByLoginInput(string email, string password)
        {
            var staffDetails = _db.QueryFirstOrDefault<Staff>(SQLQueryConstants.GetStaffByLogin,
                new { Email = email });
            //if (PasswordHasher.Validate(staff.HashedPassword, password)){
            //    return staff;
            //}
            //return null;
            staffDetails.Password = _encryptionService.DecryptData(staffDetails.Password);
            if (staffDetails!=null && staffDetails.Password.Equals(password))
            {
                return staffDetails;
            }
            return null;
        }
        #endregion
        #region  Get staff by name or email
        public Staff GetStaffByNameOrEmail(string staff_Name, string email)
        {
            return _db.QueryFirstOrDefault<Staff>(SQLQueryConstants.GetStaffByNameorEmail,
                new {Staff_Name = staff_Name,Email = email});
        }
        #endregion
    }
}
