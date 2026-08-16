using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]//このスクリプトがアタッチされているGameObjectには必ずSpriteRendererのコンポーネントが必要(ないとエラー)
[RequireComponent(typeof(BoxCollider2D))]//このスクリプトがアタッチされているGameObjectには必ずBoxCollider2Dのコンポーネントが必要(ないとエラー)
public class QuestionBlock : MonoBehaviour
{
    [SerializeField] private Sprite usedSprite; //使用済み(空)になった時のスプライト
    [SerializeField] private GameObject spawnPrefab; //叩いた時に出現させるアイテムのプレハブ
    [SerializeField] private Vector2 spawnOffset = new Vector2(0f, 1f); //ブロックの位置からのズレ(出現位置)

    private SpriteRenderer spriteRenderer;
    private bool isUsed; //既に使用済みかどうか

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isUsed) return; //使用済みなら何もしない
        if (!collision.gameObject.CompareTag("Player")) return; //Player以外との衝突は無視する

        if (IsHitFromBelow(collision))
        {
            isUsed = true;
            spriteRenderer.sprite = usedSprite; //見た目を使用済みスプライトに切り替える
            SpawnItem();
        }
    }

    // ブロックの真上(spawnOffset分ズラした位置)にアイテムを生成する
    private void SpawnItem()
    {
        if (spawnPrefab == null) return;

        Vector3 spawnPosition = transform.position + (Vector3)spawnOffset;
        Instantiate(spawnPrefab, spawnPosition, Quaternion.identity);
    }

    // 接触点の法線から、プレイヤーが下から頭突きしたかどうかを判定する
    private bool IsHitFromBelow(Collision2D collision)
    {
        foreach (var contact in collision.contacts)
        {
            // 法線が上向き(0.5以上)なら、プレイヤーは自分より下にいる = 下から叩いた
            if (contact.normal.y > 0.5f)
            {
                return true;
            }
        }
        return false;
    }
}
