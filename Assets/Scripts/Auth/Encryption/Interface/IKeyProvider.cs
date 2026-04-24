namespace Auth.Encryption.Interface
{
    public interface IKeyProvider
    {
        byte[] GetKey();
    }
}