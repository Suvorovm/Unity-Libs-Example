using System;
using TMPro;
using UiKit.View;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Overlay.View
{
    public class OverlayView : UiView
    {
        [SerializeField]
        private TMP_Text _errorMessage = null!;

        [SerializeField]
        private Button _okButtonClick = null!;

        [SerializeField]
        private GameObject _loadingIndicator = null!;

        public IObservable<Unit> OnButtonClick => _okButtonClick.OnClickAsObservable();

        public void ShowLoading()
        {
            _loadingIndicator.SetActive(true);
            _okButtonClick.gameObject.SetActive(false);
            _errorMessage.gameObject.SetActive(false);
        }

        public void ShowResult(string text)
        {
            _loadingIndicator.SetActive(false);
            _errorMessage.text = text;
            _errorMessage.gameObject.SetActive(true);
            _okButtonClick.gameObject.SetActive(true);
        }
    }
}
