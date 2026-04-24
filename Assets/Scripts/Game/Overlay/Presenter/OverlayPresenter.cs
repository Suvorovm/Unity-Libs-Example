using Cysharp.Threading.Tasks;
using Game.Overlay.View;
using UiKit.Presenter;
using UiKit.Service;
using UniRx;
using VContainer;

namespace Game.Overlay.Presenter
{
    public class OverlayPresenter : UiPresenter<OverlayView>
    {
        [Inject]
        private UIPresenterService _uiPresenterService = null!;

        public OverlayPresenter(OverlayView uiView) : base(uiView)
        {
        }

        public override void Show()
        {
            base.Show();
            UiView.ShowLoading();
        }

        public async UniTask WaitPressOkay(string error)
        {
            UiView.ShowResult(error);

            await UiView.OnButtonClick.First();
            _uiPresenterService.HidePresenter<OverlayPresenter>();
        }
    }
}
