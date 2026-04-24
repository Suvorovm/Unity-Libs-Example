using System;
using Auth.Model;
using Auth.Model.Results;

namespace Auth.Dto
{
    [Serializable]
    public class LoginDto
    {
        public string Login { get; set; }

        public string Password { get; set; }

        public ProviderType LoginProvider { get; set; }

        public object Details { get; set; }
    }
}