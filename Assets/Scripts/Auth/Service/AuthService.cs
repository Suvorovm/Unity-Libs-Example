using System;
using System.Collections.Generic;
using System.Linq;
using Auth.Dto;
using Auth.Dto.Response;
using Auth.Model;
using Auth.Model.Results;
using Auth.Service.Interface;
using Auth.Service.Provider;
using Auth.Utils;
using Cysharp.Threading.Tasks;
using WebKit.Controller;
using WebKit.Decorator;
using WebKit.Model;

namespace Auth.Service
{
    public class AuthService : IAuthService
    {
        private readonly Dictionary<ProviderType, IAuthProvider> _authProviders;
        private readonly IUserInfoHolder _userInfoHolder;
        private readonly IRequestSender _requestSender;

        public AuthService(IEnumerable<IAuthProvider> authProviders, IUserInfoHolder userInfoHolder,
            IRequestSender requestSender)
        {
            _authProviders = authProviders.ToDictionary(d => d.GetProviderType());
            _userInfoHolder = userInfoHolder;
            _requestSender = requestSender;

            _requestSender.AddRetryPolicy(new TokenRefreshRetryPolicy(userInfoHolder, requestSender));
        }

        public async UniTask Init()
        {
            try
            {
                List<UniTask> tasks = new List<UniTask>();
                foreach (var authProvider in _authProviders)
                {
                    tasks.Add(authProvider.Value.Init());
                }

                await UniTask.WhenAll(tasks);
            }
            catch (Exception e)
            {
                throw new AuthException.AuthException(e.Message);
            }
        }
        public UserModel GetUser()
        {
            return _userInfoHolder.GetUserModel();
        }
        public bool HasUser()
        {
            return _userInfoHolder.HasInfo();
        }

        public async UniTask<LinkErrorCodes> LinkAccount(ProviderType providerType)
        {
            try
            {
                LinkResult linkResult = await _authProviders[providerType].Link();
                if (linkResult.LinkErrorCodes != LinkErrorCodes.None)
                {
                    return linkResult.LinkErrorCodes;
                }

                UserModel userModel = _userInfoHolder.GetUserModel();
                userModel.ProviderTypes.Add(providerType);
                _userInfoHolder.SetUserModel(userModel);
                return LinkErrorCodes.None;
            }
            catch (Exception)
            {
                return LinkErrorCodes.UnhandledError;
            }
        }

        public async UniTask<UnLinkResultCodes> UnLinkAccount(ProviderType providerType)
        {
            try
            {
                UnLinkResult resultCodes = await _authProviders[providerType].UnLink();
                if (resultCodes.UnLinkResultCodes != UnLinkResultCodes.None)
                {
                    return resultCodes.UnLinkResultCodes;
                }

                UserModel userModel = _userInfoHolder.GetUserModel();
                userModel.ProviderTypes.Remove(providerType);
                return UnLinkResultCodes.None;
            }
            catch (Exception)
            {
                return UnLinkResultCodes.UnhandledError;
            }
        }

        public async UniTask<LogoutResult> Logout()
        {
            if (!_userInfoHolder.HasCredentials())
            {
                return LogoutResult.NoLogged;
            }

            LogoutDto logoutDto = new LogoutDto()
            {
                RefreshToken = _userInfoHolder.GetRefreshToken()
            };
            RequestModel requestModel = RequestBuilder.Create()
                .SetPath(RouteInfo.LOGOUT)
                .SetRequestType(RequestType.Patch)
                .SetTimeOut(15)
                .SetBody(logoutDto)
                .SetMaxRetryCount(4)
                .Build();
            _userInfoHolder.ClearInfo();
            try
            {
                LogoutResponse logoutResponse = await _requestSender.MakeRequest<LogoutResponse>(requestModel);
                return logoutResponse.LogoutSuccess;
            }
            catch (Exception e)
            {
                return LogoutResult.UnHandle;
            }
        }

        public async UniTask<AuthResult> Authenticate(
            ProviderType providerType,
            Dictionary<string, object>? parameters = null)
        {
            try
            {
                AuthFlowResult? authData = _userInfoHolder.HasCredentials()
                    ? await AuthenticateExistingUser(providerType)
                    : await AuthenticateNewUser(providerType, parameters);

                if (authData.Result != null)
                {
                    return authData.Result;
                }

                _userInfoHolder.SetRefreshToken(authData.RefreshToken);
                _userInfoHolder.SetUserModel(authData.UserModel);
                SetDecorator(authData);

                return new AuthResult(authData.UserModel, authData.IsNewUser, AuthErrorCode.None);
            }
            catch (Exception)
            {
                return new AuthResult(null, false, AuthErrorCode.UnhandledError);
            }
        }
        private void SetDecorator(AuthFlowResult authData)
        {
            AuthDecorator authDecorator =
                new AuthDecorator(_requestSender.GetRequestDecorator(), authData.AccessToken);
            _requestSender.SetDecorator(authDecorator);
        }

