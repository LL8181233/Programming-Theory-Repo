using UnityEngine;

// INHERITANCE — CharacterBaseを継承
public class Archer : CharacterBase
{
    private float criticalChance;

    public Archer(string name, int maxHp, float criticalChance) : base(name, maxHp)
    {
        // クリティカル率を0.0〜1.0の範囲に制限
        this.criticalChance = Mathf.Clamp01(criticalChance);
    }

    // POLYMORPHISM — 親クラスのAttack()をoverride
    public override void Attack(CharacterBase target)//targetはAttack() に渡される攻撃対象のキャラクター
    {
        int damage = 20;

        // 乱数がクリティカル率を下回ればクリティカルヒット
        if (Random.value < criticalChance)
        {
            damage *= 2;
            Debug.Log($"{Name} shoots a critical arrow!");
        }
        else
        {
            Debug.Log($"{Name} shoots an arrow!");
        }

        target.TakeDamage(damage);
    }
}