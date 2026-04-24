using System;
using Auth.Dto.Response;
using Auth.Model.Results;
using Auth.Service.Interface;
using CGK.Snapshot.Service;
using Cysharp.Threading.Tasks;
using Game.Module.Snapshot;
using Game.Overlay.Presenter;
using Game.TestAuth.Ui.View;
using Game.TestWeb.Ui.Presenter;
using UiKit.Presenter;
using UiKit.Service;
using UniRx;
using UnityEngine;
using VContainer;
using WebKit.Controller;
using WebKit.Model;

namespace Game.TestAuth.Ui.Presenter
{
    public class AuthPresenter : UiPresenter<AuthView>
    {
        [Inject]
        private IAuthService _authService = null!;

        [Inject]
        private UIPresenterService _presenterService = null!;

        [Inject]
        private SnapshotService<GameSnapshot> _snapshotService = null!;

        [Inject]
        private IRequestSender _requestSender = null!;

        public AuthPresenter(AuthView uiView) : base(uiView)
        {
            uiView.OnAuthButtonClick
                .Subscribe(_ => OnAuthButtonClick().Forget())
                .AddTo(Disposables);

            uiView.OnUserExists
                .Subscribe(_ => OnUserExistsClick().Forget())
                .AddTo(Disposables);

            uiView.OnBackButtonClick
                .Subscribe(_ =>
                {
                    _presenterService.HidePresenter<AuthPresenter>();
                    _presenterService.ShowPresenter<RequestTestUiPresenter>();
                })
                .AddTo(Disposables);

            uiView.OnLinkButtonClick
                .Subscribe(_ => OnLinkAccountClick().Forget())
                .AddTo(Disposables);

            uiView.OnUnLinkButtonClick
                .Subscribe(_ => OnUnlinkButtonClick().Forget())
                .AddTo(Disposables);

            uiView.OnLogoutButtonClick
                .Subscribe(_ => OnLogoutButtonClick().Forget())
                .AddTo(Disposables);
        }
        public override void Show(params object[] showParameters)
        {
            base.Show(showParameters);
            UpdateUserInfo();
        }
        private async UniTask OnUserExistsClick()
        {
            RequestModel requestModel = RequestBuilder.Create()
                .SetPath("user/exists")
                .SetRequestType(RequestType.Get)
                .SetTimeOut(1)
                .Build();

            try
            {
                UserExistsResponse existsResponse = await _requestSender.MakeRequest<UserExistsResponse>(requestModel);
                Debug.Log($"exists {existsResponse.Success}");
            }
            catch (Exception e)
            {
                Debug.LogWarning(e);
            }
        }
        private async UniTaskVoid OnUnlinkButtonClick()
        {
            var overlayPresenter = (OverlayPresenter) _presenterService.ShowPresenter<OverlayPresenter>();
            ProviderType providerType = Enum.Parse<ProviderType>(UiView.CurrentValue);
            UnLinkResultCodes unLinkResultCodes = await _authService.UnLinkAccount(providerType);
            await overlayPresenter.WaitPressOkay(unLinkResultCodes.ToString());
            _snapshotService.CreateSnapshot();
            UpdateUserInfo();
        }
        private async UniTaskVoid OnLinkAccountClick()
        {
            var overlayPresenter = (OverlayPresenter) _presenterService.ShowPresenter<OverlayPresenter>();
            ProviderType providerType = Enum.Parse<ProviderType>(UiView.CurrentValue);
            LinkErrorCodes linkErrorCodes = await _authService.LinkAccount(providerType);
            Debug.LogWarning($"{linkErrorCodes.ToString()}");
            await overlayPresenter.WaitPressOkay(linkErrorCodes.ToString());
            _snapshotService.CreateSnapshot();
            UpdateUserInfo();
        }
        private async UniTaskVoid OnLogoutButtonClick()
        {
            var overlayPresenter = (OverlayPresenter) _presenterService.ShowPresenter<OverlayPresenter>();
            LogoutResult logoutResult = await _authService.Logout();
            await overlayPresenter.WaitPressOkay(logoutResult.ToString());
            UpdateUserInfo();
        }

        private async UniTaskVoid OnAuthButtonClick()
        {
            var overlayPresenter = (OverlayPresenter) _presenterService.ShowPresenter<OverlayPresenter>();
            ProviderType providerType = Enum.Parse<ProviderType>(UiView.CurrentValue);
            AuthResult authResult = await _authService.Authenticate(providerType);
            await overlayPresenter.WaitPressOkay(authResult.Error.ToString());
            _snapshotService.CreateSnapshot();
            UpdateUserInfo();
        }

        private void UpdateUserInfo()
        {
            if (!_authService.HasUser())
            {
                UiView.SetUserInfo("Auth not Completed");
                return;
            }

            UiView.SetUserInfo(_authService.GetUser().ToString());
        }
    }
}