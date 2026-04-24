using System;
using System.Collections.Generic;
using System.Text;

namespace Auth.Utils
{
    public static class JwtUtils
    {
        public static Dictionary<string, object> ParsePayload(string jwt)
        {
            string[] parts = jwt.Split('.');
            if (parts.Length != 3)
                throw new Exception("Invalid JWT");

            string payload = parts[1];
            payload = payload.Replace('-', '+').Replace('_', '/');

            switch (payload.Length % 4)
            {
                case 2:
                    payload += "==";
                    break;
                case 3:
                    payload += "=";
                    break;
            }

            byte[] jsonBytes = Convert.FromBase64String(payload);
            string json = Encoding.UTF8.GetString(jsonBytes);
            return (Dictionary<string, object>) Json.Deserialize(json);
        }
    }
}