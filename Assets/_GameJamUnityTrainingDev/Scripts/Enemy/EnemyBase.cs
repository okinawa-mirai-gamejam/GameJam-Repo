using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]//このスクリプトがアタッチされているGameObjectには必ずRigidbody2Dのコンポーネントが必要(ないとエラー)
public abstract class EnemyBase : MonoBehaviour
{
    [SerializeField] private bool isStompable = true; //インスペクターで「踏める敵かどうか」を設定する
    [SerializeField] private float bounceForce = 6f;   //踏んだ時にプレイヤーを跳ね返す力

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return; //Player以外との衝突は無視する

        if (isStompable && IsStompedFromAbove(collision))
        {
            // 上から踏まれた場合: プレイヤーを跳ね返し、敵ごとの「踏まれた時の処理」を呼ぶ
            Bounce(collision.rigidbody);
            OnStomped();
        }
        else
        {
            // isStompableがfalse、または横・下からの接触の場合: 敵ごとの「攻撃処理」を呼ぶ
            OnSideHit(collision.gameObject);
        }
    }

    // 衝突点の法線から、プレイヤーが頭上から踏んだかどうかを判定する
    private bool IsStompedFromAbove(Collision2D collision)
    {
        foreach (var contact in collision.contacts)
        {
            // 法線が下向き(-0.5以下)なら、プレイヤーは自分より上にいる = 踏まれた
            if (contact.normal.y < -0.5f)
            {
                return true;
            }
        }
        return false;
    }

    // 踏んだ瞬間、プレイヤーを少し上に跳ね返す(全ての踏める敵に共通の処理)
    private void Bounce(Rigidbody2D playerRb)
    {
        if (playerRb == null) return;
        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, bounceForce);
    }

    // 踏まれた時の処理(消滅、変身など)は敵ごとに異なるため、派生クラスで実装する
    protected abstract void OnStomped();

    // 横や下から接触した時の処理(プレイヤーへの攻撃)は敵ごとに異なるため、派生クラスで実装する
    protected abstract void OnSideHit(GameObject player);
}
