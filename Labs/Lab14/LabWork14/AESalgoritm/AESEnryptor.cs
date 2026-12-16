using System.Security.Cryptography;

namespace AESAlg
{
    public class AESEnryptor
    {
        private static byte[] _key;
        private static byte[] _iv;

        public static (byte[] key, byte[] iv) GetKeys(){
            if (_key == null || _iv == null)
            {
                using var aes = Aes.Create();
                aes.GenerateKey();
                aes.GenerateIV();
                _key = aes.Key;
                _iv = aes.IV;
            }
            return (_key, _iv);
        }

        public static byte[] EncryptData(string dataToEncrypt, byte[] key, byte[] keyIV)
        {
            byte[] encrypted;

            using(Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = keyIV;

                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                {
                    using (MemoryStream memoryStream = new())
                    {
                        using (CryptoStream cryptoStream = new(memoryStream, encryptor, CryptoStreamMode.Write))
                        {
                            using (StreamWriter writer = new StreamWriter(cryptoStream))
                            {
                                writer.Write(dataToEncrypt);
                            }
                        }
                        encrypted = memoryStream.ToArray();
                    }
                }
            }
            return encrypted;
        }
        public static string DecryptData(byte[] dataToDecrypt, byte[] key, byte[] keyIV)
        {
            string decrypted;

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = keyIV;

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    using (MemoryStream memoryStream = new(dataToDecrypt))
                    {
                        using (CryptoStream cryptoStream = new(memoryStream, decryptor, CryptoStreamMode.Read))
                        {
                            using (StreamReader reader = new StreamReader(cryptoStream))
                            {
                                decrypted = reader.ReadToEnd();
                            }
                        }
                    }
                }
            }
            return decrypted;
        }
    }
}
