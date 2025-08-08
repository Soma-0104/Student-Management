using APIAuthentication.Core.IRepository;
using APIAuthentication.Core.IServices;
using APIAuthentication.Models.Staff;

namespace APIAuthentication.Services
{
    public class TokenService : ITokenService
    {
        private readonly ITokenRepo _tokenRepo;

        public TokenService(ITokenRepo tokenRepo)
        {
            _tokenRepo = tokenRepo;
        }

        public string CreateTokenForStaff(Staff staff)
        {
            return _tokenRepo.CreateTokenForStaff(staff);
        }
    }

}
