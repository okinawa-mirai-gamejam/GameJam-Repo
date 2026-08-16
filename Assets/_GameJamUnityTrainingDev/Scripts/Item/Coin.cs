using UnityEngine;

[RequireComponent(typeof(Collider2D))]//このスクリプトがアタッチされているGameObjectには必ずCollider2Dのコンポーネントが必要(ないとエラー)
public class Coin : MonoBehaviour
{
    public enum CoinState
    {
        Idle, //プレイヤーの接触を待つ通常状態
        Get   //出現直後に自動で回収される状態(？ブロックからの出現用)
    }

    [SerializeField] private CoinState initialState = CoinState.Idle; //インスペクターで指定する初期状態

    private bool isCollected; //獲得処理が二重に走らないようにするフラグ

    private void Start()
    {
        // InitialStateがGetの場合、出現した次のフレームで自動的に獲得処理を行う
        if (initialState == CoinState.Get)
        {
            Collect();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return; //Player以外との接触は無視する

        Collect();
    }

    // コイン獲得処理(ログ出力と自身の消滅)
    private void Collect()
    {
        if (isCollected) return;
        isCollected = true;

        Debug.Log("コインを獲得しました！");
        Destroy(gameObject);
    }
}
