using System.Collections.Generic;
using Auth.Dto;
using Auth.Dto.Facebook;
using Auth.Dto.Response;
using Auth.Model;
using Auth.Model.Results;
using Auth.Utils;
using Cysharp.Threading.Tasks;
using WebKit.Controller;
using WebKit.Model;
using LoginResult = Auth.Model.Results.LoginResult;

#if AUTH_FACEBOOK
using Facebook.Unity;
using Newtonsoft.Json;
using UnityEngine;
#endif

namespace Auth.Service.Provider.Facebook
{
#if AUTH_FACEBOOK

    public class FacebookAuthProvider : IAuthProvider
    {
        private const int TIME_OUT = 20;
        private static readonly string[] READ_PERMISSIONS = { "public_profile", "email" };

        private readonly IRequestSender _requestSender;

        public FacebookAuthProvider(IRequestSender requestSender)
        {
            _requestSender = requestSender;
        }

        public UniTask Init()
        {
            UniTaskCompletionSource tcs = new UniTaskCompletionSource();
            FB.Init(
                onInitComplete: () => tcs.TrySetResult(),
                onHideUnity: isGameShown => { }
            );
            return tcs.Task;
        }

        public async UniTask<RegistrationResult> Register(Dictionary<string, object>? innerParameters = null)
        {
            FacebookDetailsDto facebookDetailsDto;
            try
            {
                facebookDetailsDto = await GetFacebookDetailsAsync();
            }
            catch
            {
                return new RegistrationResult(RegistrationErrorCodes.ValidateProviderToken, null, null);
            }

            RegisterDto registerDto = new RegisterDto()
            {
                Login = "",
                Password = "",
                ProviderType = GetProviderType(),
                Details = JsonConvert.SerializeObject(facebookDetailsDto),
            };

            RequestModel model = RequestBuilder
                .Create()
                .SetPath(RouteInfo.REGISTER)
                .SetBody(registerDto)
                .SetRequestType(RequestType.Post)
                .SetTimeOut(TIME_OUT)
                .Build();

            RegisterResponse registerResponse = await _requestSender.MakeRequest<RegisterResponse>(model);
            if (registerResponse.RegisterErrorCodes != RegistrationErrorCodes.None
                || registerResponse.AccessToken == null
                || registerResponse.RefreshToken == null)
            {
                return new RegistrationResult(registerResponse.RegisterErrorCodes, null, null);
            }

            UserModel userModel = UserModel.FromJwt(registerResponse.AccessToken);
            return new RegistrationResult(RegistrationErrorCodes.None, userModel, registerResponse.RefreshToken);
        }

        public ProviderType GetProviderType()
        {
            return ProviderType.Facebook;
        }

        public async UniTask<LoginResult> Login(Dictionary<string, object>? innerParameters = null)
        {
            FacebookDetailsDto facebookDetailsDto;
            try
            {
                facebookDetailsDto = await GetFacebookDetailsAsync();
            }
            catch
            {
                return new LoginResult(LoginErrorCodes.NotValidArguments, null, null);
            }

            LoginDto loginDto = new LoginDto()
            {
                Login = "",
                Details = facebookDetailsDto,
                Password = "",
                LoginProvider = GetProviderType()
            };

            RequestModel model = RequestBuilder
                .Create()
                .SetPath(RouteInfo.LOGIN)
                .SetBody(loginDto)
                .SetRequestType(RequestType.Post)
                .SetTimeOut(TIME_OUT)
                .Build();

            LoginResponse response = await _requestSender.MakeRequest<LoginResponse>(model);

            if (response.LoginErrorCodes != LoginErrorCodes.None
                || response.AccessToken == null
                || response.RefreshToken == null)
            {
                return new LoginResult(response.LoginErrorCodes, null, null);
            }

            UserModel userModel = UserModel.FromJwt(response.AccessToken);
            return new LoginResult(LoginErrorCodes.None, userModel, response.RefreshToken);
        }

        public async UniTask<LinkResult> Link()
        {
            FacebookDetailsDto facebookDetailsDto;
            try
            {
                facebookDetailsDto = await GetFacebookDetailsAsync();
            }
            catch
            {
                return new LinkResult(LinkErrorCodes.LinkValidation);
            }

            LinkDto linkDto = new LinkDto()
            {
                ProviderType = GetProviderType(),
                Details = facebookDetailsDto,
            };

            RequestModel model = RequestBuilder
                .Create()
                .SetPath(RouteInfo.LINK)
                .SetBody(linkDto)
                .SetRequestType(RequestType.Post)
                .SetTimeOut(TIME_OUT)
                .Build();

            LinkResult response = await _requestSender.MakeRequest<LinkResult>(model);
            return response;
        }

        public async UniTask<UnLinkResult> UnLink()
        {
            RequestModel model = RequestBuilder
                .Create()
                .SetPath(RouteInfo.UNLINK)
                .AddParam("providerType", GetProviderType())
                .SetRequestType(RequestType.Post)
                .SetTimeOut(TIME_OUT)
                .Build();

            UnLinkResponse unLinkResponse = await _requestSender.MakeRequest<UnLinkResponse>(model);
            return new UnLinkResult(unLinkResponse.UnLinkResultCodes);
        }

        private async UniTask<FacebookDetailsDto> GetFacebookDetailsAsync()
        {
            string accessToken = await LoginAsync();
            return new FacebookDetailsDto { FacebookAccessToken = accessToken };
        }

        private UniTask<string> LoginAsync()
        {
            UniTaskCompletionSource<string> tcs = new UniTaskCompletionSource<string>();
            FB.LogInWithReadPermissions(READ_PERMISSIONS, result =>
            {
                if (result == null || result.Cancelled)
                {
                    tcs.TrySetException(new FacebookException("Facebook login cancelled"));
                    return;
                }

                if (!string.IsNullOrEmpty(result.Error))
                {
                    tcs.TrySetException(new FacebookException($"Facebook login error: {result.Error}"));
                    return;
                }

                tcs.TrySetResult(AccessToken.CurrentAccessToken.TokenString);
            });
            return tcs.Task;
        }
    }

#endif
}
