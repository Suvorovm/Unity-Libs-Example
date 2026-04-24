using System;
using Auth.Model.Results;

namespace Auth.Dto.Response
{
    [Serializable]
    public class UnLinkResponse
    {
        public UnLinkResultCodes UnLinkResultCodes { get; init; }
    }
}