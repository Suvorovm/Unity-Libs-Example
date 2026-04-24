namespace Auth.Service.Provider.GooglePlay
{
    public class GooglePlayException : AuthException.AuthException
    {
        public GooglePlayException(string message) : base(message)
        {
        }
    }
}
