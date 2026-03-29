namespace DoongD.Battle
{
    public class UnitRuntime
    {
        public string Id;
        public string DisplayName;
        public int MaxHp;
        public int CurrentHp;
        public int Atk;
        public int Def;
        public int Speed;
        public int HealPower;
        public int ControlPower;
        public bool PrefersBackline;
        public bool IsDead => CurrentHp <= 0;

        public int ReceiveDamage(int rawDamage)
        {
            int finalDamage = rawDamage - Def;
            if (finalDamage < 1) finalDamage = 1;
            CurrentHp -= finalDamage;
            if (CurrentHp < 0) CurrentHp = 0;
            return finalDamage;
        }

        public int Heal(int value)
        {
            if (IsDead || value <= 0) return 0;
            int before = CurrentHp;
            CurrentHp += value;
            if (CurrentHp > MaxHp) CurrentHp = MaxHp;
            return CurrentHp - before;
        }
    }
}
