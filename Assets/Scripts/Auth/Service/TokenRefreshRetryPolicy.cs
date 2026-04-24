using System;
using Auth.Dto;
using Auth.Dto.Response;
using Auth.Model;
using Auth.Model.Results;
using Auth.Service.Interface;
using Auth.Utils;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;
using WebKit.Controller;
using WebKit.Decorator;
using WebKit.Model;

namespace Auth.Service
{
    /// <summary>
    /// Plugged into IRequestSender to transparently handle 401 responses:
    /// refreshes the token and updates the sender's decorator before retry.
    /// WebKit knows nothing about this logic.
    /// </summary>
    public class TokenRefreshRetryPolicy : IRetryPolicy
    {
        private const long UNAUTHORIZED_STATUS_CODE = 401;

        private readonly IUserInfoHolder _userInfoHolder;
        private readonly IRequestSender _requestSender;

        public TokenRefreshRetryPolicy(IUserInfoHolder userInfoHolder, IRequestSender requestSender)
        {
            _userInfoHolder = userInfoHolder;
            _requestSender = requestSender;
        }

        public bool ShouldHandle(UnityWebRequest failedRequest)
        {
            return failedRequest.responseCode == UNAUTHORIZED_STATUS_CODE;
        }

        public async UniTask<bool> PrepareRetryAsync()
        {
            try
            {
                string refreshToken = _userInfoHolder.GetRefreshToken();

                RequestModel requestModel = RequestBuilder.Create()
                    .SetPath(RouteInfo.REFRESH)
                    .SetRequestType(RequestType.Post)
                    .SetTimeOut(15)
                    .SetBody(new RefreshDto { RefreshToken = refreshToken })
                    .Build();

                RefreshResponse response = await _requestSender.MakeRequest<RefreshResponse>(requestModel);

                if (response.RefreshTokenCode != RefreshTokenCode.None
                    || response.RefreshToken == null
                    || response.AccessToken == null)
                {
                    return false;
                }

                _userInfoHolder.SetRefreshToken(response.RefreshToken);
                _userInfoHolder.SetUserModel(UserModel.FromJwt(response.AccessToken));

                AuthDecorator updatedDecorator =
                    new AuthDecorator(_requestSender.GetRequestDecorator(), response.AccessToken);
                _requestSender.SetDecorator(updatedDecorator);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
