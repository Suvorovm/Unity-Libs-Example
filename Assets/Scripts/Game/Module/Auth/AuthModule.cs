using System.Linq;
using Auth.Descriptor;
using Auth.Encryption;
using Auth.Encryption.Interface;
using Auth.Model.Results;
using Auth.Service;
using Auth.Service.Interface;
using Auth.Service.Provider;
using Auth.Service.Provider.Google;
using Auth.Service.Provider.Facebook;
using Auth.Service.Provider.GooglePlay;
using Auth.Utils.DeepLink;
using CGK.Descriptor.Service;
using CGK.Snapshot.Service;
using Game.Module.IoChain;
using VContainer;
using WebKit.Controller;

namespace Game.Module.Auth
{
    public class AuthModule : IChainModule
    {
        public void Init(IContainerBuilder builder)
        {
            builder.Register<AuthService>(Lifetime.Singleton).As<IAuthService>();
            builder.Register<DeviceAuthProvider>(OnDeviceAuthProviderResolved, Lifetime.Singleton).As<IAuthProvider>();
#if AUTH_GOOGLE_PLAY
            builder.Register<GooglePlayAuthProvider>(OnGooglePlayAuthProviderResolved, Lifetime.Singleton).As<IAuthProvider>();
#endif
#if AUTH_FACEBOOK
            builder.Register<FacebookAuthProvider>(OnFacebookAuthProviderResolved, Lifetime.Singleton).As<IAuthProvider>();
#endif
            builder.Register<DeviceKeyProvider>(Lifetime.Singleton).As<IKeyProvider>();
            builder.Register<AesTokenEncryptor>(Lifetime.Singleton).As<ITokenEncryptor>();
            builder.Register<UserInfoService>(Lifetime.Singleton).As<IUserInfoHolder>().As<ISnapshotService>().AsSelf();
            builder.Register<UnityDeepLinkProvider>(Lifetime.Singleton).As<IDeepLinkProvider>();
        }
        

#if AUTH_FACEBOOK
        private FacebookAuthProvider OnFacebookAuthProviderResolved(IObjectResolver objectResolver)
        {
            IRequestSender sender = objectResolver.Resolve<IRequestSender>();
            return new FacebookAuthProvider(sender);
        }
#endif
#if AUTH_GOOGLE_PLAY
        private GooglePlayAuthProvider OnGooglePlayAuthProviderResolved(IObjectResolver objectResolver)
        {
            IRequestSender sender = objectResolver.Resolve<IRequestSender>();
            return new GooglePlayAuthProvider(sender);
        }
#endif
        private DeviceAuthProvider OnDeviceAuthProviderResolved(IObjectResolver objectResolver)
        {
            DescriptorHolder descriptorHolder = objectResolver.Resolve<DescriptorHolder>();
            var requestSender = objectResolver.Resolve<IRequestSender>();
            AuthDescriptor authDescriptor = descriptorHolder.GetDescriptor<AuthDescriptor>();
            ProviderDescriptor descriptor =
                authDescriptor.ProviderDescriptors.First(d => d.ProviderType == ProviderType.Device);
            return new DeviceAuthProvider(requestSender, descriptor.ParamDescriptors);
        }
    }
}