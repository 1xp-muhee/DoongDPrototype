using UnityEngine;

namespace DoongD.Data
{
    [CreateAssetMenu(menuName = "DoongD/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        public string id;
        public string displayName;
        public FactionType factionType = FactionType.Raiders;
        public int hp;
        public int atk;
        public int def;
        public int speed;
        public string[] skillIds;
    }
}
