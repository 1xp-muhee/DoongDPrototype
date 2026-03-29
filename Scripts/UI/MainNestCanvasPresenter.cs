using UnityEngine;
using UnityEngine.UI;
using DoongD.Core;
using DoongD.MainNest;

namespace DoongD.UI
{
    public class MainNestCanvasPresenter : MonoBehaviour
    {
        public PrototypeSceneLoader sceneLoader;
        public MainNestState nestState;
        public Text statusText;
        public Button goBattleButton;
        public Button goOutsideActionButton;
        public Button endTurnButton;

        private void Awake()
        {
            if (goBattleButton != null) goBattleButton.onClick.AddListener(() => sceneLoader.LoadBattlePrototype());
            if (goOutsideActionButton != null) goOutsideActionButton.onClick.AddListener(() => sceneLoader.LoadOutsideAction());
            if (endTurnButton != null) endTurnButton.onClick.AddListener(() => nestState.EndTurnRevenue());
        }

        private void Update()
        {
            if (statusText == null || nestState == null || GameState.Instance == null) return;
            statusText.text = $"MainNest\nGold {GameState.Instance.gold} / Food {GameState.Instance.food}\nRooms: {nestState.GetRoomListText()}\nUnits: {nestState.placedUnits.Count} / Cost {nestState.CurrentUnitCost}\nObjective: {GameState.Instance.currentObjective}";
        }
    }
}
