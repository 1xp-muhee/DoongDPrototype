using UnityEngine;
using DoongD.Data;

namespace DoongD.Core
{
    public class GameState : MonoBehaviour
    {
        public static GameState Instance;

        public int gold = 100;
        public int fear = 0;
        public int food = 30;
        public int runNumber = 1;
        public int currentWaveIndex = 1;
        public int maxWavesPerRun = 3;
        public int nextInvasionPower = 10;
        public string lastBattleSummary = "No battle yet";
        public string battleResult = "Pending";
        public int lastBattleRounds = 0;
        public int lastBattlePlayerSurvivors = 0;
        public int lastBattleEnemySurvivors = 0;
        public int lastGoldChange = 0;
        public int lastFoodChange = 0;
        public int lastFearChange = 0;
        public string lastWaveLabel = "No wave";
        public string endingTitle = "No ending";
        public string endingSummary = "Prototype run active.";
        public string currentObjective = "Survive the current wave.";
        public FactionType currentFaction = FactionType.Raiders;
        public bool autoReturnToMainNest;
        public bool endingReached;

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

        public void AddGold(int value) => gold += value;
        public void AddFood(int value) => food += value;

        public void AddFear(int value)
        {
            fear += value;
            RecalculateThreatLevel();
        }

        public void AdvanceWaveOnVictory()
        {
            currentWaveIndex += 1;
            nextInvasionPower += 5;
            currentObjective = $"Prepare for {GetNextWavePreviewText()}";
        }

        public void SetBattleSummary(string summary)
        {
            lastBattleSummary = summary;
        }

        public void SetBattleReport(string resultValue, int rounds, int playerSurvivors, int enemySurvivors, string summary)
        {
            battleResult = resultValue;
            lastBattleRounds = rounds;
            lastBattlePlayerSurvivors = playerSurvivors;
            lastBattleEnemySurvivors = enemySurvivors;
            lastBattleSummary = summary;
        }

        public void SetLastResourceChanges(int goldChange, int foodChange, int fearChange, string waveLabel)
        {
            lastGoldChange = goldChange;
            lastFoodChange = foodChange;
            lastFearChange = fearChange;
            lastWaveLabel = waveLabel;
        }

        public void SetFaction(FactionType faction)
        {
            currentFaction = faction;
            currentObjective = $"Respond to {faction} pressure.";
        }

        public void RecalculateThreatLevel()
        {
            if (fear >= 25) nextInvasionPower = Mathf.Max(nextInvasionPower, 30);
            else if (fear >= 15) nextInvasionPower = Mathf.Max(nextInvasionPower, 20);
            else nextInvasionPower = Mathf.Max(nextInvasionPower, 10);
        }

        public int GetNextWavePreviewThreat()
        {
            return nextInvasionPower;
        }

        public string GetNextWavePreviewText()
        {
            return $"Wave {currentWaveIndex} / {currentFaction} / Threat {nextInvasionPower}";
        }

        public bool CheckEndingReached()
        {
            if (food <= 0)
            {
                endingReached = true;
                endingTitle = "Nest Collapse";
                endingSummary = "식량이 바닥나 둥지가 무너졌습니다.";
                currentObjective = "Run failed: recover from collapse.";
                return true;
            }

            if (fear >= 30)
            {
                endingReached = true;
                endingTitle = "World Panic";
                endingSummary = "공포가 임계치를 넘어 강력한 토벌대가 몰려옵니다.";
                currentObjective = "Run failed: the world is fully alerted.";
                return true;
            }

            if (currentWaveIndex > maxWavesPerRun)
            {
                endingReached = true;
                endingTitle = "Prototype Clear";
                endingSummary = "짧은 1회차를 버티고 데모 엔딩에 도달했습니다.";
                currentObjective = "Demo clear achieved.";
                return true;
            }

            endingReached = false;
            endingTitle = "No ending";
            endingSummary = "Prototype run active.";
            currentObjective = $"Survive {GetNextWavePreviewText()}";
            return false;
        }

        public void StartNextRun()
        {
            runNumber += 1;
            currentWaveIndex = 1;
            gold = Mathf.Max(40, gold / 2);
            food = Mathf.Max(15, food / 2);
            fear = 0;
            nextInvasionPower = 10;
            endingReached = false;
            battleResult = "Pending";
            lastBattleRounds = 0;
            lastBattlePlayerSurvivors = 0;
            lastBattleEnemySurvivors = 0;
            lastGoldChange = 0;
            lastFoodChange = 0;
            lastFearChange = 0;
            lastWaveLabel = "No wave";
            lastBattleSummary = "New run started.";
            endingTitle = "No ending";
            endingSummary = "Prototype run active.";
            currentObjective = "Build the nest and survive the first wave.";
            currentFaction = FactionType.Raiders;
            RecalculateThreatLevel();
        }
    }
}
