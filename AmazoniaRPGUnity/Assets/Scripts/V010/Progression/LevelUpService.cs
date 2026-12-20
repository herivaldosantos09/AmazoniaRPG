namespace AmazoniaRPG.V010
{
    /// <summary>Atributos derivados de Klara para um nível.</summary>
    public struct UnitStats
    {
        public int MaxHP, Attack, Defense, Speed;
    }

    /// <summary>
    /// Evolução inicial: XP necessário = 100 × nível atual; nível máximo 10 na demo.
    /// Bônus por nível acima do 1: +8 PV, +2 ATQ, +1 DEF; +1 VEL a cada 3 níveis.
    /// </summary>
    public static class LevelUpService
    {
        public const int MaxLevel = 10;
        public const int BaseHP = 120, BaseAttack = 18, BaseDefense = 10, BaseSpeed = 12;

        public static int XpRequiredForLevel(int level) => level >= MaxLevel ? 0 : 100 * level;

        /// <summary>Adiciona XP e sobe de nível quantas vezes for preciso. Retorna níveis ganhos.</summary>
        public static int AddXp(PlayerProgress p, int amount)
        {
            if (amount <= 0 || p.Level >= MaxLevel) return 0;
            p.Xp += amount;
            int gained = 0;
            while (p.Level < MaxLevel && p.Xp >= XpRequiredForLevel(p.Level))
            {
                p.Xp -= XpRequiredForLevel(p.Level);
                p.Level++;
                gained++;
            }
            if (p.Level >= MaxLevel) p.Xp = 0;
            return gained;
        }

        public static UnitStats GetKlaraStats(int level)
        {
            int l = System.Math.Max(1, System.Math.Min(MaxLevel, level)) - 1;
            return new UnitStats
            {
                MaxHP = BaseHP + 8 * l,
                Attack = BaseAttack + 2 * l,
                Defense = BaseDefense + l,
                Speed = BaseSpeed + l / 3
            };
        }
    }
}
