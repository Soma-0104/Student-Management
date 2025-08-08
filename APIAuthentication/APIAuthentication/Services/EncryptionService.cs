using APIAuthentication.Core.IRepository;
using APIAuthentication.Core.IServices;

namespace APIAuthentication.Services
{
    public class EncryptionService : IEncryptionService
    {
        private readonly IEncryptionRepo _encryptionRepo;
        public EncryptionService(IEncryptionRepo encryptionRepo)
        {
            _encryptionRepo = encryptionRepo;
        }

        public string EncryptData(string plainData)
        {
            return _encryptionRepo.EncryptData(plainData);
        }
        public string DecryptData(string encryptData)
        {
            return _encryptionRepo.DecryptData(encryptData);
        }
    }
}
