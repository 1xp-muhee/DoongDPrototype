using UnityEngine;
using UnityEngine.UI;
using DoongD.Core;

namespace DoongD.UI
{
    public class EndingCanvasPresenter : MonoBehaviour
    {
        public PrototypeSceneLoader sceneLoader;
        public GameObject root;
        public Text titleText;
        public Text summaryText;
        public Text statsText;
        public Button nextRunButton;
        public Button mainNestButton;

        private void Awake()
        {
            if (nextRunButton != null) nextRunButton.onClick.AddListener(StartNextRun);
            if (mainNestButton != null) mainNestButton.onClick.AddListener(BackToMainNest);
            Refresh();
        }

        private void Update()
        {
            Refresh();
        }

        public void Refresh()
        {
            bool visible = GameState.Instance != null && GameState.Instance.endingReached;
            if (root != null) root.SetActive(visible);
            if (!visible || GameState.Instance == null) return;

            if (titleText != null) titleText.text = GameState.Instance.endingTitle;
            if (summaryText != null) summaryText.text = GameState.Instance.endingSummary;
            if (statsText != null)
                statsText.text = $"Run {GameState.Instance.runNumber}\nWave {GameState.Instance.currentWaveIndex}\nGold {GameState.Instance.gold} / Food {GameState.Instance.food} / Fear {GameState.Instance.fear}";
        }

        private void StartNextRun()
        {
            if (GameState.Instance == null) return;
            GameState.Instance.StartNextRun();
            if (sceneLoader != null) sceneLoader.LoadMainNest();
        }

        private void BackToMainNest()
        {
            if (sceneLoader != null) sceneLoader.LoadMainNest();
        }
    }
}
