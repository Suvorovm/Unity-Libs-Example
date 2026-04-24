using System;

namespace Auth.Dto.Google
{
    [Serializable]
    public class GoogleDetailsDto
    {
        public string? IdToken { get; init; } // Web

        public string? ServerAuthCode { get; init; } // Mobile 
    }
}