using UnityEngine;

namespace AmazoniaRPG.V010
{
    /// <summary>
    /// Dados de habilidade configuráveis no Editor (Create > AmazoniaRPG > V010 > Ability).
    /// Na demo v0.1.0 os valores efetivos vêm de CombatFormulas; este asset serve para
    /// nomes/descrições/cores na UI e para migração futura de regras para dados.
    /// Se nenhum asset for atribuído, use AbilityData.CreateDefault(action).
    /// </summary>
    [CreateAssetMenu(fileName = "Ability", menuName = "AmazoniaRPG/V010/Ability")]
    public class AbilityData : ScriptableObject
    {
        public ActionType actionType = ActionType.Attack;
        public string displayName = "Ataque";
        [TextArea] public string description = "";
        [Min(0f)] public float damageMultiplier = 1f;
        [Min(0)] public int cooldownTurns = 0;
        [Min(0)] public int energyCost = 0;
        [Min(0)] public int energyGain = 0;
        public Color uiColor = Color.white;

        /// <summary>Cria uma instância em memória com os valores da especificação v0.1.0.</summary>
        public static AbilityData CreateDefault(ActionType action)
        {
            var a = CreateInstance<AbilityData>();
            a.actionType = action;
            a.displayName = CombatFormulas.DisplayName(action);
            a.damageMultiplier = CombatFormulas.MultiplierFor(action);
            switch (action)
            {
                case ActionType.Attack:
                    a.description = "Golpe básico. Gera 1 Energia.";
                    a.energyGain = CombatFormulas.EnergyPerAttack;
                    a.uiColor = new Color(0.85f, 0.85f, 0.85f);
                    break;
                case ActionType.Defend:
                    a.description = "Reduz em 50% o próximo dano. Gera 1 Energia.";
                    a.energyGain = CombatFormulas.EnergyPerDefend;
                    a.uiColor = new Color(0.45f, 0.7f, 1f);
                    break;
                case ActionType.Special:
                    a.description = "180% de dano. Recarga de 3 turnos.";
                    a.cooldownTurns = CombatFormulas.SpecialCooldownTurns;
                    a.uiColor = new Color(1f, 0.75f, 0.2f);
                    break;
                case ActionType.Ultimate:
                    a.description = "350% de dano. Requer 4 Energia.";
                    a.energyCost = CombatUnit.MaxEnergy;
                    a.uiColor = new Color(0.4f, 1f, 0.5f);
                    break;
            }
            return a;
        }
    }
}
