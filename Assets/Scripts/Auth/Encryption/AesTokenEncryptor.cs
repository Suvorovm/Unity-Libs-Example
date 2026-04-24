using System;
using System.Security.Cryptography;
using System.Text;
using Auth.Encryption.Interface;

namespace Auth.Encryption
{
    public class AesTokenEncryptor : ITokenEncryptor
    {
        private readonly IKeyProvider _keyProvider;

        public AesTokenEncryptor(IKeyProvider keyProvider)
        {
            _keyProvider = keyProvider;
        }
        public string Encrypt(string refreshToken)
        {
            byte[] key = _keyProvider.GetKey();
            using Aes aes = Aes.Create();
            aes.Key = key;
            aes.GenerateIV();

            using ICryptoTransform encryptor = aes.CreateEncryptor();
            byte[] plainBytes = Encoding.UTF8.GetBytes(refreshToken);
            byte[] encrypted = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            // Храним IV вместе с данными — он не секретный
            byte[] result = new byte[aes.IV.Length + encrypted.Length];
            Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
            Buffer.BlockCopy(encrypted, 0, result, aes.IV.Length, encrypted.Length);

            return Convert.ToBase64String(result);
        }

        public bool TryDecrypt(string encryptedData, out string result)
        {
            try
            {
                byte[] key = _keyProvider.GetKey();
                byte[] allBytes = Convert.FromBase64String(encryptedData);

                using Aes aes = Aes.Create();
                aes.Key = key;

                byte[] iv = new byte[aes.BlockSize / 8];
                byte[] encrypted = new byte[allBytes.Length - iv.Length];
                Buffer.BlockCopy(allBytes, 0, iv, 0, iv.Length);
                Buffer.BlockCopy(allBytes, iv.Length, encrypted, 0, encrypted.Length);

                aes.IV = iv;
                using ICryptoTransform decryptor = aes.CreateDecryptor();
                byte[] plain = decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);
                result = Encoding.UTF8.GetString(plain);
                return true;
            }
            catch (Exception)
            {
                result = "";
                return false;
            }
        }
    }
}