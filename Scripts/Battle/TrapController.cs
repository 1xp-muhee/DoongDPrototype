using UnityEngine;
using DoongD.Data;

namespace DoongD.Battle
{
    public class TrapController : MonoBehaviour
    {
        public TrapData trapData;

        public int ApplyTrap(UnitRuntime target)
        {
            if (trapData == null || target == null || target.IsDead)
                return 0;

            return target.ReceiveDamage(trapData.damage);
        }
    }
}
