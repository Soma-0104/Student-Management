namespace APIAuthentication.Core.IServices
{
    public interface IEncryptionService
    {
        string EncryptData(string plainData);
        string DecryptData(string encryptData);
    }
}
