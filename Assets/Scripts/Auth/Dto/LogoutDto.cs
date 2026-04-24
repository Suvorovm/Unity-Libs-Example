using System;

namespace Auth.Dto
{
    [Serializable]
    public class LogoutDto
    {
        public string RefreshToken { get; init; } = null!;
    }
}