using UnityEngine;

// INHERITANCE — CharacterBaseを継承
public class Mage : CharacterBase
{
    private int maxMana;
    private int currentMana;

    // ENCAPSULATION — manaも0未満にならないよう保護
    public int CurrentMana
    {
        get => currentMana;
        private set => currentMana = Mathf.Clamp(value, 0, maxMana);
    }

    public Mage(string name, int maxHp, int maxMana) : base(name, maxHp)
    {
        this.maxMana = maxMana;
        CurrentMana = maxMana;
    }

    // POLYMORPHISM — 親クラスのAttack()をoverride
    public override void Attack(CharacterBase target)
    {
        // マナが足りる場合は魔法攻撃
        if (CurrentMana >= 20)
        {
            CurrentMana -= 20;
            Debug.Log($"{Name} casts a spell! (Mana: {CurrentMana}/{maxMana})");
            target.TakeDamage(35);
        }
        // マナ不足の場合は弱攻撃に切り替え
        else
        {
            Debug.Log($"{Name} has no mana! Uses a weak attack.");
            target.TakeDamage(10);
        }
    }
}