using System;
using Auth.Model;
using Auth.Model.Results;

namespace Auth.Dto
{
    [Serializable]
    public class RegisterDto
    {
        public string Password { get; set; }
        public string Login { get; set; }
        public ProviderType ProviderType { get; set; }
        public object Details { get; set; }
    }
}