using NPOI.POIFS.Crypt;
using System;
using System.Security.Cryptography;
using System.Text;
namespace APIAuthentication.Repository.DataUtilities
{
    public class PasswordHasher
    {
        public static string Hash(string password)
        {
            byte[] saltBytes = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }

            string saltAndPwd = string.Concat(password, saltBytes);

            using (var algorithm = SHA256.Create())
            {
                byte[] hash= algorithm.ComputeHash(Encoding.UTF8.GetBytes(saltAndPwd));
                string encryptedVal = string.Concat(hash.Select(b => b.ToString("x2"))).ToUpperInvariant();
                return encryptedVal;
            }
        }
    }
}
            //var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            //var saltBytes = RandomNumberGenerator.GetBytes(32); 
            //var passwordBytes = Encoding.UTF8.GetBytes(password);

            //var combinedBytes = new byte[passwordBytes.Length + saltBytes.Length];
            //Buffer.BlockCopy(passwordBytes, 0, combinedBytes, 0, passwordBytes.Length);
            //Buffer.BlockCopy(saltBytes, 0, combinedBytes, passwordBytes.Length, saltBytes.Length);

            //using var hmac = new HMACSHA256(keyBytes);
            //var hashBytes = hmac.ComputeHash(combinedBytes);

            //return Convert.ToBase64String(hashBytes);


//    public class PasswordHasher
//{
//    private const int SaltSize = 16; //128 / 8, length in bytes
//    private const int KeySize = 32; //256 / 8, length in bytes
//    private const int Iterations = 10000;
//    private static readonly HashAlgorithmName _hashAlgorithmName = HashAlgorithmName.SHA256;
//    private const char SaltDelimeter = ';';
//    public static string Hash(string password)
//    {
//        var salt = RandomNumberGenerator.GetBytes(SaltSize);
//        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, _hashAlgorithmName, KeySize);
//        return string.Join(SaltDelimeter, Convert.ToBase64String(salt), Convert.ToBase64String(hash));
//    }
//    public static bool Validate(string passwordHash, string password)
//    {
//        var pwdElements = passwordHash.Split(SaltDelimeter);
//        var salt = Convert.FromBase64String(pwdElements[0]);
//        var hash = Convert.FromBase64String(pwdElements[1]);
//        var hashInput = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, _hashAlgorithmName, KeySize);
//        return CryptographicOperations.FixedTimeEquals(hash, hashInput);
//    }
// {for validation in  hash()
//var resultBytes = new byte[saltBytes.Length + hashBytes.Length];
//Buffer.BlockCopy(saltBytes, 0, resultBytes, 0, saltBytes.Length);
//Buffer.BlockCopy(hashBytes, 0, resultBytes, saltBytes.Length, hashBytes.Length);}

//public static bool Validate(string storedHash, string input)
//{
//    var storedBytes = Convert.FromBase64String(storedHash);

//    var saltBytes = new byte[32];
//    var storedHashBytes = new byte[storedBytes.Length - 32];

//    Buffer.BlockCopy(storedBytes, 0, saltBytes, 0, 32);
//    Buffer.BlockCopy(storedBytes, 32, storedHashBytes, 0, storedHashBytes.Length);

//    var keyBytes = Encoding.UTF8.GetBytes(secretKey);
//    var inputBytes = Encoding.UTF8.GetBytes(input);

//    var combinedBytes = new byte[inputBytes.Length + saltBytes.Length];
//    Buffer.BlockCopy(inputBytes, 0, combinedBytes, 0, inputBytes.Length);
//    Buffer.BlockCopy(saltBytes, 0, combinedBytes, inputBytes.Length, saltBytes.Length);

//    using var hmac = new HMACSHA256(keyBytes);
//    var inputHash = hmac.ComputeHash(combinedBytes);

//    return CryptographicOperations.FixedTimeEquals(storedHashBytes, inputHash);
//}