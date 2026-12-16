using System.IO;
using System.Security.Cryptography;
using Task3.Options;

namespace Task3.Services
{
    public class KeyService
    {
        public byte[] GenerateToken()
            => RandomNumberGenerator.GetBytes(32);
       
        public byte[] GetSignature(byte[] privateKey, byte[] token)
        {
            byte[] signature;

            using (var rsa = RSA.Create())
            {
                rsa.ImportRSAPrivateKey(privateKey, out _);
                signature = rsa.SignData(
                    token,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pss);
            }
            return signature;
        }

        public bool IsValid(byte[] signature, byte[] publicKey, byte[] token)
        {
            bool isValid;

            using (var rsa = RSA.Create())
            {
                rsa.ImportRSAPublicKey(publicKey, out _);
                isValid = rsa.VerifyData(
                    token,
                    signature,
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pss);
            }

            return isValid;
        }

        public (byte[],byte[]) RegistrationKeys(string login)
        {
            using var rsa = RSA.Create(2048);

            byte[] publicKey = rsa.ExportRSAPublicKey();
            byte[] privateKey = rsa.ExportRSAPrivateKey();

            string privateKeyFilePath = Path.Combine(DirectoryOptions.DirectoryPath, $"private_key_{login}.txt");

            File.WriteAllBytes(privateKeyFilePath, privateKey);

            return (publicKey,privateKey);
        }
    }
}
