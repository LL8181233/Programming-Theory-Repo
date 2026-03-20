using UnityEngine;

// INHERITANCE
public abstract class CharacterBase
{
    // ENCAPSULATION
    public string Name { get; private set; }
    public int MaxHp { get; private set; }

    private int currentHp;
    public int CurrentHp
    {
        get => currentHp;
        // 0未満・MaxHp超えを防ぐバリデーション
        private set => currentHp = Mathf.Clamp(value, 0, MaxHp);
    }

    public CharacterBase(string name, int maxHp)
    {
        Name = name;
        MaxHp = maxHp;
        CurrentHp = maxHp;// 初期HPは最大値からスタート
    }

    // ABSTRACTION
    // ダメージ計算・死亡チェック・ログ出力をまとめて処理
    public void TakeDamage(int amount)
    {
        CurrentHp -= amount;
        Debug.Log($"{Name} took {amount} damage! (HP: {CurrentHp}/{MaxHp})");
        if (CurrentHp <= 0) Die();
    }

    public void ShowStatus()
    {
        Debug.Log($"[{Name}] HP: {CurrentHp}/{MaxHp}");
    }

    private void Die()
    {
        Debug.Log($"{Name} has been defeated!");
    }

    // POLYMORPHISM — 各サブクラスで必ずoverrideする
    public abstract void Attack(CharacterBase target);
}