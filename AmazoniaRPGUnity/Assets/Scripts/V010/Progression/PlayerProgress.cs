using System;

namespace AmazoniaRPG.V010
{
    /// <summary>Dados de progressão do jogador em memória (ouro, açaí, nível, XP, estatísticas).</summary>
    [Serializable]
    public class PlayerProgress
    {
        public int Gold;
        public int Acai;
        public int Level = 1;
        public int Xp;
        public int BattlesWon;
        public int BattlesLost;

        public int XpToNextLevel => LevelUpService.XpRequiredForLevel(Level);

        public static PlayerProgress NewGame() => new PlayerProgress();

        public SaveData ToSaveData()
        {
            return new SaveData
            {
                version = SaveData.CurrentVersion,
                gold = Gold,
                acai = Acai,
                level = Level,
                xp = Xp,
                battlesWon = BattlesWon,
                battlesLost = BattlesLost,
                lastSavedUtc = DateTime.UtcNow.ToString("o")
            };
        }

        public static PlayerProgress FromSaveData(SaveData d)
        {
            if (d == null) return NewGame();
            return new PlayerProgress
            {
                Gold = Math.Max(0, d.gold),
                Acai = Math.Max(0, d.acai),
                Level = Math.Max(1, Math.Min(LevelUpService.MaxLevel, d.level)),
                Xp = Math.Max(0, d.xp),
                BattlesWon = Math.Max(0, d.battlesWon),
                BattlesLost = Math.Max(0, d.battlesLost)
            };
        }
    }
}
