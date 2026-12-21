namespace AmazoniaRPG.V010
{
    /// <summary>
    /// IA simples do inimigo (classe pura):
    /// 1) PV baixo (≤ limiar) e não defendeu no turno anterior → Defesa;
    /// 2) Energia cheia → Suprema;
    /// 3) Especial disponível → Especial;
    /// 4) Caso contrário → Ataque.
    /// A regra "não defender duas vezes seguidas" evita travar o combate.
    /// </summary>
    public class EnemyAI
    {
        public float LowHpThreshold { get; }
        private bool _defendedLastTurn;

        public EnemyAI(float lowHpThreshold = 0.3f)
        {
            LowHpThreshold = lowHpThreshold;
        }

        public ActionType Decide(CombatUnit self, CombatUnit target)
        {
            ActionType choice;
            if (self.HPPercent <= LowHpThreshold && !_defendedLastTurn && !self.IsDefending)
                choice = ActionType.Defend;
            else if (self.CanUseUltimate)
                choice = ActionType.Ultimate;
            else if (self.CanUseSpecial)
                choice = ActionType.Special;
            else
                choice = ActionType.Attack;

            _defendedLastTurn = choice == ActionType.Defend;
            return choice;
        }

        public void Reset() => _defendedLastTurn = false;
    }
}
