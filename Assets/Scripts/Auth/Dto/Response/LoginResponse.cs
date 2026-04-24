using System;
using Auth.Model.Results;

namespace Auth.Dto.Response
{
    [Serializable]
    public class LoginResponse
    {
        public string? RefreshToken { get; init; }
        public string? AccessToken { get; init; }

        public LoginErrorCodes LoginErrorCodes { get; init; }
    }
}