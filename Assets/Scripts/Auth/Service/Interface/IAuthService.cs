using System.Collections.Generic;
using Auth.Model;
using Auth.Model.Results;
using Cysharp.Threading.Tasks;

namespace Auth.Service.Interface
{
    public interface IAuthService
    {
        UniTask Init();
        UserModel GetUser();

        bool HasUser();
        UniTask<LinkErrorCodes> LinkAccount(ProviderType providerType);
        UniTask<UnLinkResultCodes> UnLinkAccount(ProviderType providerType);
        
        UniTask<LogoutResult> Logout(); 
        UniTask<AuthResult> Authenticate(ProviderType providerType, Dictionary<string, object>? parameters = null);
    }
}