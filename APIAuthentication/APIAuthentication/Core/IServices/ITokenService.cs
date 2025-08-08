using APIAuthentication.Models.Staff;

namespace APIAuthentication.Core.IServices
{
    public interface ITokenService
    {
        string CreateTokenForStaff(Staff staff);
    }
}
