using System;

namespace Auth.AuthException
{
    public class AuthException : Exception
    {
        public AuthException(string message) : base(message)
        {
        }
    }
}