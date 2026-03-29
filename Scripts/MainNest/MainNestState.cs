using System.Collections.Generic;
using System.Text;
using UnityEngine;
using DoongD.Data;
using DoongD.Core;

namespace DoongD.MainNest
{
    public class MainNestState : MonoBehaviour
    {
        public List<RoomData> placedRooms = new();
        public List<CharacterData> placedUnits = new();
        public int maxUnitCost = 20;
        public int namedSlotCount = 1;

        public int Gold => GameState.Instance != null ? GameState.Instance.gold : 0;
        public int Food => GameState.Instance != null ? GameState.Instance.food : 0;
        public int CurrentUnitCost
        {
            get
            {
                int total = 0;
                foreach (var unit in placedUnits)
                {
                    if (unit != null) total += unit.cost;
                }
                return total;
            }
        }

        public void AddRoom(RoomData room)
        {
            if (room == null) return;

            int sameCount = 0;
            foreach (var placed in placedRooms)
            {
                if (placed != null && placed.id == room.id) sameCount++;
            }
            if (sameCount >= room.maxCount) return;

            placedRooms.Add(room);
            PushRoomsToLoadout();
            if (GameState.Instance != null)
            {
                GameState.Instance.gold = Mathf.Max(0, GameState.Instance.gold - 10);
            }
        }

        public void RemoveLastRoom()
        {
            if (placedRooms.Count == 0) return;
            placedRooms.RemoveAt(placedRooms.Count - 1);
            PushRoomsToLoadout();
        }

        public void AddUnit(CharacterData unit)
        {
            if (unit == null) return;
            if (CurrentUnitCost + unit.cost > maxUnitCost) return;

            if (unit.unitClass == UnitClass.Named)
            {
                int namedCount = 0;
                foreach (var placed in placedUnits)
                {
                    if (placed != null && placed.unitClass == UnitClass.Named) namedCount++;
                }
                if (namedCount >= namedSlotCount) return;
            }

            placedUnits.Add(unit);
            PushUnitsToLoadout();
        }

        public void RemoveLastUnit()
        {
            if (placedUnits.Count == 0) return;
            placedUnits.RemoveAt(placedUnits.Count - 1);
            PushUnitsToLoadout();
        }

        public void PushUnitsToLoadout()
        {
            if (PrototypeLoadout.Instance == null) return;
            PrototypeLoadout.Instance.SetUnits(placedUnits);
        }

        public void PushRoomsToLoadout()
        {
            if (PrototypeLoadout.Instance == null) return;
            PrototypeLoadout.Instance.SetRooms(placedRooms);
        }

        public void EndTurnRevenue()
        {
            if (GameState.Instance == null) return;
            foreach (var room in placedRooms)
            {
                if (room != null && room.revenueEnabled)
                    GameState.Instance.AddGold(3);
            }
        }

        public string GetRoomListText()
        {
            if (placedRooms.Count == 0) return "No rooms";
            var sb = new StringBuilder();
            for (int i = 0; i < placedRooms.Count; i++)
            {
                if (placedRooms[i] == null) continue;
                if (sb.Length > 0) sb.Append(", ");
                sb.Append(placedRooms[i].displayName);
            }
            return sb.ToString();
        }
    }
}
