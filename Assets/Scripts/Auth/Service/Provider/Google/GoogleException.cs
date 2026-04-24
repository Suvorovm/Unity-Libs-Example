namespace Auth.Service.Provider.Google
{
    public class GoogleException : AuthException.AuthException
    {
        public GoogleException(string message) : base(message)
        {
        }
    }
}