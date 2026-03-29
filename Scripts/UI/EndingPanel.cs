using UnityEngine;
using DoongD.Core;

namespace DoongD.UI
{
    public class EndingPanel : MonoBehaviour
    {
        public PrototypeSceneLoader sceneLoader;
        public bool showPanel = true;

        private void OnGUI()
        {
            if (!showPanel || GameState.Instance == null || !GameState.Instance.endingReached) return;

            GUILayout.BeginArea(new Rect(460, 390, 360, 250), GUI.skin.box);
            GUILayout.Label("Run Ending");
            GUILayout.Label($"Title: {GameState.Instance.endingTitle}");
            GUILayout.Label($"Summary: {GameState.Instance.endingSummary}");
            GUILayout.Label($"Run: {GameState.Instance.runNumber}");
            GUILayout.Label($"Reached Wave: {GameState.Instance.currentWaveIndex}");
            GUILayout.Label($"Gold: {GameState.Instance.gold} / Food: {GameState.Instance.food} / Fear: {GameState.Instance.fear}");

            string mood = GetEndingMoodText();
            GUILayout.Label($"Mood: {mood}");

            GUILayout.Space(10);
            if (GUILayout.Button("Start Next Run"))
            {
                GameState.Instance.StartNextRun();
                if (sceneLoader != null) sceneLoader.LoadMainNest();
            }

            if (sceneLoader != null && GUILayout.Button("Back to MainNest"))
                sceneLoader.LoadMainNest();

            GUILayout.EndArea();
        }

        private string GetEndingMoodText()
        {
            if (GameState.Instance == null) return "None";
            switch (GameState.Instance.endingTitle)
            {
                case "Prototype Clear":
                    return "둥지는 위태로웠지만 이번 회차는 살아남았습니다.";
                case "Nest Collapse":
                    return "굶주림과 소모를 버티지 못하고 내부가 먼저 무너졌습니다.";
                case "World Panic":
                    return "세상이 용의 존재를 완전히 인지했고, 다음은 토벌전입니다.";
                default:
                    return "아직 끝나지 않은 회차입니다.";
            }
        }
    }
}
