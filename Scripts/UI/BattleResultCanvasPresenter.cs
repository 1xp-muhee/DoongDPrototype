using UnityEngine;
using UnityEngine.UI;
using DoongD.Core;
using DoongD.Battle;

namespace DoongD.UI
{
    public class BattleResultCanvasPresenter : MonoBehaviour
    {
        public BattleManager battleManager;
        public PrototypeSceneLoader sceneLoader;
        public GameObject root;
        public Text titleText;
        public Text detailText;
        public Text resourceDeltaText;
        public Text nextWaveText;
        public Button replayButton;
        public Button outsideActionButton;
        public Button returnButton;

        private void Awake()
        {
            if (replayButton != null) replayButton.onClick.AddListener(ReplayBattle);
            if (outsideActionButton != null) outsideActionButton.onClick.AddListener(GoOutsideAction);
            if (returnButton != null) returnButton.onClick.AddListener(ReturnToMainNest);
            Refresh();
        }

        private void Update()
        {
            Refresh();
        }

        public void Refresh()
        {
            bool visible = battleManager != null && battleManager.battleFinished;
            if (root != null) root.SetActive(visible);
            if (!visible || GameState.Instance == null) return;

            if (titleText != null)
                titleText.text = $"{GameState.Instance.battleResult} - {GameState.Instance.lastWaveLabel}";

            if (detailText != null)
                detailText.text = $"Rounds {GameState.Instance.lastBattleRounds}\nAllies {GameState.Instance.lastBattlePlayerSurvivors} / Enemies {GameState.Instance.lastBattleEnemySurvivors}\n{GameState.Instance.lastBattleSummary}";

            if (resourceDeltaText != null)
                resourceDeltaText.text = $"Gold {GameState.Instance.lastGoldChange:+#;-#;0} | Food {GameState.Instance.lastFoodChange:+#;-#;0} | Fear {GameState.Instance.lastFearChange:+#;-#;0}";

            if (nextWaveText != null)
                nextWaveText.text = GameState.Instance.endingReached ? "Ending reached" : GameState.Instance.GetNextWavePreviewText();

            if (outsideActionButton != null)
                outsideActionButton.gameObject.SetActive(!GameState.Instance.endingReached);
        }

        private void ReplayBattle()
        {
            if (battleManager == null) return;
            battleManager.RefreshBattleSetup();
            Refresh();
        }

        private void GoOutsideAction()
        {
            if (sceneLoader != null) sceneLoader.LoadOutsideAction();
        }

        private void ReturnToMainNest()
        {
            if (sceneLoader != null) sceneLoader.LoadMainNest();
        }
    }
}
