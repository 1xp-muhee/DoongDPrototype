using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using DoongD.Data;
using DoongD.Core;

namespace DoongD.Battle
{
    public class BattleManager : MonoBehaviour
    {
        [Header("Prototype Inputs")]
        public List<CharacterData> playerUnits = new();
        public List<EnemyData> enemyUnits = new();
        public List<TrapController> trapControllers = new();
        public WaveData waveData;
        public List<WaveData> waveOptions = new();

        [Header("Runtime")]
        public List<UnitRuntime> playerRuntime = new();
        public List<UnitRuntime> enemyRuntime = new();

        [Header("Battle Status")]
        public bool battleFinished;
        public string result = "Pending";
        public bool autoRun;
        public float autoRunInterval = 0.75f;
        public int roundCount;
        public int alivePlayerCount;
        public int aliveEnemyCount;
        public string roomEffectSummary = "No room effects";
        public string nextWavePreview = "Unknown";
        public string selectedWaveId = "None";
        public string selectedWaveLabel = "No wave";
        public string classEffectSummary = "No class effects";
        public string waveEventSummary = "No event";

        private float autoRunTimer;
        private int playerAttackBonus;
        private int playerDefenseBonus;
        private int enemyAttackPenalty;
        private int openingTrapBursts;
        private int bonusEnemyAttack;
        private int bonusEnemyDefense;

        private void Start()
        {
            RefreshBattleSetup();
        }

        private void Update()
        {
            if (!autoRun || battleFinished) return;

            autoRunTimer += Time.deltaTime;
            if (autoRunTimer >= autoRunInterval)
            {
                autoRunTimer = 0f;
                RunPrototypeRound();
            }
        }

        public void RefreshBattleSetup()
        {
            PullLoadout();
            SelectWaveForCurrentState();
            BuildRuntimeLists();
            ApplyWaveEventEffects();
            ApplyRoomEffects();
            ApplyUnitClassEffects();
            RefreshAliveCounts();
            RefreshNextWavePreview();
        }

        private void PullLoadout()
        {
            if (PrototypeLoadout.Instance != null && PrototypeLoadout.Instance.selectedUnits.Count > 0)
                playerUnits = new List<CharacterData>(PrototypeLoadout.Instance.selectedUnits);
        }

        public void BuildRuntimeLists()
        {
            playerRuntime.Clear();
            enemyRuntime.Clear();
            roundCount = 0;
            battleFinished = false;
            result = "Pending";
            autoRunTimer = 0f;
            waveEventSummary = "No event";
            bonusEnemyAttack = 0;
            bonusEnemyDefense = 0;

            foreach (var unit in playerUnits)
            {
                if (unit == null) continue;

                var runtime = new UnitRuntime
                {
                    Id = unit.id,
                    DisplayName = unit.displayName,
                    MaxHp = unit.hp,
                    CurrentHp = unit.hp,
                    Atk = unit.atk,
                    Def = unit.def,
                    Speed = unit.speed,
                    HealPower = unit.bonusHealPower,
                    ControlPower = unit.bonusControlPower,
                    PrefersBackline = unit.unitClass == UnitClass.Support || unit.unitClass == UnitClass.Controller,
                };

                switch (unit.unitClass)
                {
                    case UnitClass.Tanker:
                        runtime.Def += 2;
                        runtime.MaxHp += 4;
                        runtime.CurrentHp = runtime.MaxHp;
                        break;
                    case UnitClass.Dealer:
                        runtime.Atk += 2;
                        break;
                    case UnitClass.Support:
                        runtime.HealPower += 3;
                        break;
                    case UnitClass.Controller:
                        runtime.ControlPower += 2;
                        break;
                    case UnitClass.Bruiser:
                        runtime.Atk += 1;
                        runtime.Def += 1;
                        break;
                    case UnitClass.Capture:
                        runtime.Speed += 2;
                        break;
                    case UnitClass.Named:
                        runtime.Atk += 1;
                        runtime.Def += 1;
                        runtime.HealPower += 1;
                        break;
                }

                playerRuntime.Add(runtime);
            }

            var sourceEnemies = SelectEnemiesByThreat();
            foreach (var enemy in sourceEnemies)
            {
                if (enemy == null) continue;
                enemyRuntime.Add(new UnitRuntime
                {
                    Id = enemy.id,
                    DisplayName = enemy.displayName,
                    MaxHp = enemy.hp,
                    CurrentHp = enemy.hp,
                    Atk = enemy.atk,
                    Def = enemy.def,
                    Speed = enemy.speed,
                });
            }
        }

