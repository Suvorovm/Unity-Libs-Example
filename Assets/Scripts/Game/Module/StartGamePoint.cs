using System;
using System.Threading;
using Auth.Service.Interface;
using CGK.Snapshot.Service;
using Cysharp.Threading.Tasks;
using Game.Module.Snapshot;
using Game.TestWeb.Ui.Presenter;
using UiKit.Service;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using WebKit.Certificate;
using WebKit.Controller;
using WebKit.Decorator;

namespace Game.Module
{
    public class StartGamePoint : IAsyncStartable
    {
        private const string LOCAL_HOST = "http://localhost:7009/";
            
        [Inject]
        private IRequestSender _requestSender = null!;

        [Inject]
        private UIPresenterService _uiPresenterService = null!;

        [Inject]
        private IAuthService _authService = null!;
        
        [Inject]
        private SnapshotService<GameSnapshot> _snapshotService = null!;
        
        public async UniTask StartAsync(CancellationToken cancellation)
        {
            _uiPresenterService.ShowPresenter<RequestTestUiPresenter>();
            _requestSender.Init(LOCAL_HOST, new HttpsRequestDecorator(new CustomCertificateHandler()));
            try
            {
                TryLoadSnapshot();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
            try
            {
                await _authService.Init();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
        
        private void TryLoadSnapshot()
        {
            if (_snapshotService.HasValidSnapshot())
            {
                _snapshotService.LoadSnapshot();
            }
            else
            {
                _snapshotService.CreateDefaultSnapshot();
            }
        }

    }
}