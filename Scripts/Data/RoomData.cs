using UnityEngine;

namespace DoongD.Data
{
    [CreateAssetMenu(menuName = "DoongD/Room Data")]
    public class RoomData : ScriptableObject
    {
        public string id;
        public string displayName;
        public string roomTag;
        public bool allowsTrap;
        public bool revenueEnabled;
        public int maxCount = 3;
        public int allyAttackBonus;
        public int allyDefenseBonus;
        public int allyStartHeal;
        public int extraTrapBursts;
        public int enemyAttackPenalty;
    }
}
