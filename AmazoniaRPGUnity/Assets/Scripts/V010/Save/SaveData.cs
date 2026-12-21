using System;

namespace AmazoniaRPG.V010
{
    /// <summary>Estrutura serializável (JsonUtility exige campos públicos) salva em disco.</summary>
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public int gold;
        public int acai;
        public int level = 1;
        public int xp;
        public int battlesWon;
        public int battlesLost;
        public string lastSavedUtc = "";
    }
}
