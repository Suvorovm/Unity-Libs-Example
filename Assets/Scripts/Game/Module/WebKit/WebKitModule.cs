using Game.Module.IoChain;
using VContainer;
using WebKit.Controller;

namespace Game.Module.WebKit
{
    public class WebKitModule : IChainModule
    {
        public void Init(IContainerBuilder builder)
        {
            builder.Register<UnityWebRequestSender>(Lifetime.Singleton).As<IRequestSender>();
        }
    }
}