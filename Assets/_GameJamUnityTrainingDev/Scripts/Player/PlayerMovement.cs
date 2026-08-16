using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]//このスクリプトがアタッチされているGameObjectには必ずRigidbody2Dのコンポーネントが必要(ないとエラー)
[RequireComponent(typeof(PlayerInput))]//このスクリプトがアタッチされているGameObjectには必ずPlayerInputのコンポーネントが必要(ないとエラー)
[RequireComponent(typeof(CapsuleCollider2D))]//このスクリプトがアタッチされているGameObjectには必ずCapsuleCollider2Dのコンポーネントが必要(ないとエラー)
public class PlayerMovement : MonoBehaviour
{
    private float moveInput;//入力を受け取る変数。floatなのはキーボードの左右移動の際に-1から1の範囲の数値で返ってくるため。
    private Rigidbody2D rb;//Rigidbody2Dのコンポーネント(物理演算に関する処理を行うためのコンポーネント)
    [SerializeField] private float moveSpeed = 5f; //移動速度。SerializeFieldはインスペクターで変更できるようにするための属性
    private void Awake()//ゲーム開始時に呼ばれる関数。今回は Rigidbody2Dのコンポーネントを取得するためだけに使っている。
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void OnMove(InputValue value)//プレイヤーの入力を受け取る関数。InputValueはインスペクターで設定する。入力があると自動で発火する。
    {
        // float型で値を取得（Aキーで -1、Dキーで 1 が入る）
        moveInput = value.Get<float>();
    }
    private void FixedUpdate()
    {
        // 取得したfloat値をそのまま左右移動の速度として適用
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);//linearVelocityは速度(Vector2はXとYの2つの成分を持つ)。y軸方向の速度は変えない(重力を維持する)
    }
}