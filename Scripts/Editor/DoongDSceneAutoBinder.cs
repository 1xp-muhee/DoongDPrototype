#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using DoongD.Battle;
using DoongD.Core;
using DoongD.Data;

namespace DoongD.EditorTools
{
    public static class DoongDSceneAutoBinder
    {
        [MenuItem("DoongD/Generate/Auto Bind Battle Scene")]
        public static void AutoBindBattleScene()
        {
            var battleManager = Object.FindObjectOfType<BattleManager>();
            if (battleManager == null)
            {
                EditorUtility.DisplayDialog("DoongD", "BattleManager not found in open scene.", "OK");
                return;
            }

            var loader = Object.FindObjectOfType<PrototypeSceneLoader>();
            if (loader == null)
            {
                var loaderGo = new GameObject("PrototypeSceneLoader");
                loader = loaderGo.AddComponent<PrototypeSceneLoader>();
            }

            var binder = Object.FindObjectOfType<PrototypeWaveBinder>();
            if (binder == null)
            {
                var binderGo = new GameObject("PrototypeWaveBinder");
                binder = binderGo.AddComponent<PrototypeWaveBinder>();
            }

            binder.battleManager = battleManager;
            binder.waveCatalog = AssetDatabase.LoadAssetAtPath<PrototypeWaveCatalog>("Assets/DoongDPrototypeGenerated/Data/Catalogs/PrototypeWaveCatalog.asset");
            EditorUtility.SetDirty(binder.gameObject);
            EditorSceneSaver.MarkSceneDirty();
            EditorUtility.DisplayDialog("DoongD", "Battle scene auto-binding complete.", "OK");
        }
    }

    internal static class EditorSceneSaver
    {
        public static void MarkSceneDirty()
        {
            UnityEditor.SceneManagement.EditorSceneManager.MarkAllScenesDirty();
        }
    }
}
#endif
