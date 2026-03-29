using System.Collections.Generic;
using UnityEngine;

namespace DoongD.Data
{
    [CreateAssetMenu(menuName = "DoongD/Prototype Wave Catalog")]
    public class PrototypeWaveCatalog : ScriptableObject
    {
        public List<WaveData> raiderWaves = new();
        public List<WaveData> militiaWaves = new();
        public List<WaveData> investigatorWaves = new();
        public List<WaveData> refugeeWaves = new();

        public List<WaveData> GetWaves(FactionType faction)
        {
            switch (faction)
            {
                case FactionType.Militia:
                    return militiaWaves;
                case FactionType.Investigators:
                    return investigatorWaves;
                case FactionType.Refugees:
                    return refugeeWaves;
                default:
                    return raiderWaves;
            }
        }
    }
}
