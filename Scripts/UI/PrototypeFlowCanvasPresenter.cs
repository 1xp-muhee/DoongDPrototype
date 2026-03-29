using UnityEngine;
using UnityEngine.UI;
using DoongD.Core;
using DoongD.MainNest;
using DoongD.Battle;

namespace DoongD.UI
{
    public class PrototypeFlowCanvasPresenter : MonoBehaviour
    {
        public PrototypeSceneLoader sceneLoader;
        public MainNestState nestState;
        public BattleManager battleManager;
        public Text statusText;
        public Button mainNestButton;
        public Button outsideActionButton;
        public Button battleButton;
        public Button revenueButton;
        public Button refreshBattleButton;
        public Button runToEndButton;
        public Button resetRunButton;

        private void Awake()
        {
            if (mainNestButton != null) mainNestButton.onClick.AddListener(() => sceneLoader.LoadMainNest());
            if (outsideActionButton != null) outsideActionButton.onClick.AddListener(() => sceneLoader.LoadOutsideAction());
            if (battleButton != null) battleButton.onClick.AddListener(() => sceneLoader.LoadBattlePrototype());
            if (revenueButton != null) revenueButton.onClick.AddListener(() => nestState.EndTurnRevenue());
            if (refreshBattleButton != null) refreshBattleButton.onClick.AddListener(() => battleManager.RefreshBattleSetup());
            if (runToEndButton != null) runToEndButton.onClick.AddListener(() => battleManager.autoRun = true);
            if (resetRunButton != null) resetRunButton.onClick.AddListener(() => GameState.Instance.StartNextRun());
        }

        private void Update()
        {
            if (statusText == null || GameState.Instance == null) return;
            statusText.text = $"Run {GameState.Instance.runNumber} | Wave {GameState.Instance.currentWaveIndex}/{GameState.Instance.maxWavesPerRun}\nGold {GameState.Instance.gold} | Food {GameState.Instance.food} | Fear {GameState.Instance.fear}\n{GameState.Instance.GetNextWavePreviewText()}";
        }
    }
}
