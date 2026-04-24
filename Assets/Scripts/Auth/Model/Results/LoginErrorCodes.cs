using System;

namespace Auth.Model.Results
{
    public enum LoginErrorCodes
    {
        None,
        UserNotExists,
        NotValidArguments,
        TokenValidation
    }

    public static class LoginErrorCodeMapper
    {
        public static AuthErrorCode MapFromLoginCode(this LoginErrorCodes loginErrorCode)
        {
            switch (loginErrorCode)
            {
                case LoginErrorCodes.None:
                    return AuthErrorCode.None;
                case LoginErrorCodes.UserNotExists:
                    return AuthErrorCode.None;
                case LoginErrorCodes.NotValidArguments:
                    return AuthErrorCode.ValidationError;

                case LoginErrorCodes.TokenValidation:
                    return AuthErrorCode.InnerTokenValidation;

                default:
                    throw new ArgumentOutOfRangeException(nameof(loginErrorCode), loginErrorCode, null);
            }
        }
    }
}