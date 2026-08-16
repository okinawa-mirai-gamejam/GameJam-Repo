using UnityEngine;

public class PlayerState : MonoBehaviour
{
    [SerializeField] private int maxHp = 3; //プレイヤーの最大HP

    public int CurrentHp { get; private set; } //現在のHP(外部からは読み取り専用)

    private void Awake()
    {
        CurrentHp = maxHp;
    }

    // 敵などから呼ばれる、被ダメージ処理
    public void TakeDamage(int amount)
    {
        if (CurrentHp <= 0) return; //既にHPが0なら何もしない

        CurrentHp -= amount;
        Debug.Log($"Player took {amount} damage. HP: {CurrentHp}");

        if (CurrentHp <= 0)
        {
            CurrentHp = 0;
            // TODO: ゲームオーバー処理は別途実装
        }
    }
}
