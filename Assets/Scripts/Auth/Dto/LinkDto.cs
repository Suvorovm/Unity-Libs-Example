using System;
using Auth.Model;
using Auth.Model.Results;

namespace Auth.Dto
{
    [Serializable]
    public class LinkDto
    {
        public ProviderType ProviderType { get; set; }
        public object Details { get; set; }
    }
}