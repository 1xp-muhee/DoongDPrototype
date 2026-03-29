using UnityEngine;
using DoongD.Battle;
using DoongD.OutsideAction;
using DoongD.MainNest;
using DoongD.Core;
using DoongD.Data;

namespace DoongD.UI
{
    public class PrototypeDebugHUD : MonoBehaviour
    {
        public BattleManager battleManager;
        public OutsideActionController outsideAction;
        public MainNestState nestState;
        public PrototypeSceneLoader sceneLoader;
        public RoomData testRoom;
        public CharacterData testUnit;

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10, 10, 420, 680), GUI.skin.box);
            GUILayout.Label("DoongD Prototype Debug HUD");

            if (GameState.Instance != null)
            {
                GUILayout.Label($"Global Gold: {GameState.Instance.gold} / Fear: {GameState.Instance.fear} / Food: {GameState.Instance.food}");
                GUILayout.Label($"Faction: {GameState.Instance.currentFaction} / Next Invasion: {GameState.Instance.nextInvasionPower}");
                GUILayout.Label($"Last Battle: {GameState.Instance.lastBattleSummary}");
                GUILayout.Label($"Battle Report: {GameState.Instance.battleResult} / Rounds {GameState.Instance.lastBattleRounds} / Ally {GameState.Instance.lastBattlePlayerSurvivors} / Enemy {GameState.Instance.lastBattleEnemySurvivors}");
            }

            if (battleManager != null)
            {
                GUILayout.Space(10);
                GUILayout.Label($"Room Effects: {battleManager.roomEffectSummary}");
                GUILayout.Label($"Next Wave Preview: {battleManager.nextWavePreview}");
                GUILayout.Label($"Alive - Ally {battleManager.alivePlayerCount} / Enemy {battleManager.aliveEnemyCount}");

                if (GUILayout.Button("Run Battle Round"))
                    battleManager.RunPrototypeRound();

                if (GUILayout.Button("Rebuild Battle Runtime"))
                {
                    battleManager.BuildRuntimeLists();
                }

                battleManager.autoRun = GUILayout.Toggle(battleManager.autoRun, "Auto Run Battle");
                GUILayout.Label($"Battle Result: {battleManager.result}");
            }

            if (sceneLoader != null)
            {
                GUILayout.Space(10);
                if (GUILayout.Button("Go MainNest")) sceneLoader.LoadMainNest();
                if (GUILayout.Button("Go BattlePrototype")) sceneLoader.LoadBattlePrototype();
                if (GUILayout.Button("Go OutsideAction")) sceneLoader.LoadOutsideAction();
            }

            if (outsideAction != null)
            {
                GUILayout.Space(10);
                GUILayout.Label($"Current Gold: {outsideAction.CurrentGold} / Current Fear: {outsideAction.CurrentFear}");
                GUILayout.Label($"Preview Gold: {outsideAction.previewGold} / Preview Fear: {outsideAction.previewFear}");
                if (GUILayout.Button("Precision Breath")) outsideAction.PrecisionBreath();
                if (GUILayout.Button("Strong Breath")) outsideAction.StrongBreath();
                if (GUILayout.Button("Threaten")) outsideAction.Threaten();
                if (GUILayout.Button("Retreat")) outsideAction.Retreat();
            }

            if (nestState != null)
            {
                GUILayout.Space(10);
                GUILayout.Label($"Nest Gold: {nestState.Gold} / Food: {nestState.Food}");
                GUILayout.Label($"Nest Rooms: {nestState.placedRooms.Count} ({nestState.GetRoomListText()})");
                GUILayout.Label($"Nest Units: {nestState.placedUnits.Count} / Cost {nestState.CurrentUnitCost}");
                if (testRoom != null && GUILayout.Button("Add Test Room")) nestState.AddRoom(testRoom);
                if (GUILayout.Button("Remove Last Room")) nestState.RemoveLastRoom();
                if (testUnit != null && GUILayout.Button("Add Test Unit")) nestState.AddUnit(testUnit);
                if (GUILayout.Button("Remove Last Unit")) nestState.RemoveLastUnit();
                if (GUILayout.Button("End Turn Revenue")) nestState.EndTurnRevenue();
            }

            GUILayout.EndArea();
        }
    }
}
