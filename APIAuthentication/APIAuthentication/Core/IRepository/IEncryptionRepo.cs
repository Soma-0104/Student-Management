namespace APIAuthentication.Core.IRepository
{
    public interface IEncryptionRepo
    {
        string EncryptData(string plainData);
        string DecryptData(string encryptData);
    }
}
