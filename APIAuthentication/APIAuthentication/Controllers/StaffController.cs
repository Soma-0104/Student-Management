using APIAuthentication.Core.IServices;
using APIAuthentication.Models.Staff;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIAuthentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IStaffService _staffService;
        private readonly ITokenService _tokenService;
        public StaffController(ITokenService tokenService, IStaffService staffService)
        {
            _tokenService = tokenService;
            _staffService = staffService;
        }

        #region Staff Login
        [AllowAnonymous]
        [HttpPost("stafflogin")]
        public IActionResult StaffLogin(StaffLogin login)
        {
            
            var staffDetails = _staffService.GetStaffByLoginInput(login.Email, login.Password);

            if (staffDetails == null)
                return Unauthorized(new { message = "Invalid login credentials." });
            var token = _tokenService.CreateTokenForStaff(staffDetails);

            return Ok(new
            {
                message = "Login successful",
                staffDetails.Id,
                staffDetails.Staff_Name,
                staffDetails.Email,
                staffDetails.Password,
                token
            });
        }
        #endregion

        #region Staff Register
        [AllowAnonymous]
        [HttpPost("register")]
        public IActionResult StaffRegister(Staff staff)
        {
            var existingStaff = _staffService.GetStaffByNameOrEmail(staff.Staff_Name, staff.Email);
            if (existingStaff != null)
            {
                return Conflict(new { message = "Staff Already Exists." });
            }
            _staffService.AddStaff(staff);
            return Ok(new { message = "Registration Successfull.",staff.Password});
        }
        #endregion
        [AllowAnonymous]
        [HttpGet("test-exception")]
        public IActionResult ThrowFakeError()
        {
            throw new Exception("Middleware triggered: test error.");
        }

    }
}
