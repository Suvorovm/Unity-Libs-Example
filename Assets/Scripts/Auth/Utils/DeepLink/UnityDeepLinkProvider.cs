using Cysharp.Threading.Tasks;
using System;
using System.Threading.Tasks;
using UnityEngine;

namespace Auth.Utils.DeepLink
{
    public class UnityDeepLinkProvider : IDeepLinkProvider
    {
        private TaskCompletionSource<string> _taskCompletionSource;
        
        public async UniTask<string> StartDeepLink(string url)
        {
            _taskCompletionSource = new TaskCompletionSource<string>();
            Application.deepLinkActivated += OnDeepLinkActivated;
            Application.OpenURL(url);
            return await _taskCompletionSource.Task;
        }
        private void OnDeepLinkActivated(string result)
        {
            Application.deepLinkActivated -= OnDeepLinkActivated;
            _taskCompletionSource.SetResult(result);
        }
    }
}