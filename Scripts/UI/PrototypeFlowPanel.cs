using UnityEngine;
using DoongD.Core;
using DoongD.MainNest;
using DoongD.Battle;
using DoongD.OutsideAction;

namespace DoongD.UI
{
    public class PrototypeFlowPanel : MonoBehaviour
    {
        public PrototypeSceneLoader sceneLoader;
        public MainNestState nestState;
        public BattleManager battleManager;
        public OutsideActionController outsideAction;

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10, 580, 460, 200), GUI.skin.box);
            GUILayout.Label("Prototype Flow Shortcuts");

            if (GameState.Instance != null)
            {
                GUILayout.Label($"Run {GameState.Instance.runNumber} / Wave {GameState.Instance.currentWaveIndex}/{GameState.Instance.maxWavesPerRun} / Gold {GameState.Instance.gold} / Food {GameState.Instance.food} / Fear {GameState.Instance.fear}");
                GUILayout.Label($"Next Threat: {GameState.Instance.GetNextWavePreviewText()}");
                GUILayout.Label($"Ending: {GameState.Instance.endingTitle}");
            }

            GUILayout.BeginHorizontal();
            if (sceneLoader != null && GUILayout.Button("MainNest")) sceneLoader.LoadMainNest();
            if (sceneLoader != null && GUILayout.Button("OutsideAction")) sceneLoader.LoadOutsideAction();
            if (sceneLoader != null && GUILayout.Button("Battle")) sceneLoader.LoadBattlePrototype();
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (nestState != null && GUILayout.Button("Nest Revenue")) nestState.EndTurnRevenue();
            if (battleManager != null && GUILayout.Button("Refresh Battle")) battleManager.RefreshBattleSetup();
            if (battleManager != null && GUILayout.Button("Run To End")) battleManager.autoRun = true;
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GameState.Instance != null && GUILayout.Button("Next Run Reset")) GameState.Instance.StartNextRun();
            if (GameState.Instance != null && GUILayout.Button("Check Ending")) GameState.Instance.CheckEndingReached();
            GUILayout.EndHorizontal();

            if (outsideAction != null)
                GUILayout.Label("OutsideAction scene에서는 Breath/Threaten으로 다음 웨이브 팩션을 바꿔볼 수 있음");

            GUILayout.EndArea();
        }
    }
}
