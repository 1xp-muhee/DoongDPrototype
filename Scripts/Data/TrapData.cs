using UnityEngine;

namespace DoongD.Data
{
    [CreateAssetMenu(menuName = "DoongD/Trap Data")]
    public class TrapData : ScriptableObject
    {
        public string id;
        public string displayName;
        public int damage;
        public int knockback;
        public int cost;
    }
}
