namespace AmazoniaRPG.V010
{
    /// <summary>Recompensa calculada ao fim de uma batalha.</summary>
    public struct BattleReward
    {
        public bool Victory;
        public int Gold;
        public int Acai;
        public int Xp;
        public int LevelsGained;
        public int NewLevel;
    }

    /// <summary>
    /// Cálculo e aplicação de recompensas.
    /// Vitória: 50 ouro + 5 por turno poupado (até 10 rodadas), 3 açaí, 40 XP.
    /// Derrota: 10 ouro, 0 açaí, 10 XP (consolação para não frustrar o jogador).
    /// </summary>
    public static class RewardService
    {
        public const int VictoryBaseGold = 50;
        public const int VictoryBonusGoldPerRoundSaved = 5;
        public const int FastVictoryRounds = 10;
        public const int VictoryAcai = 3;
        public const int VictoryXp = 40;
        public const int DefeatGold = 10;
        public const int DefeatXp = 10;

        public static BattleReward Calculate(bool victory, int roundsTaken)
        {
            if (!victory)
                return new BattleReward { Victory = false, Gold = DefeatGold, Acai = 0, Xp = DefeatXp };

            int saved = System.Math.Max(0, FastVictoryRounds - roundsTaken);
            return new BattleReward
            {
                Victory = true,
                Gold = VictoryBaseGold + saved * VictoryBonusGoldPerRoundSaved,
                Acai = VictoryAcai,
                Xp = VictoryXp
            };
        }

        /// <summary>Aplica a recompensa ao progresso (inclui XP/nível). Retorna a recompensa preenchida.</summary>
        public static BattleReward Apply(PlayerProgress progress, BattleReward reward)
        {
            progress.Gold += reward.Gold;
            progress.Acai += reward.Acai;
            if (reward.Victory) progress.BattlesWon++; else progress.BattlesLost++;
            reward.LevelsGained = LevelUpService.AddXp(progress, reward.Xp);
            reward.NewLevel = progress.Level;
            return reward;
        }
    }
}
