
using System;
using Auth.Model.Results;

namespace Auth.Dto.Response
{
    [Serializable]
    public class LogoutResponse
    {
        public LogoutResult LogoutSuccess { get; init; }
    }
}