        public void RunPrototypeRound()
        {
            if (battleFinished) return;

            roundCount++;
            ApplyTrapPhase();
            ApplySupportPhase(playerRuntime);
            ResolveSide(playerRuntime, enemyRuntime, playerAttackBonus, 0, true);
            ResolveSide(enemyRuntime, playerRuntime, 0, enemyAttackPenalty, false);
            RefreshAliveCounts();
            CheckEnd();
        }

        private void SelectWaveForCurrentState()
        {
            if (GameState.Instance == null || waveOptions == null || waveOptions.Count == 0)
            {
                selectedWaveId = waveData != null ? waveData.id : "Fallback";
                selectedWaveLabel = waveData != null ? waveData.waveLabel : "Fallback Wave";
                return;
            }

            WaveData bestMatch = null;
            foreach (var option in waveOptions)
            {
                if (option == null) continue;
                if (option.MatchesCurrentRun(GameState.Instance.nextInvasionPower, GameState.Instance.currentFaction, GameState.Instance.currentWaveIndex))
                    bestMatch = option;
            }

            if (bestMatch == null)
            {
                foreach (var option in waveOptions)
                {
                    if (option != null && option.factionType == GameState.Instance.currentFaction)
                    {
                        bestMatch = option;
                        break;
                    }
                }
            }

            if (bestMatch == null && waveOptions.Count > 0)
                bestMatch = waveOptions[0];

            if (bestMatch != null)
            {
                waveData = bestMatch;
                selectedWaveId = bestMatch.id;
                selectedWaveLabel = bestMatch.waveLabel;
            }
        }

        private void ApplyWaveEventEffects()
        {
            if (waveData == null)
            {
                waveEventSummary = "No event";
                return;
            }

            bonusEnemyAttack = waveData.bonusEnemyAttack;
            bonusEnemyDefense = waveData.bonusEnemyDefense;

            if (bonusEnemyAttack != 0 || bonusEnemyDefense != 0)
            {
                foreach (var enemy in enemyRuntime)
                {
                    if (enemy == null) continue;
                    enemy.Atk += bonusEnemyAttack;
                    enemy.Def += bonusEnemyDefense;
                }
            }

            if (GameState.Instance != null && waveData.bonusPlayerFearOnStart != 0)
                GameState.Instance.AddFear(waveData.bonusPlayerFearOnStart);

            waveEventSummary = string.IsNullOrWhiteSpace(waveData.eventDescription)
                ? waveData.eventType.ToString()
                : $"{waveData.eventType}: {waveData.eventDescription}";
        }

