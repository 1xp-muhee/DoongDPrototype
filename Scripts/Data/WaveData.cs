using System.Collections.Generic;
using UnityEngine;

namespace DoongD.Data
{
    [CreateAssetMenu(menuName = "DoongD/Wave Data")]
    public class WaveData : ScriptableObject
    {
        public string id;
        public FactionType factionType;
        public int recommendedThreat = 10;
        public int waveNumber = 1;
        public int victoryGoldReward = 10;
        public int defeatFoodPenalty = 5;
        public string waveLabel = "Default Wave";
        public WaveEventType eventType;
        [TextArea] public string eventDescription;
        public int bonusEnemyAttack;
        public int bonusEnemyDefense;
        public int bonusPlayerFearOnStart;
        public List<EnemyData> enemies = new();

        public bool MatchesCurrentRun(int currentThreat, FactionType currentFaction, int currentWave)
        {
            bool factionMatch = factionType == currentFaction;
            bool waveMatch = waveNumber <= currentWave;
            bool threatMatch = recommendedThreat <= currentThreat + 5;
            return factionMatch && waveMatch && threatMatch;
        }
    }
}
