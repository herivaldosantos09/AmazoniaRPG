using System;

namespace AmazoniaRPG.V010
{
    /// <summary>Lado da unidade no combate.</summary>
    public enum CombatSide { Player, Enemy }

    /// <summary>
    /// Modelo puro de unidade de combate (sem MonoBehaviour) — testável em EditMode.
    /// Guarda atributos, PV atuais, energia, recarga do especial e estado de defesa.
    /// </summary>
    [Serializable]
    public class CombatUnit
    {
        public const int MaxEnergy = 4;

        public string Name { get; private set; }
        public CombatSide Side { get; private set; }
        public int MaxHP { get; private set; }
        public int HP { get; private set; }
        public int Attack { get; private set; }
        public int Defense { get; private set; }
        public int Speed { get; private set; }
        public int Energy { get; private set; }
        /// <summary>Turnos restantes até o Especial ficar disponível (0 = pronto).</summary>
        public int SpecialCooldown { get; private set; }
        /// <summary>Se verdadeiro, o próximo dano recebido é reduzido em 50%.</summary>
        public bool IsDefending { get; private set; }

        private bool _cooldownJustStarted;

        public bool IsAlive => HP > 0;
        public float HPPercent => MaxHP <= 0 ? 0f : (float)HP / MaxHP;
        public bool CanUseSpecial => SpecialCooldown <= 0;
        public bool CanUseUltimate => Energy >= MaxEnergy;

        public CombatUnit(string name, CombatSide side, int maxHP, int attack, int defense, int speed)
        {
            if (maxHP <= 0) throw new ArgumentOutOfRangeException(nameof(maxHP));
            Name = name;
            Side = side;
            MaxHP = maxHP;
            HP = maxHP;
            Attack = Math.Max(0, attack);
            Defense = Math.Max(0, defense);
            Speed = Math.Max(0, speed);
        }

        /// <summary>Aplica dano (com redução de defesa, se ativa). Retorna o dano efetivo.</summary>
        public int TakeDamage(int rawDamage)
        {
            int dmg = Math.Max(0, rawDamage);
            if (IsDefending && dmg > 0)
            {
                dmg = Math.Max(1, (int)Math.Round(dmg * CombatFormulas.DefendReduction, MidpointRounding.AwayFromZero));
                IsDefending = false; // a defesa é consumida pelo golpe
            }
            HP = Math.Max(0, HP - dmg);
            return dmg;
        }

        public void Heal(int amount) => HP = Math.Min(MaxHP, HP + Math.Max(0, amount));
        public void SetDefending(bool value) => IsDefending = value;
        public void GainEnergy(int amount) => Energy = Math.Min(MaxEnergy, Energy + Math.Max(0, amount));
        public void ConsumeAllEnergy() => Energy = 0;
        public void StartSpecialCooldown(int turns)
        {
            SpecialCooldown = Math.Max(0, turns);
            _cooldownJustStarted = SpecialCooldown > 0;
        }

        /// <summary>
        /// Início do turno próprio: a postura de Defesa não consumida expira
        /// (vale apenas até o próximo turno da própria unidade).
        /// </summary>
        public void BeginTurn()
        {
            IsDefending = false;
        }

        /// <summary>
        /// Fim do turno próprio: reduz a recarga do Especial. No turno em que o Especial
        /// é usado a recarga não diminui, então ele fica bloqueado nos 3 turnos seguintes.
        /// </summary>
        public void EndTurn()
        {
            if (_cooldownJustStarted) { _cooldownJustStarted = false; return; }
            if (SpecialCooldown > 0) SpecialCooldown--;
        }

        public override string ToString() => $"{Name} PV {HP}/{MaxHP} EN {Energy}/{MaxEnergy} CD {SpecialCooldown}";

        // ---- Fábricas com os atributos da demo v0.1.0 ----

        /// <summary>Klara com bônus de nível aplicados (nível 1 = atributos base).</summary>
        public static CombatUnit CreateKlara(int level = 1)
        {
            var s = LevelUpService.GetKlaraStats(level);
            return new CombatUnit("Klara", CombatSide.Player, s.MaxHP, s.Attack, s.Defense, s.Speed);
        }

        public static CombatUnit CreateEspectroDoIgapo()
        {
            return new CombatUnit("Espectro do Igapó", CombatSide.Enemy, 160, 14, 8, 10);
        }
    }
}
