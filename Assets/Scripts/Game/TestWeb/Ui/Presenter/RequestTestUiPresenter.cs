using System;
using Cysharp.Threading.Tasks;
using Game.TestAuth.Ui.Presenter;
using Game.TestWeb.Dto;
using Game.TestWeb.Ui.View;
using UiKit.Presenter;
using UiKit.Service;
using UniRx;
using UnityEngine;
using WebKit.Controller;
using WebKit.Model;

namespace Game.TestWeb.Ui.Presenter
{
    public class RequestTestUiPresenter : UiPresenter<RequestTestUiView>
    {
        private readonly IRequestSender _requestSender;
        private readonly UIPresenterService _uiPresenterService;

        public RequestTestUiPresenter(RequestTestUiView uiView, IRequestSender requestSender,
            UIPresenterService uiPresenterService) : base(uiView)
        {
            _uiPresenterService = uiPresenterService;
            _requestSender = requestSender;
            uiView.OnGetRequestButtonClick
                .Subscribe(_ => OnGetRequestClick().Forget())
                .AddTo(Disposables);

            uiView.OnAuthButtonClick
                .Subscribe(_ => GoToAuthPresenter())
                .AddTo(Disposables);

            uiView.OnGetRequestFromBody
                .Subscribe(_ => OnGetRequestFromBody().Forget())
                .AddTo(Disposables);

            uiView.OnPostRequestButtonClick
                .Subscribe(_ => OnPostRequestButtonClick().Forget())
                .AddTo(Disposables);

            uiView.OnPostRequestWithBody
                .Subscribe(_ => OnPostRequestWithBodyButtonClick().Forget())
                .AddTo(Disposables);

            uiView.OnGetWithError
                .Subscribe(_ => OnGetWithError().Forget())
                .AddTo(Disposables);
        }
        private void GoToAuthPresenter()
        {
            _uiPresenterService.HidePresenter<RequestTestUiPresenter>();
            _uiPresenterService.ShowPresenter<AuthPresenter>();
        }
        private async UniTask OnGetWithError()
        {
            RequestModel request = RequestBuilder.Create()
                .SetPath("api/withParamError")
                .AddParam("testParam", "paramValue")
                .SetRequestType(RequestType.Get)
                .SetTimeOut(5)
                .Build();

            try
            {
                await _requestSender.MakeRequest(request);
                Debug.Log("OnGetRequestClick");
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        private async UniTask OnPostRequestWithBodyButtonClick()
        {
            TestFromBodyDto testFromBodyDto = new TestFromBodyDto()
            {
                TestData = "TestFromUnity"
            };
            RequestModel request = RequestBuilder.Create()
                .SetPath("api/postWithOwnBody")
                .AddParam("testParam", "paramValue")
                .SetRequestType(RequestType.Post)
                .SetBody(testFromBodyDto)
                .SetTimeOut(5)
                .Build();

            try
            {
                TestFromBodyDto fromBodyDto = await _requestSender.MakeRequest<TestFromBodyDto>(request);
                Debug.Log($"OnPostRequestButtonClick. Dto {fromBodyDto.TestData}");
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
        private async UniTask OnPostRequestButtonClick()
        {
            RequestModel request = RequestBuilder.Create()
                .SetPath("api/postWithOutBody")
                .AddParam("testParam", "paramValue")
                .SetRequestType(RequestType.Post)
                .SetTimeOut(5)
                .Build();

            try
            {
                TestFromBodyDto fromBodyDto = await _requestSender.MakeRequest<TestFromBodyDto>(request);
                Debug.Log($"OnPostRequestButtonClick. Dto {fromBodyDto.TestData}");
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
        private async UniTask OnGetRequestFromBody()
        {
            RequestModel request = RequestBuilder.Create()
                .SetPath("api/fromBody")
                .AddParam("testParam", "paramValue")
                .SetRequestType(RequestType.Get)
                .SetTimeOut(5)
                .Build();

            try
            {
                TestFromBodyDto fromBodyDto = await _requestSender.MakeRequest<TestFromBodyDto>(request);
                Debug.Log($"OnGetRequestClick. Dto data{fromBodyDto.TestData}");
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
        private async UniTask OnGetRequestClick()
        {
            RequestModel request = RequestBuilder.Create()
                .SetPath("api/withParam")
                .AddParam("testParam", "paramValue")
                .SetRequestType(RequestType.Get)
                .SetTimeOut(5)
                .Build();

            try
            {
                await _requestSender.MakeRequest(request);
                Debug.Log("OnGetRequestClick");
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
    }
}