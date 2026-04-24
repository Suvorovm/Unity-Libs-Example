using System;

namespace Auth.Model.Results
{
    [Serializable]
    public class LinkResult
    {
        private LinkErrorCodes _linkErrorCodes;

        public LinkErrorCodes LinkErrorCodes => _linkErrorCodes;

        public LinkResult()
        {
        }

        public LinkResult(LinkErrorCodes linkErrorCodes)
        {
            _linkErrorCodes = linkErrorCodes;
        }
    }
}