using System.Collections.Generic;
using UnityEngine;
using DoongD.Data;

namespace DoongD.Core
{
    public class PrototypeLoadout : MonoBehaviour
    {
        public static PrototypeLoadout Instance;

        public List<CharacterData> selectedUnits = new();
        public List<RoomData> selectedRooms = new();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SetUnits(List<CharacterData> units)
        {
            selectedUnits = units != null ? new List<CharacterData>(units) : new List<CharacterData>();
        }

        public void SetRooms(List<RoomData> rooms)
        {
            selectedRooms = rooms != null ? new List<RoomData>(rooms) : new List<RoomData>();
        }
    }
}
