using System;
using System.Collections.Generic;
using Auth.Model;
using Auth.Model.Results;
using TMPro;
using UiKit.View;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Game.TestAuth.Ui.View
{
    public class AuthView : UiView
    {
        [SerializeField]
        private Button _authButton = null!;

        [SerializeField]
        private Button _buttonLink = null!;

        [SerializeField]
        private Button _buttonUnLink = null!;

        [SerializeField]
        private Button _backButton = null!;

        [SerializeField]
        private Button _existsUser = null!;

        [SerializeField]
        private Button _logoutButton = null!;

        [SerializeField]
        private TMP_Dropdown _dropdown = null!;

        [SerializeField]
        private TMP_Text _userInfo = null!;

        public IObservable<Unit> OnAuthButtonClick => _authButton.OnClickAsObservable();

        public IObservable<Unit> OnLinkButtonClick => _buttonLink.OnClickAsObservable();

        public IObservable<Unit> OnUnLinkButtonClick => _buttonUnLink.OnClickAsObservable();

        public IObservable<Unit> OnBackButtonClick => _backButton.OnClickAsObservable();

        public IObservable<Unit> OnUserExists => _existsUser.OnClickAsObservable();

        public IObservable<Unit> OnLogoutButtonClick => _logoutButton.OnClickAsObservable();

        public string CurrentValue => _dropdown.options[_dropdown.value].text;

        public void SetUserInfo(string info)
        {
            _userInfo.text = info;
        }

        private void Awake()
        {
            var options = new List<TMP_Dropdown.OptionData>();
            foreach (string name in Enum.GetNames(typeof(ProviderType)))
            {
                options.Add(new TMP_Dropdown.OptionData(name));
            }

            _dropdown.options = options;
        }
    }
}