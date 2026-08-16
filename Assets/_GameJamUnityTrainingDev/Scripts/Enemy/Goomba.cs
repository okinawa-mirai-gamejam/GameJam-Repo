using UnityEngine;

public class Goomba : EnemyBase
{
    [SerializeField] private int contactDamage = 1; //横や下から当たった時にプレイヤーへ与えるダメージ

    protected override void OnStomped()
    {
        // 踏まれたら消滅する
        Destroy(gameObject);
    }

    protected override void OnSideHit(GameObject player)
    {
        // 横や下から当たったらプレイヤーにダメージを与える
        var playerState = player.GetComponent<PlayerState>();
        if (playerState != null)
        {
            playerState.TakeDamage(contactDamage);
        }
    }
}
