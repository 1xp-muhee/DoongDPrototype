using UnityEngine;
using DoongD.Core;
using DoongD.Battle;

namespace DoongD.UI
{
    public class BattleResultPanel : MonoBehaviour
    {
        public BattleManager battleManager;
        public PrototypeSceneLoader sceneLoader;
        public bool showPanel = true;
        public bool showNextButton = true;
        public bool showReturnButton = true;
        public bool showReplayButton = true;

        private void OnGUI()
        {
            if (!showPanel || battleManager == null || !battleManager.battleFinished) return;

            GUILayout.BeginArea(new Rect(460, 10, 380, 360), GUI.skin.box);
            GUILayout.Label("Battle Result");

            if (GameState.Instance != null)
            {
                GUILayout.Label($"Result: {GameState.Instance.battleResult}");
                GUILayout.Label($"Wave Cleared: {Mathf.Max(1, GameState.Instance.currentWaveIndex - 1)}");
                GUILayout.Label($"Wave Label: {GameState.Instance.lastWaveLabel}");
                GUILayout.Label($"Rounds: {GameState.Instance.lastBattleRounds}");
                GUILayout.Label($"Allies Left: {GameState.Instance.lastBattlePlayerSurvivors}");
                GUILayout.Label($"Enemies Left: {GameState.Instance.lastBattleEnemySurvivors}");
                GUILayout.Label($"Gold Δ: {GameState.Instance.lastGoldChange}");
                GUILayout.Label($"Food Δ: {GameState.Instance.lastFoodChange}");
                GUILayout.Label($"Fear Δ: {GameState.Instance.lastFearChange}");
                GUILayout.Label($"Summary: {GameState.Instance.lastBattleSummary}");
                GUILayout.Label($"Selected Wave: {battleManager.selectedWaveId}");
                GUILayout.Label($"Class Effects: {battleManager.classEffectSummary}");
                GUILayout.Space(8);
                GUILayout.Label($"Next Wave: {GameState.Instance.GetNextWavePreviewText()}");
                GUILayout.Label($"Ending Reached: {(GameState.Instance.endingReached ? "Yes" : "No")}");
            }
            else
            {
                GUILayout.Label($"Result: {battleManager.result}");
                GUILayout.Label($"Rounds: {battleManager.roundCount}");
            }

            GUILayout.Space(10);

            if (showReplayButton && GUILayout.Button("Replay Current Battle"))
            {
                battleManager.RefreshBattleSetup();
                showPanel = false;
            }

            if (GameState.Instance != null && !GameState.Instance.endingReached && showNextButton && sceneLoader != null && GUILayout.Button("Go Outside Action"))
                sceneLoader.LoadOutsideAction();

            if (showReturnButton && sceneLoader != null && GUILayout.Button("Return to MainNest"))
                sceneLoader.LoadMainNest();

            if (GUILayout.Button("Hide"))
                showPanel = false;

            GUILayout.EndArea();
        }

        public void Reopen()
        {
            showPanel = true;
        }
    }
}
