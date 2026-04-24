using System;
using UiKit.View;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Game.TestWeb.Ui.View
{
    public class RequestTestUiView : UiView
    {
        [SerializeField]
        private Button _postRequestButton = null!;

        [SerializeField]
        private Button _getRequestButton = null!;

        [SerializeField]
        private Button _getWithError = null!;

        [SerializeField]
        private Button _postRequestWithBody = null!;

        [SerializeField]
        private Button _getRequestFromBody = null!;

        [SerializeField]
        private Button _authMove = null!;

        public IObservable<Unit> OnPostRequestButtonClick => _postRequestButton.OnClickAsObservable();
        public IObservable<Unit> OnGetRequestButtonClick => _getRequestButton.OnClickAsObservable();
        public IObservable<Unit> OnPostRequestWithBody => _postRequestWithBody.OnClickAsObservable();
        public IObservable<Unit> OnGetRequestFromBody => _getRequestFromBody.OnClickAsObservable();
        public IObservable<Unit> OnAuthButtonClick => _authMove.OnClickAsObservable();
        public IObservable<Unit> OnGetWithError => _getWithError.OnClickAsObservable();
    }
}