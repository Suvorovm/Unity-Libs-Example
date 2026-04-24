using System;
using Newtonsoft.Json;

namespace Auth.Dto.Facebook
{
    [Serializable]
    public class FacebookDetailsDto
    {
        [JsonProperty("facebookAccessToken")] 
        public string FacebookAccessToken = null!;
    }
}