        private void ApplyRoomEffects()
        {
            playerAttackBonus = 0;
            playerDefenseBonus = 0;
            enemyAttackPenalty = 0;
            openingTrapBursts = 1;

            var summaries = new List<string>();
            if (PrototypeLoadout.Instance == null || PrototypeLoadout.Instance.selectedRooms == null || PrototypeLoadout.Instance.selectedRooms.Count == 0)
            {
                roomEffectSummary = "No room effects";
                return;
            }

            foreach (var room in PrototypeLoadout.Instance.selectedRooms)
            {
                if (room == null) continue;

                playerAttackBonus += room.allyAttackBonus;
                playerDefenseBonus += room.allyDefenseBonus;
                enemyAttackPenalty += room.enemyAttackPenalty;
                openingTrapBursts += room.extraTrapBursts;

                if (room.allyStartHeal > 0)
                {
                    foreach (var unit in playerRuntime)
                        unit.Heal(room.allyStartHeal);
                }

                if (room.allyAttackBonus != 0) summaries.Add($"{room.displayName}: allies +{room.allyAttackBonus} ATK");
                if (room.allyDefenseBonus != 0) summaries.Add($"{room.displayName}: allies +{room.allyDefenseBonus} DEF");
                if (room.enemyAttackPenalty != 0) summaries.Add($"{room.displayName}: enemies -{room.enemyAttackPenalty} ATK");
                if (room.allyStartHeal != 0) summaries.Add($"{room.displayName}: allies +{room.allyStartHeal} starting HP");
                if (room.extraTrapBursts != 0) summaries.Add($"{room.displayName}: trap bursts +{room.extraTrapBursts}");

                switch (room.roomTag)
                {
                    case "Forge":
                        if (room.allyAttackBonus == 0)
                        {
                            playerAttackBonus += 1;
                            summaries.Add($"{room.displayName}: allies +1 ATK");
                        }
                        break;
                    case "Kitchen":
                        if (room.allyStartHeal == 0)
                        {
                            foreach (var unit in playerRuntime)
                                unit.Heal(2);
                            summaries.Add($"{room.displayName}: allies +2 starting HP");
                        }
                        break;
                    case "GuardPost":
                        if (room.enemyAttackPenalty == 0)
                        {
                            enemyAttackPenalty += 1;
                            summaries.Add($"{room.displayName}: enemies -1 ATK");
                        }
                        break;
                    case "TrapHall":
                        if (room.extraTrapBursts == 0)
                        {
                            openingTrapBursts += 1;
                            summaries.Add($"{room.displayName}: trap phase repeats once");
                        }
                        break;
                    default:
                        if (room.allowsTrap && room.extraTrapBursts == 0)
                        {
                            openingTrapBursts += 1;
                            summaries.Add($"{room.displayName}: enables stronger trap opener");
                        }
                        break;
                }
            }

            if (playerDefenseBonus > 0)
            {
                foreach (var unit in playerRuntime)
                    unit.Def += playerDefenseBonus;
            }

            roomEffectSummary = summaries.Count > 0 ? string.Join(" / ", summaries) : "No room effects";
        }

        private void ApplyUnitClassEffects()
        {
            var summaries = new List<string>();
            foreach (var unit in playerRuntime)
            {
                if (unit == null) continue;
                if (unit.HealPower > 0) summaries.Add($"{unit.DisplayName}: heal {unit.HealPower}");
                if (unit.ControlPower > 0) summaries.Add($"{unit.DisplayName}: control {unit.ControlPower}");
                if (unit.PrefersBackline) summaries.Add($"{unit.DisplayName}: backline");
            }
            classEffectSummary = summaries.Count > 0 ? string.Join(" / ", summaries) : "No class effects";
        }

        private void ApplySupportPhase(List<UnitRuntime> allies)
        {
            foreach (var unit in allies)
            {
                if (unit == null || unit.IsDead || unit.HealPower <= 0) continue;
                var target = FindLowestHpAlly(allies);
                if (target == null) continue;
                target.Heal(unit.HealPower);
            }
        }

        private void ApplyTrapPhase()
        {
            if (trapControllers == null || trapControllers.Count == 0) return;

            for (int burst = 0; burst < openingTrapBursts; burst++)
            {
                var target = FindFirstAlive(enemyRuntime);
                if (target == null) return;

                foreach (var trap in trapControllers)
                {
                    if (trap == null) continue;
                    trap.ApplyTrap(target);
                    if (target.IsDead)
                    {
                        target = FindFirstAlive(enemyRuntime);
                        if (target == null) return;
                    }
                }
            }
        }

        private void ResolveSide(List<UnitRuntime> attackers, List<UnitRuntime> defenders, int attackBonus, int attackPenalty, bool attackersArePlayers)
        {
            foreach (var attacker in attackers)
            {
                if (attacker == null || attacker.IsDead) continue;
                var target = SelectTarget(defenders, attackersArePlayers, attacker);
                if (target == null) return;

                int controlPenalty = attackersArePlayers ? 0 : GetTotalControlPenalty(playerRuntime);
                int eventAttackBonus = attackersArePlayers ? 0 : bonusEnemyAttack;
                int finalAttack = Mathf.Max(1, attacker.Atk + attackBonus + eventAttackBonus - attackPenalty - controlPenalty);
                target.ReceiveDamage(finalAttack);
            }
        }

