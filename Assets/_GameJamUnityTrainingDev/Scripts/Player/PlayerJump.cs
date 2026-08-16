using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]//このスクリプトがアタッチされているGameObjectには必ずRigidbody2Dのコンポーネントが必要
[RequireComponent(typeof(PlayerInput))]//このスクリプトがアタッチされているGameObjectには必ずPlayerInputのコンポーネントが必要
[RequireComponent(typeof(JudgeOnGround))]//このスクリプトがアタッチされているGameObjectには必ず接地判定コンポーネントが必要
public class PlayerJump : MonoBehaviour
{
    private Rigidbody2D rb;
    private JudgeOnGround judgeOnGround;

    [SerializeField] private float jumpForce = 8f; //ジャンプ力

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        judgeOnGround = GetComponent<JudgeOnGround>();
    }

    private void OnJump(InputValue value)//PlayerInputのJumpアクションが押されたときに自動で呼ばれる関数
    {
        // ボタンが「押された」瞬間であり、かつ「地面に接地している」場合のみジャンプする
        if (value.isPressed && judgeOnGround.isGrounded)
        {
            // Y軸方向にジャンプ力を与える
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }
}
