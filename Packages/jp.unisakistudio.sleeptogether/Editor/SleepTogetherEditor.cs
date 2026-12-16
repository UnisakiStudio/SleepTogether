using jp.unisakistudio.sleeptogether;
using jp.unisakistudio.posingsystemeditor;
using UnityEditor;
using UnityEngine;

namespace jp.unisakistudio.sleeptogethereditor
{
    [CustomEditor(typeof(SleepTogether))]
    public sealed class SleepTogetherEditor : PosingSystemEditor
    {
        private bool licensed;
        public override void OnInspectorGUI()
        {
            using var language = UseInspectorLanguage((SleepTogether)target);
            if (GUILayout.Button(PosingSystemLocalization.Text("添い寝ツール") + " · " +
                PosingSystemLocalization.Text("manual", "使い方") + " (HTML)", EditorStyles.linkLabel))
                OpenGuide();
            if (!licensed) licensed = HasProductLicense();
            if (licensed)
            {
                base.OnInspectorGUI();
                return;
            }
            EditorGUILayout.LabelField(PosingSystemLocalization.Text("添い寝ツール"), EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(PosingSystemLocalization.Text("このユーザーの添い寝ツールライセンスが見つかりません。正規の購入ページからダウンロードしたインストーラーを、このUnityプロジェクトへインポートしてください。ライセンスは、PCのユーザーごとに一度インストールします。別のPCやユーザーでは再度インストールしてください。"), MessageType.Error);
            if (GUILayout.Button(PosingSystemLocalization.Text("添い寝ツール（BOOTH）")))
                Application.OpenURL("https://yunisaki.booth.pm/items/3670993");
        }

        private static void OpenGuide()
        {
            var info = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(SleepTogether).Assembly);
            if (info == null) return;
            string dir = System.IO.Path.Combine(info.resolvedPath, "Documentation~", "Localization");
            var language = EditorPrefs.GetString("jp.unisakistudio.posingsystem.language", "");
            string path = System.IO.Path.Combine(dir, "index.html");
            if (System.Text.RegularExpressions.Regex.IsMatch(language, @"^[a-z]{2}(-[A-Za-z]+)?$"))
            {
                string guide = System.IO.Path.Combine(dir, language, "UserGuide.html");
                if (System.IO.File.Exists(guide)) path = guide;
            }
            if (System.IO.File.Exists(path)) Application.OpenURL(new System.Uri(path).AbsoluteUri);
        }

        private static bool HasProductLicense()
        {
            try
            {
#if UNITY_EDITOR_WIN
                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"SOFTWARE\UnisakiStudio");
                return key?.GetValue("sleeptogether") as string == "licensed";
#elif UNITY_EDITOR_OSX || UNITY_EDITOR_LINUX
#if UNITY_EDITOR_OSX
                var root = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData);
#else
                var root = System.IO.Path.Combine(System.Environment.GetEnvironmentVariable("HOME"), ".local", "share");
#endif
                var path = System.IO.Path.Combine(root, "UnisakiStudio", "sleeptogether.lic");
                return System.IO.File.Exists(path) && System.IO.File.ReadAllText(path) == "licensed";
#else
                return false;
#endif
            }
            catch (System.IO.IOException) { return false; }
            catch (System.UnauthorizedAccessException) { return false; }
            catch (System.Security.SecurityException) { return false; }
        }
    }
}

