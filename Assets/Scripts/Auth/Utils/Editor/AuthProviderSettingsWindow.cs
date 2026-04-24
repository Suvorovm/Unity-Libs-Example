using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace Auth.Utils.Editor
{
    public class AuthProviderSettingsWindow : EditorWindow
    {
        private const string DEFINE_GOOGLE = "AUTH_GOOGLE";
        private const string DEFINE_GOOGLE_PLAY = "AUTH_GOOGLE_PLAY";
        private const string DEFINE_APPLE = "AUTH_APPLE";
        private const string DEFINE_FACEBOOK = "AUTH_FACEBOOK";

        private bool _google;
        private bool _apple;
        private bool _facebook;
        private bool _googlePlay;

        [MenuItem("Auth/Provider Settings")]
        public static void Open()
        {
            var window = GetWindow<AuthProviderSettingsWindow>("Auth Providers");
            window.minSize = new Vector2(300, 130);
            window.LoadState();
        }

        private void OnEnable() => LoadState();

        private void OnGUI()
        {
            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField("Enabled Auth Providers", EditorStyles.boldLabel);
            EditorGUILayout.Space(4);

            _google = EditorGUILayout.Toggle("Google", _google);
            _apple = EditorGUILayout.Toggle("Apple", _apple);
            _facebook = EditorGUILayout.Toggle("Facebook", _facebook);
            _googlePlay = EditorGUILayout.Toggle("GooglePLay", _googlePlay);
            
            EditorGUILayout.Space(12);

            if (GUILayout.Button("Apply"))
                ApplyDefines();
        }

        private void LoadState()
        {
            var defines = GetCurrentDefines();
            _google = defines.Contains(DEFINE_GOOGLE);
            _apple = defines.Contains(DEFINE_APPLE);
            _facebook = defines.Contains(DEFINE_FACEBOOK);
            _googlePlay = defines.Contains(DEFINE_GOOGLE_PLAY);
        }

        private void ApplyDefines()
        {
            var defines = GetCurrentDefines();

            SetDefine(defines, DEFINE_GOOGLE, _google);
            SetDefine(defines, DEFINE_APPLE, _apple);
            SetDefine(defines, DEFINE_FACEBOOK, _facebook);
            SetDefine(defines, DEFINE_GOOGLE_PLAY, _googlePlay);

            var namedTarget = NamedBuildTarget.FromBuildTargetGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
            PlayerSettings.SetScriptingDefineSymbols(namedTarget, string.Join(";", defines));

            Debug.Log("[AuthProviders] Defines updated: " + string.Join(", ", defines));
        }

        private static HashSet<string> GetCurrentDefines()
        {
            var namedTarget = NamedBuildTarget.FromBuildTargetGroup(EditorUserBuildSettings.selectedBuildTargetGroup);
            var raw = PlayerSettings.GetScriptingDefineSymbols(namedTarget);
            var result = new HashSet<string>();
            foreach (var d in raw.Split(';'))
            {
                var trimmed = d.Trim();
                if (!string.IsNullOrEmpty(trimmed))
                    result.Add(trimmed);
            }
            return result;
        }

        private static void SetDefine(HashSet<string> defines, string define, bool enabled)
        {
            if (enabled) defines.Add(define);
            else defines.Remove(define);
        }
    }
}
