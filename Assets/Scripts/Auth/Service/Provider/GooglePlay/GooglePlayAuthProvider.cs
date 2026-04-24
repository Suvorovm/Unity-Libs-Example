using System.Collections.Generic;
using Auth.Dto;
using Auth.Dto.Google;
using Auth.Dto.Response;
using Auth.Model;
using Auth.Model.Results;
using Auth.Utils;
using Cysharp.Threading.Tasks;
using WebKit.Controller;
using WebKit.Model;

#if AUTH_GOOGLE_PLAY
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using Newtonsoft.Json;
#endif

namespace Auth.Service.Provider.GooglePlay
{
#if AUTH_GOOGLE_PLAY

    public class GooglePlayAuthProvider : IAuthProvider
    {
        private const int TIME_OUT = 20;

        private readonly IRequestSender _requestSender;

        public GooglePlayAuthProvider(IRequestSender requestSender)
        {
            _requestSender = requestSender;
        }

        public UniTask Init()
        {
            PlayGamesPlatform.Activate();
            return UniTask.CompletedTask;
        }

        public async UniTask<RegistrationResult> Register(Dictionary<string, object>? innerParameters = null)
        {
            GoogleDetailsDto googleDetailsDto;
            try
            {
                googleDetailsDto = await GetGoogleDetailsAsync();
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
                Details = JsonConvert.SerializeObject(googleDetailsDto),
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
            return ProviderType.Google;
        }

        public async UniTask<LoginResult> Login(Dictionary<string, object>? innerParameters = null)
        {
            GoogleDetailsDto googleDetailsDto;
            try
            {
                googleDetailsDto = await GetGoogleDetailsAsync();
            }
            catch
            {
                return new LoginResult(LoginErrorCodes.NotValidArguments, null, null);
            }

            RequestModel model = RequestBuilder
                .Create()
                .SetPath(RouteInfo.LOGIN)
                .SetBody(googleDetailsDto)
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
            GoogleDetailsDto googleDetailsDto;
            try
            {
                googleDetailsDto = await GetGoogleDetailsAsync();
            }
            catch
            {
                return new LinkResult(LinkErrorCodes.LinkValidation);
            }

            LinkDto linkDto = new LinkDto()
            {
                ProviderType = GetProviderType(),
                Details = JsonConvert.SerializeObject(googleDetailsDto),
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

        private async UniTask<GoogleDetailsDto> GetGoogleDetailsAsync()
        {
            await AuthenticateAsync();
            string serverAuthCode = await RequestServerAuthCodeAsync();
            return new GoogleDetailsDto { ServerAuthCode = serverAuthCode };
        }

        private UniTask AuthenticateAsync()
        {
            if (PlayGamesPlatform.Instance.IsAuthenticated())
            {
                return UniTask.CompletedTask;
            }

            UniTaskCompletionSource tcs = new UniTaskCompletionSource();
            PlayGamesPlatform.Instance.ManuallyAuthenticate(status =>
            {
                if (status == SignInStatus.Success)
                {
                    tcs.TrySetResult();
                }
                else
                {
                    tcs.TrySetException(new GooglePlayException($"Play Games authentication failed: {status}"));
                }
            });
            return tcs.Task;
        }

        private UniTask<string> RequestServerAuthCodeAsync()
        {
            UniTaskCompletionSource<string> tcs = new UniTaskCompletionSource<string>();
            PlayGamesPlatform.Instance.RequestServerSideAccess(forceRefreshToken: true, callback: code =>
            {
                if (!string.IsNullOrEmpty(code))
                {
                    tcs.TrySetResult(code);
                }
                else
                {
                    tcs.TrySetException(new GooglePlayException("Failed to get server auth code from Play Games"));
                }
            });
            return tcs.Task;
        }
    }

#endif
}
