using System;
using System.Collections.Generic;
using System.Linq;
using Auth.Model.Results;
using Auth.Utils;


namespace Auth.Model
{
    [Serializable]
    public class UserModel
    {
        public string Role { get; init; } = null!;
        public long UserId { get; init; }
        public string Login { get; init; } = null!;

        public string AccessToken { get; init; } = null!;
        public HashSet<ProviderType> ProviderTypes { get; init; } = new HashSet<ProviderType>();

        public static UserModel FromJwt(string token)
        {
            var payload = JwtUtils.ParsePayload(token);

            return new UserModel
            {
                AccessToken = token,
                UserId = long.Parse((string) payload[AuthClaimTypes.SUB]),
                Login = (string) payload[AuthClaimTypes.LOGIN],
                Role = (string) payload[AuthClaimTypes.ROLE],
                ProviderTypes = ParseProviders(payload)
            };
        }

        public override string ToString()
        {
            string providers = string.Join(",", ProviderTypes.Select(x => x.ToString()));
            return $"UserId {UserId}\n Login {Login}\n Role {Role}\n providers {providers}";
        }

        private static HashSet<ProviderType> ParseProviders(Dictionary<string, object> payload)
        {
            HashSet<ProviderType> result = new HashSet<ProviderType>();

            if (!payload.TryGetValue(AuthClaimTypes.PROVIDERS, out object providersRaw) || providersRaw == null)
                return result;

            if (providersRaw is List<object> providersList)
            {
                foreach (object item in providersList)
                {
                    if (Enum.TryParse(item as string, out ProviderType provider))
                        result.Add(provider);
                }
            }
            else
            {
                if (Enum.TryParse(providersRaw as string, out ProviderType provider))
                    result.Add(provider);
            }

            return result;
        }
    }
}