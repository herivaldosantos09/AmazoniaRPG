using System;

namespace AmazoniaRPG.V010
{
    /// <summary>Tipos de ação disponíveis no combate.</summary>
    public enum ActionType { Attack, Defend, Special, Ultimate }

    /// <summary>Resultado de uma ação resolvida (usado pela UI/apresentação).</summary>
    public struct ActionResult
    {
        public CombatUnit Actor;
        public CombatUnit Target;
        public ActionType Action;
        public int Damage;
        public bool TargetWasDefending;
        public bool Valid;
        public string Message;
    }

    /// <summary>
    /// Fórmulas e regras de combate estáticas (puras, sem dependência do Unity).
    /// Dano = ATQ × multiplicador × (1 ± 10%) − DEF_alvo × 0.5 (mínimo 1).
    /// </summary>
    public static class CombatFormulas
    {
        public const float AttackMultiplier = 1.0f;
        public const float SpecialMultiplier = 1.8f;   // Lâmina Solar
        public const float UltimateMultiplier = 3.5f;  // Julgamento da Guardiã
        public const float Variance = 0.10f;
        public const float DefenseFactor = 0.5f;
        public const float DefendReduction = 0.5f;
        public const int SpecialCooldownTurns = 3;
        public const int EnergyPerAttack = 1;
        public const int EnergyPerDefend = 1;

        public static float MultiplierFor(ActionType action)
        {
            switch (action)
            {
                case ActionType.Special: return SpecialMultiplier;
                case ActionType.Ultimate: return UltimateMultiplier;
                case ActionType.Attack: return AttackMultiplier;
                default: return 0f;
            }
        }

        /// <summary>Calcula o dano bruto (antes da redução por Defesa do alvo).</summary>
        /// <param name="roll">Valor em [0,1) que define a variação de ±10%.</param>
        public static int ComputeDamage(int attack, int targetDefense, float multiplier, double roll)
        {
            double variance = 1.0 + (roll * 2.0 - 1.0) * Variance;
            double raw = attack * multiplier * variance - targetDefense * DefenseFactor;
            return Math.Max(1, (int)Math.Round(raw, MidpointRounding.AwayFromZero));
        }

        public static string DisplayName(ActionType action)
        {
            switch (action)
            {
                case ActionType.Attack: return "Ataque";
                case ActionType.Defend: return "Defesa";
                case ActionType.Special: return "Lâmina Solar";
                case ActionType.Ultimate: return "Julgamento da Guardiã";
                default: return action.ToString();
            }
        }

        public static bool CanPerform(CombatUnit actor, ActionType action)
        {
            if (actor == null || !actor.IsAlive) return false;
            switch (action)
            {
                case ActionType.Special: return actor.CanUseSpecial;
                case ActionType.Ultimate: return actor.CanUseUltimate;
                default: return true;
            }
        }

        /// <summary>
        /// Resolve uma ação completa, alterando o estado das unidades.
        /// Regras: Ataque e Defesa geram 1 Energia; Especial entra em recarga de 3 turnos;
        /// Suprema consome toda a Energia (requer 4).
        /// </summary>
        public static ActionResult Resolve(CombatUnit actor, CombatUnit target, ActionType action, Random rng)
        {
            var result = new ActionResult { Actor = actor, Target = target, Action = action };
            if (!CanPerform(actor, action) || target == null)
            {
                result.Message = $"{actor?.Name} não pode usar {DisplayName(action)} agora.";
                return result;
            }
            result.Valid = true;

            if (action == ActionType.Defend)
            {
                actor.SetDefending(true);
                actor.GainEnergy(EnergyPerDefend);
                result.Message = $"{actor.Name} assume postura defensiva.";
                return result;
            }

            double roll = rng != null ? rng.NextDouble() : 0.5;
            int raw = ComputeDamage(actor.Attack, target.Defense, MultiplierFor(action), roll);
            result.TargetWasDefending = target.IsDefending;
            result.Damage = target.TakeDamage(raw);

            switch (action)
            {
                case ActionType.Attack: actor.GainEnergy(EnergyPerAttack); break;
                case ActionType.Special: actor.StartSpecialCooldown(SpecialCooldownTurns); break;
                case ActionType.Ultimate: actor.ConsumeAllEnergy(); break;
            }

            result.Message = $"{actor.Name} usa {DisplayName(action)}! {target.Name} sofre {result.Damage} de dano"
                             + (result.TargetWasDefending ? " (defendido)." : ".");
            return result;
        }
    }
}
