using APIAuthentication.Models.Staff;

namespace APIAuthentication.Core.IRepository
{
    public interface ITokenRepo
    {
        string CreateTokenForStaff(Staff staff);
    }
}
