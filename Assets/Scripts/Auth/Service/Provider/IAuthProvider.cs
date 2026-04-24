using System.Collections.Generic;
using Auth.Model.Results;
using Cysharp.Threading.Tasks;

namespace Auth.Service.Provider
{
    public interface IAuthProvider
    {
        UniTask Init();

        UniTask<RegistrationResult> Register(Dictionary<string, object>? innerParameters = null);

        ProviderType GetProviderType();

        UniTask<LoginResult> Login(Dictionary<string, object>? innerParameters = null);

        UniTask<LinkResult> Link();

        UniTask<UnLinkResult> UnLink();
    }
}