using System;
using Cysharp.Threading.Tasks;

namespace Auth.Utils.DeepLink
{
    public interface IDeepLinkProvider
    {
        UniTask<string> StartDeepLink(string url);
    }
}