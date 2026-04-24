using System.Security.Claims;

namespace Auth.Utils
{
    public class AuthClaimTypes
    {
        public const string SUB = ClaimTypes.NameIdentifier;
        public const string LOGIN = "login";
        public const string ROLE = "role";
        public const string PROVIDERS = "providers";
    }
}