        private async UniTask<AuthFlowResult> AuthenticateExistingUser(ProviderType providerType)
        {
            var refreshResult = await TryRotateToken();

            if (refreshResult.RefreshTokenCode == RefreshTokenCode.None)
            {
                return AuthFlowResult.Success(
                    refreshResult.RefreshToken!,
                    refreshResult.UserModel!.AccessToken, refreshResult.UserModel!,
                    false);
            }

            return await LoginExistingUser(providerType);
        }

        private async UniTask<AuthFlowResult> LoginExistingUser(ProviderType providerType)
        {
            var loginResult = await _authProviders[providerType].Login();

            if (loginResult.LoginErrorCodes != LoginErrorCodes.None || loginResult.UserModel == null)
            {
                return AuthFlowResult.Fail(
                    new AuthResult(null, false,
                        loginResult.LoginErrorCodes.MapFromLoginCode()));
            }

            return AuthFlowResult.Success(
                loginResult.RefreshToken!,
                loginResult.UserModel!.AccessToken,
                loginResult.UserModel!,
                false);
        }

        private async UniTask<AuthFlowResult> AuthenticateNewUser(
            ProviderType providerType,
            Dictionary<string, object>? parameters)
        {
            var loginResult = await _authProviders[providerType].Login(parameters);

            if (loginResult.LoginErrorCodes == LoginErrorCodes.None)
            {
                return AuthFlowResult.Success(
                    loginResult.RefreshToken!,
                    loginResult.UserModel!.AccessToken,
                    loginResult.UserModel!,
                    false);
            }

            return await RegisterNewUser(providerType, parameters);
        }

        private async UniTask<AuthFlowResult> RegisterNewUser(
            ProviderType providerType,
            Dictionary<string, object>? parameters)
        {
            var registerResult = await _authProviders[providerType].Register(parameters);

            if (registerResult.RegistrationErrorCodes != RegistrationErrorCodes.None)
            {
                return AuthFlowResult.Fail(
                    new AuthResult(null, false,
                        registerResult.RegistrationErrorCodes.MapToAuthErrorCode()));
            }

            return AuthFlowResult.Success(
                registerResult.RefreshToken!,
                registerResult.UserModel!.AccessToken,
                registerResult.UserModel!,
                true);
        }

        private async UniTask<RefreshResult> TryRotateToken()
        {
            string refreshToken = _userInfoHolder.GetRefreshToken();
            RefreshDto refreshDto = new RefreshDto()
            {
                RefreshToken = refreshToken
            };

            RequestModel requestModel = RequestBuilder.Create()
                .SetPath(RouteInfo.REFRESH)
                .SetRequestType(RequestType.Post)
                .SetTimeOut(15)
                .SetBody(refreshDto)
                .Build();

            RefreshResponse refreshResponse = await _requestSender.MakeRequest<RefreshResponse>(requestModel);
            if (refreshResponse.RefreshTokenCode != RefreshTokenCode.None || refreshResponse.RefreshToken == null ||
                refreshResponse.AccessToken == null)
            {
                return new RefreshResult(null, null, refreshResponse.RefreshTokenCode);
            }

            UserModel userModel = UserModel.FromJwt(refreshResponse.AccessToken);
            return new RefreshResult(refreshResponse.RefreshToken, userModel, RefreshTokenCode.None);
        }

        private class AuthFlowResult
        {
            public string RefreshToken { get; private set; } = null!;

            public string AccessToken { get; private set; } = null!;
            public UserModel UserModel { get; private set; } = null!;
            public bool IsNewUser { get; private set; }
            public AuthResult? Result { get; private set; }

            public static AuthFlowResult Success(string refreshToken, string accessToken, UserModel user, bool isNew)
                => new AuthFlowResult
                {
                    RefreshToken = refreshToken,
                    UserModel = user,
                    IsNewUser = isNew,
                    AccessToken = accessToken
                };

            public static AuthFlowResult Fail(AuthResult result)
                => new AuthFlowResult
                {
                    Result = result
                };
        }

        private record RefreshResult(string? RefreshToken, UserModel? UserModel, RefreshTokenCode RefreshTokenCode);
    }
}