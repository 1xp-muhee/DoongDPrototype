#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using DoongD.Data;

namespace DoongD.EditorTools
{
    public static class DoongDPrototypeAssetGenerator
    {
        private const string Root = "Assets/DoongDPrototypeGenerated";
        private const string EnemiesDir = Root + "/Data/Enemies";
        private const string WavesDir = Root + "/Data/Waves";
        private const string CatalogDir = Root + "/Data/Catalogs";

        [MenuItem("DoongD/Generate/Sample Data Assets")]
        public static void GenerateSampleDataAssets()
        {
            EnsureFolder("Assets", "DoongDPrototypeGenerated");
            EnsureFolder(Root, "Data");
            EnsureFolder(Root + "/Data", "Enemies");
            EnsureFolder(Root + "/Data", "Waves");
            EnsureFolder(Root + "/Data", "Catalogs");

            var raidersGrunt = CreateEnemy("Raiders_Grunt", FactionType.Raiders, 12, 4, 1, 3);
            var raidersSlinger = CreateEnemy("Raiders_Slinger", FactionType.Raiders, 8, 5, 0, 5);
            var militiaShield = CreateEnemy("Militia_Shield", FactionType.Militia, 16, 3, 3, 2);
            var militiaBow = CreateEnemy("Militia_Bow", FactionType.Militia, 9, 5, 1, 4);
            var investigatorsHunter = CreateEnemy("Investigators_Hunter", FactionType.Investigators, 11, 6, 1, 4);
            var investigatorsExorcist = CreateEnemy("Investigators_Exorcist", FactionType.Investigators, 10, 4, 2, 3);
            var refugeesSwarm = CreateEnemy("Refugees_Swarm", FactionType.Refugees, 10, 3, 0, 4);
            var refugeesTorch = CreateEnemy("Refugees_Torch", FactionType.Refugees, 9, 4, 0, 4);

            var raiderW1 = CreateWave("Raider_W1_Scout", "Raider Scout", FactionType.Raiders, 1, 10, 10, 4, WaveEventType.Ambush, "초기 약탈자 정찰대가 접근합니다.", 1, 0, 0, raidersGrunt, raidersSlinger);
            var raiderW2 = CreateWave("Raider_W2_Rush", "Raider Rush", FactionType.Raiders, 2, 15, 12, 5, WaveEventType.SupplyRaid, "보급을 노린 빠른 돌격입니다.", 1, 0, 2, raidersGrunt, raidersGrunt, raidersSlinger);
            var militiaW1 = CreateWave("Militia_W1_Patrol", "Militia Patrol", FactionType.Militia, 1, 15, 12, 5, WaveEventType.FortifiedLine, "민병대가 방패벽을 세웁니다.", 0, 1, 0, militiaShield, militiaBow);
            var militiaW2 = CreateWave("Militia_W2_ShieldLine", "Militia Shield Line", FactionType.Militia, 2, 20, 14, 6, WaveEventType.FortifiedLine, "진형이 더 단단해졌습니다.", 0, 2, 0, militiaShield, militiaShield, militiaBow);
            var invW1 = CreateWave("Investigator_W1_Search", "Investigator Search", FactionType.Investigators, 1, 20, 14, 6, WaveEventType.PanicSurge, "수색대가 용의 흔적을 좁혀옵니다.", 1, 1, 3, investigatorsHunter, investigatorsExorcist);
            var invW2 = CreateWave("Investigator_W2_Purge", "Investigator Purge", FactionType.Investigators, 2, 25, 16, 7, WaveEventType.PurgeRitual, "정화 의식이 전장을 압박합니다.", 2, 1, 4, investigatorsHunter, investigatorsExorcist, investigatorsExorcist);
            var refW1 = CreateWave("Refugee_W1_Surge", "Refugee Surge", FactionType.Refugees, 1, 12, 9, 4, WaveEventType.PanicSurge, "혼란에 빠진 난민 무리가 밀려듭니다.", 0, 0, 2, refugeesSwarm, refugeesTorch);
            var refW2 = CreateWave("Refugee_W2_TorchMob", "Refugee Torch Mob", FactionType.Refugees, 2, 18, 11, 5, WaveEventType.Ambush, "횃불을 든 군중이 둥지를 포위합니다.", 1, 0, 3, refugeesSwarm, refugeesTorch, refugeesTorch);

            var catalogPath = CatalogDir + "/PrototypeWaveCatalog.asset";
            var catalog = AssetDatabase.LoadAssetAtPath<PrototypeWaveCatalog>(catalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<PrototypeWaveCatalog>();
                AssetDatabase.CreateAsset(catalog, catalogPath);
            }

            catalog.raiderWaves.Clear();
            catalog.militiaWaves.Clear();
            catalog.investigatorWaves.Clear();
            catalog.refugeeWaves.Clear();
            catalog.raiderWaves.Add(raiderW1);
            catalog.raiderWaves.Add(raiderW2);
            catalog.militiaWaves.Add(militiaW1);
            catalog.militiaWaves.Add(militiaW2);
            catalog.investigatorWaves.Add(invW1);
            catalog.investigatorWaves.Add(invW2);
            catalog.refugeeWaves.Add(refW1);
            catalog.refugeeWaves.Add(refW2);

            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("DoongD", "Sample data assets generated.", "OK");
        }

        private static EnemyData CreateEnemy(string name, FactionType faction, int hp, int atk, int def, int speed)
        {
            var path = EnemiesDir + "/" + name + ".asset";
            var asset = AssetDatabase.LoadAssetAtPath<EnemyData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<EnemyData>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.id = name;
            asset.displayName = name.Replace("_", " ");
            asset.factionType = faction;
            asset.hp = hp;
            asset.atk = atk;
            asset.def = def;
            asset.speed = speed;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static WaveData CreateWave(string id, string label, FactionType faction, int waveNumber, int threat, int reward, int penalty, WaveEventType eventType, string description, int bonusAtk, int bonusDef, int fearOnStart, params EnemyData[] enemies)
        {
            var path = WavesDir + "/" + id + ".asset";
            var asset = AssetDatabase.LoadAssetAtPath<WaveData>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<WaveData>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.id = id;
            asset.waveLabel = label;
            asset.factionType = faction;
            asset.waveNumber = waveNumber;
            asset.recommendedThreat = threat;
            asset.victoryGoldReward = reward;
            asset.defeatFoodPenalty = penalty;
            asset.eventType = eventType;
            asset.eventDescription = description;
            asset.bonusEnemyAttack = bonusAtk;
            asset.bonusEnemyDefense = bonusDef;
            asset.bonusPlayerFearOnStart = fearOnStart;
            asset.enemies = new System.Collections.Generic.List<EnemyData>(enemies);
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static void EnsureFolder(string parent, string child)
        {
            var combined = parent + "/" + child;
            if (!AssetDatabase.IsValidFolder(combined))
                AssetDatabase.CreateFolder(parent, child);
        }
    }
}
#endif
