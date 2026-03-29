using System.Collections.Generic;
using UnityEngine;
using DoongD.Data;
using DoongD.Core;

namespace DoongD.Battle
{
    public class PrototypeWaveBinder : MonoBehaviour
    {
        public BattleManager battleManager;
        public PrototypeWaveCatalog waveCatalog;
        public bool bindOnStart = true;
        public bool autoRefreshOnEnable = true;

        private void Start()
        {
            if (bindOnStart)
                BindForCurrentFaction();
        }

        private void OnEnable()
        {
            if (autoRefreshOnEnable)
                BindForCurrentFaction();
        }

        public void BindForCurrentFaction()
        {
            if (battleManager == null || waveCatalog == null || GameState.Instance == null) return;
            battleManager.waveOptions = new List<WaveData>(waveCatalog.GetWaves(GameState.Instance.currentFaction));
            battleManager.RefreshBattleSetup();
        }
    }
}
