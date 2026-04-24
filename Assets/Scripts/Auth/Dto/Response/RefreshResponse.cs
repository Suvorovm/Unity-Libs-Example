#nullable enable
using System;
using Auth.Model.Results;

namespace Auth.Dto.Response
{
    [Serializable]
    public class RefreshResponse
    {
        public string? RefreshToken { get; init; }
        public string? AccessToken { get; init; }
        public RefreshTokenCode RefreshTokenCode { get; init; }

    }
}