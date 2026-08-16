using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]//このスクリプトがアタッチされているGameObjectには必ずRigidbody2Dのコンポーネントが必要(ないとエラー)
public class EnemyWalker : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f; //歩く速さ

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true; //物理演算で勝手に回転(転倒)しないようにする
    }

    private void FixedUpdate()
    {
        // 常に左方向へ一定速度で歩き続ける。Y速度はそのまま(重力を維持する)
        rb.linearVelocity = new Vector2(-moveSpeed, rb.linearVelocity.y);
    }
}
