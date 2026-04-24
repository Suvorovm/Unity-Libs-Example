using System;
using Auth.Model.Results;

namespace Auth.Dto.Response
{
    [Serializable]
    public class RegisterResponse
    {
        public string? RefreshToken { get; init; }
        public string? AccessToken { get; init; }
        public RegistrationErrorCodes RegisterErrorCodes { get; init; }
    }
}