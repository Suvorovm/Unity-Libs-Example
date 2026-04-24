using System;

namespace Auth.Dto.Response
{
    [Serializable]
    public class UserExistsResponse
    {
        public bool Success { get; set; }
    }
}