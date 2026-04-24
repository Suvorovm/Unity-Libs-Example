using System;

namespace Auth.Model.Results
{
    public enum RegistrationErrorCodes
    {
        None,
        AlreadyRegistered,
        ValidateProviderToken
    }
    
    public static class AuthErrorMapper
    {
        public static AuthErrorCode MapToAuthErrorCode(this RegistrationErrorCodes registrationErrorCodes)
        {
            switch (registrationErrorCodes)
            {
                case RegistrationErrorCodes.None:
                    return AuthErrorCode.None;
                case RegistrationErrorCodes.AlreadyRegistered:
                    return AuthErrorCode.AccountAlreadyRegistered;
                case RegistrationErrorCodes.ValidateProviderToken:
                    return AuthErrorCode.ValidationError;
                default:
                    throw new ArgumentOutOfRangeException(nameof(registrationErrorCodes), registrationErrorCodes, null);
            }
        }
    }
}