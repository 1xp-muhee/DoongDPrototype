using UnityEngine;
using UnityEngine.UI;
using DoongD.Core;
using DoongD.OutsideAction;

namespace DoongD.UI
{
    public class OutsideActionCanvasPresenter : MonoBehaviour
    {
        public PrototypeSceneLoader sceneLoader;
        public OutsideActionController outsideAction;
        public Text statusText;
        public Button precisionBreathButton;
        public Button strongBreathButton;
        public Button threatenButton;
        public Button retreatButton;
        public Button goBattleButton;
        public Button goMainNestButton;

        private void Awake()
        {
            if (precisionBreathButton != null) precisionBreathButton.onClick.AddListener(() => outsideAction.PrecisionBreath());
            if (strongBreathButton != null) strongBreathButton.onClick.AddListener(() => outsideAction.StrongBreath());
            if (threatenButton != null) threatenButton.onClick.AddListener(() => outsideAction.Threaten());
            if (retreatButton != null) retreatButton.onClick.AddListener(() => outsideAction.Retreat());
            if (goBattleButton != null) goBattleButton.onClick.AddListener(() => sceneLoader.LoadBattlePrototype());
            if (goMainNestButton != null) goMainNestButton.onClick.AddListener(() => sceneLoader.LoadMainNest());
        }

        private void Update()
        {
            if (statusText == null || outsideAction == null || GameState.Instance == null) return;
            statusText.text = $"Outside Action\nGold {outsideAction.CurrentGold} / Fear {outsideAction.CurrentFear}\nPreview Gold {outsideAction.previewGold} / Preview Fear {outsideAction.previewFear}\nFaction: {GameState.Instance.currentFaction}\nObjective: {GameState.Instance.currentObjective}";
        }
    }
}
