using System;

namespace Auth.Dto
{
    [Serializable]
    public class RefreshDto
    {
        public string RefreshToken { get; set; }
    }
}