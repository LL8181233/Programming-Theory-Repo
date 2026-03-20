using UnityEngine;

public class BattleManager : MonoBehaviour
{
    void Start()
    {
        // キャラクターを生成
        // Archer: 名前, HP, クリティカル率（0.3 = 30%）
        Archer archer = new Archer("Robin", 100, 0.3f);
        // Mage: 名前, HP, 最大マナ
        Mage mage = new Mage("Merlin", 80, 60);

        Debug.Log("=== Battle Start! ===");
        archer.ShowStatus();
        mage.ShowStatus();
        Debug.Log("---------------------");

        // どちらかが倒れるまでターン制で攻撃
        int turn = 1;
        while (archer.CurrentHp > 0 && mage.CurrentHp > 0)
        {
            Debug.Log($"--- Turn {turn} ---");
            archer.Attack(mage);
            if (mage.CurrentHp <= 0) break;
            mage.Attack(archer);
            turn++;
        }

        Debug.Log("=== Battle End! ===");
        archer.ShowStatus();
        mage.ShowStatus();
    }
}