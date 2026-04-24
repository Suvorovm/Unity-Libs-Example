using System;
using System.Collections.Generic;
using System.Linq;
using Auth.Descriptor;
using Auth.Dto;
using Auth.Dto.Google;
using Auth.Dto.Response;
using Auth.Model;
using Auth.Model.Results;
using Auth.Utils;
using Auth.Utils.DeepLink;
using Cysharp.Threading.Tasks;
using UnityEngine;
using WebKit.Controller;
using WebKit.Model;
using Newtonsoft.Json;


namespace Auth.Service.Provider.Google
{
#if AUTH_GOOGLE

    public class GoogleAuthProvider : IAuthProvider
    {
        private const int TIME_OUT = 20;

        private const string REDIRECT_URI = "redirectUri";
        private const string WEB_CLIENT_ID = "webClientId";

        private const string QUERY_PARAM_CODE = "code";
        private const string QUERY_PARAM_STATE = "state";
        private const string QUERY_PARAM_ERROR = "error";

        private readonly IDeepLinkProvider _deepLinkProvider;
        private readonly string _webClientId;
        private readonly string _redirectUri;
        private readonly IRequestSender _requestSender;

        private string? _expectedState;
        private string? _codeVerifier;

        public GoogleAuthProvider(IDeepLinkProvider deepLinkProvider, ParamDescriptor[] paramDescriptors,
            IRequestSender requestSender)
        {
            _deepLinkProvider = deepLinkProvider;
            _requestSender = requestSender;
            _webClientId = paramDescriptors.First(d => d.Key == WEB_CLIENT_ID).Value;
            _redirectUri = paramDescriptors.First(d => d.Key == REDIRECT_URI).Value;
        }
        public UniTask Init()
        {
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
            catch(Exception e)
            {
#if UNITY_EDITOR
                Debug.LogError(e);
#endif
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
            
            var unLinkResponse = await _requestSender.MakeRequest<UnLinkResponse>(model);
            return new UnLinkResult(unLinkResponse.UnLinkResultCodes);
        }

        private async UniTask<GoogleDetailsDto> GetGoogleDetailsAsync()
        {
            _codeVerifier = PkceHelper.GenerateCodeVerifier();
            _expectedState = Guid.NewGuid().ToString("N");

            string codeChallenge = PkceHelper.GenerateCodeChallenge(_codeVerifier);
            string authUrl = BuildAuthUrl(codeChallenge, _expectedState);
            try
            {
                string deepLinkResult = await _deepLinkProvider.StartDeepLink(authUrl);
                DeepLinkResult linkResult = GetDeepLinkResult(deepLinkResult);
                return new GoogleDetailsDto { ServerAuthCode = linkResult.Code };
            }
            finally
            {
                _expectedState = null;
                _codeVerifier = null;
            }
        }

        private string BuildAuthUrl(string codeChallenge, string state)
        {
            return "https://accounts.google.com/o/oauth2/v2/auth"
                   + $"?client_id={_webClientId}"
                   + $"&redirect_uri={Uri.EscapeDataString(_redirectUri)}"
                   + "&response_type=code"
                   + "&scope=openid%20email%20profile"
                   + "&access_type=offline" // нужен для получения refresh_token на сервере
                   + "&prompt=consent" // гарантирует получение refresh_token
                   + "&code_challenge_method=S256"
                   + $"&code_challenge={codeChallenge}"
                   + $"&state={state}";
        }

        private DeepLinkResult GetDeepLinkResult(string url)
        {
            var deepLinkResult = ParseDeepLinkResult(url);

            if (!string.IsNullOrEmpty(deepLinkResult.Error))
            {
                throw new GoogleException($"OAuth error: {deepLinkResult.Error}");
            }

            if (deepLinkResult.State != _expectedState)
            {
                throw new GoogleException("Invalid OAuth state — possible CSRF attack");

            }

            if (string.IsNullOrEmpty(deepLinkResult.Code))
            {
                throw new GoogleException("Authorization code is missing in callback");
            }

            return deepLinkResult;
        }

        private DeepLinkResult ParseDeepLinkResult(string deepLink)
        {
            Uri uri = new Uri(deepLink);
            string query = uri.Query.TrimStart('?');

            string? code = null;
            string? state = null;
            string? error = null;

            foreach (string part in query.Split('&'))
            {
                string[] keyValue = part.Split('=');
                if (keyValue.Length != 2)
                {
                    continue;
                }

                string key = keyValue[0];
                string value = Uri.UnescapeDataString(keyValue[1]);

                if (key == QUERY_PARAM_CODE)
                {
                    code = value;
                }
                else if (key == QUERY_PARAM_STATE)
                {
                    state = value;
                }
                else if (key == QUERY_PARAM_ERROR)
                {
                    error = value;
                }
            }

            return new DeepLinkResult(code, state, error);
        }

        private record DeepLinkResult(string? Code, string? State, string? Error);
    }
#endif
}