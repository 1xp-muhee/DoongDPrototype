using UnityEngine;
using DoongD.Core;
using DoongD.Data;

namespace DoongD.OutsideAction
{
    public class OutsideActionController : MonoBehaviour
    {
        public int previewGold;
        public int previewFear;

        public int CurrentGold => GameState.Instance != null ? GameState.Instance.gold : 0;
        public int CurrentFear => GameState.Instance != null ? GameState.Instance.fear : 0;

        public void PrecisionBreath()
        {
            previewGold += 20;
            previewFear += 8;
            PushToGameState(20, 8);
            SetFactionByFear();
        }

        public void StrongBreath()
        {
            previewGold += 8;
            previewFear += 20;
            PushToGameState(8, 20);
            SetFactionByFear();
        }

        public void Threaten()
        {
            previewGold += 5;
            previewFear += 5;
            PushToGameState(5, 5);
            SetFactionByFear();
        }

        public void Retreat()
        {
            previewFear = Mathf.Max(0, previewFear - 2);
            if (GameState.Instance == null) return;
            GameState.Instance.food += 2;
            GameState.Instance.SetBattleSummary("Retreated from outside action and regrouped.");
            SetFactionByFear();
        }

        private void PushToGameState(int gold, int fear)
        {
            if (GameState.Instance == null) return;
            GameState.Instance.AddGold(gold);
            GameState.Instance.AddFear(fear);
        }

        private void SetFactionByFear()
        {
            if (GameState.Instance == null) return;

            if (GameState.Instance.fear >= 20)
                GameState.Instance.SetFaction(FactionType.Investigators);
            else if (GameState.Instance.fear >= 12)
                GameState.Instance.SetFaction(FactionType.Militia);
            else
                GameState.Instance.SetFaction(FactionType.Raiders);
        }
    }
}
