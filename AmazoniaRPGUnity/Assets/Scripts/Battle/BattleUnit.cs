using UnityEngine;

namespace AmazoniaRPG.Battle
{
    public class BattleUnit : MonoBehaviour
    {
        public string DisplayName;
        public bool IsHero;
        public int MaxHp = 20;
        public int Hp = 20;
        public int AttackPower = 5;
        public bool IsAlive => Hp > 0;

        public void TakeDamage(int amount)
        {
            if (!IsAlive) return;
            Hp = Mathf.Max(0, Hp - amount);
        }

        public int RollAttack()
        {
            // small variance to make battles less static
            return Mathf.Max(1, AttackPower + Random.Range(-1, 2));
        }
    }
}
