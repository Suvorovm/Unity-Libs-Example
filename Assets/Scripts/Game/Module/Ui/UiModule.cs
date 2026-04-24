using Game.Module.IoChain;
using Game.Overlay.Presenter;
using Game.Overlay.View;
using Game.TestAuth.Ui.Presenter;
using Game.TestAuth.Ui.View;
using Game.TestWeb.Ui.Presenter;
using Game.TestWeb.Ui.View;
using UiKit.Service;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Module.Ui
{
    public class UiModule : MonoBehaviour, IChainModule
    {
        [SerializeField]
        private RequestTestUiView _requestTestUiView = null!;

        [SerializeField]
        private AuthView _authView = null!;

        [SerializeField]
        private OverlayView _overlayView = null!;
        
        public void Init(IContainerBuilder builder)
        {
            builder.RegisterComponent(_requestTestUiView);
            builder.RegisterComponent(_authView);
            builder.RegisterComponent(_overlayView);

            builder.Register<OverlayPresenter>(Lifetime.Singleton);
            builder.Register<RequestTestUiPresenter>(Lifetime.Singleton);
            builder.Register<UIPresenterService>(Lifetime.Singleton);
            builder.Register<AuthPresenter>(Lifetime.Singleton);
            builder.Register<UiPresenterResolver>(Lifetime.Singleton).AsImplementedInterfaces();
        }
    }
}