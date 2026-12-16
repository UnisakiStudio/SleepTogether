using jp.unisakistudio.posingsystemeditor;
using UnityEditor;
using UnityEditor.SceneManagement;
using VRC.SDK3.Avatars.Components;

namespace jp.unisakistudio.sleeptogethereditor
{
    public static class SleepTogetherSetup
    {
        [MenuItem("GameObject/ゆにさきスタジオ/添い寝ツール追加", false, 23)]
        public static void Add0() => PosingSystemMenuItems.AddPrefab("添い寝");

        [MenuItem("GameObject/ゆにさきスタジオ/添い寝ツール追加", true)]
        private static bool CanAdd()
        {
            var target = Selection.activeGameObject;
            return target && !EditorUtility.IsPersistent(target) &&
                PrefabStageUtility.GetPrefabStage(target) == null &&
                target.GetComponent<VRCAvatarDescriptor>() != null;
        }
    }
}
