namespace Auth.Encryption.Interface
{
    public interface ITokenEncryptor
    {
        string Encrypt(string refreshToken);
        bool TryDecrypt(string encryptedData, out string result);
    }
}