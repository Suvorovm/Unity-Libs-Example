namespace Auth.Service.Provider.Facebook
{
    public class FacebookException : AuthException.AuthException
    {
        public FacebookException(string message) : base(message)
        {
        }
    }
}
