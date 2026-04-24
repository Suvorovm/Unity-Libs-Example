using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Auth.Descriptor;
using Auth.Dto;
using Auth.Dto.Response;
using Auth.Model;
using Auth.Model.Results;
using Auth.Utils;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using WebKit.Controller;
using WebKit.Model;
using SystemInfo = UnityEngine.Device.SystemInfo;

namespace Auth.Service.Provider
{
    public class DeviceAuthProvider : IAuthProvider
    {
        private const string AUTH_HASH_SALT = "authSalt";
        private const int TIME_OUT = 20;

        private readonly IRequestSender _requestSender;

        private readonly string _authSalt;

        public DeviceAuthProvider(IRequestSender requestSender, ParamDescriptor[] paramDescriptors)
        {
            ParamDescriptor descriptor = paramDescriptors.First(d => d.Key == AUTH_HASH_SALT);
            _authSalt = descriptor.Value;
            _requestSender = requestSender;
        }
        public UniTask Init()
        {
            return UniTask.CompletedTask;
        }
        public async UniTask<RegistrationResult> Register(Dictionary<string, object>? innerParameters = null)
        {
            string deviceHash = GetDeviceHash();

            RegisterDto registerDto = new RegisterDto()
            {
                Login = deviceHash,
                Password = deviceHash,
                ProviderType = GetProviderType(),
                Details = GetDetails(),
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
            return ProviderType.Device;
        }
        public async UniTask<LoginResult> Login(Dictionary<string, object>? innerParameters = null)
        {
            string deviceHash = GetDeviceHash();
            LoginDto loginDto = new LoginDto()
            {
                Login = deviceHash,
                Details = GetDetails(),
                Password = deviceHash,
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
            LinkDto linkDto = new LinkDto()
            {
                ProviderType = GetProviderType(),
                Details = GetDetails(),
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
                .SetRequestType(RequestType.Post)
                .SetTimeOut(TIME_OUT)
                .AddParam("providerType", GetProviderType())
                .Build();

            var unLinkResponse = await _requestSender.MakeRequest<UnLinkResponse>(model);
            return new UnLinkResult(unLinkResponse.UnLinkResultCodes);
        }

        private string GetDeviceHash()
        {
            string deviceId = SystemInfo.deviceUniqueIdentifier;
            using SHA256 sha = SHA256.Create();
            byte[] hashBytes = sha.ComputeHash(Encoding.UTF8.GetBytes(deviceId + _authSalt));
            return Convert.ToBase64String(hashBytes);
        }

        private object GetDetails()
        {
            string deviceModel = SystemInfo.deviceModel;
            string deviceName = SystemInfo.deviceName;
            string deviceType = SystemInfo.deviceType.ToString();
            string operatingSystem = SystemInfo.operatingSystem;
            DeviceDetails deviceDetails = new DeviceDetails(deviceModel, deviceName, deviceType, operatingSystem);
            return deviceDetails;
        }

        [Serializable]
        private class DeviceDetails
        {
            [UsedImplicitly]
            public string DeviceModel;

            [UsedImplicitly]
            public string DeviceName;

            [UsedImplicitly]
            public string DeviceType;

            [UsedImplicitly]
            public string OperationSystem;
            public DeviceDetails(string deviceModel, string deviceName, string deviceType, string operationSystem)
            {
                DeviceModel = deviceModel;
                DeviceName = deviceName;
                DeviceType = deviceType;
                OperationSystem = operationSystem;
            }
        }
    }
}