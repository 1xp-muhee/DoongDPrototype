using UnityEngine;

namespace DoongD.Data
{
    [CreateAssetMenu(menuName = "DoongD/Character Data")]
    public class CharacterData : ScriptableObject
    {
        public string id;
        public string displayName;
        public UnitClass unitClass;
        public int hp;
        public int atk;
        public int def;
        public int speed;
        public int cost;
        public string roomPreferenceTag;
        public string[] skillIds;
        public int bonusHealPower;
        public int bonusControlPower;
    }

    public enum UnitClass
    {
        Tanker,
        Bruiser,
        Dealer,
        Controller,
        Support,
        Capture,
        Named
    }
}