        private UnitRuntime SelectTarget(List<UnitRuntime> defenders, bool attackersArePlayers, UnitRuntime attacker)
        {
            if (defenders == null || defenders.Count == 0) return null;

            if (attackersArePlayers && attacker != null && attacker.PrefersBackline)
            {
                for (int i = defenders.Count - 1; i >= 0; i--)
                {
                    if (defenders[i] != null && !defenders[i].IsDead)
                        return defenders[i];
                }
            }

            return FindFirstAlive(defenders);
        }

        private int GetTotalControlPenalty(List<UnitRuntime> units)
        {
            int total = 0;
            foreach (var unit in units)
            {
                if (unit != null && !unit.IsDead)
                    total += unit.ControlPower;
            }
            return Mathf.Min(total, 3);
        }

        private UnitRuntime FindFirstAlive(List<UnitRuntime> list)
        {
            foreach (var item in list)
            {
                if (item != null && !item.IsDead) return item;
            }
            return null;
        }

        private UnitRuntime FindLowestHpAlly(List<UnitRuntime> list)
        {
            UnitRuntime best = null;
            float ratio = 2f;
            foreach (var item in list)
            {
                if (item == null || item.IsDead) continue;
                float currentRatio = item.MaxHp > 0 ? (float)item.CurrentHp / item.MaxHp : 1f;
                if (currentRatio < ratio)
                {
                    ratio = currentRatio;
                    best = item;
                }
            }
            return best;
        }

        private List<EnemyData> SelectEnemiesByThreat()
        {
            if (waveData != null && waveData.enemies != null && waveData.enemies.Count > 0)
                return waveData.enemies;
            return enemyUnits ?? new List<EnemyData>();
        }

        private void RefreshAliveCounts()
        {
            alivePlayerCount = 0;
            aliveEnemyCount = 0;

            foreach (var unit in playerRuntime)
            {
                if (unit != null && !unit.IsDead) alivePlayerCount++;
            }

            foreach (var unit in enemyRuntime)
            {
                if (unit != null && !unit.IsDead) aliveEnemyCount++;
            }
        }

        private void RefreshNextWavePreview()
        {
            if (GameState.Instance == null)
            {
                nextWavePreview = "No GameState";
                return;
            }

            nextWavePreview = GameState.Instance.GetNextWavePreviewText();
        }

        private void CheckEnd()
        {
            bool playersAlive = FindFirstAlive(playerRuntime) != null;
            bool enemiesAlive = FindFirstAlive(enemyRuntime) != null;

            if (playersAlive && enemiesAlive) return;

            battleFinished = true;
            result = playersAlive ? "Victory" : "Defeat";
            autoRun = false;
            RefreshAliveCounts();

            if (GameState.Instance != null)
            {
                int goldChange = 0;
                int foodChange = 0;
                int fearChange = 0;
                string summary;

                if (playersAlive)
                {
                    goldChange = waveData != null ? waveData.victoryGoldReward : 10;
                    GameState.Instance.AddGold(goldChange);
                    GameState.Instance.AdvanceWaveOnVictory();
                    summary = $"Victory in {roundCount} rounds. Survivors {alivePlayerCount}, next wave {GameState.Instance.GetNextWavePreviewText()}.";
                }
                else
                {
                    foodChange = -(waveData != null ? waveData.defeatFoodPenalty : 5);
                    GameState.Instance.AddFood(foodChange);
                    summary = $"Defeat in {roundCount} rounds. Surviving enemies {aliveEnemyCount}, supplies damaged.";
                }

                GameState.Instance.SetLastResourceChanges(goldChange, foodChange, fearChange, selectedWaveLabel);
                GameState.Instance.SetBattleReport(result, roundCount, alivePlayerCount, aliveEnemyCount, summary);
                GameState.Instance.CheckEndingReached();
                RefreshNextWavePreview();

                if (GameState.Instance.autoReturnToMainNest)
                    SceneManager.LoadScene("MainNest");
            }

            Debug.Log($"Battle finished: {result}");
        }
    }
}
