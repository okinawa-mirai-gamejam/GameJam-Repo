using System.Collections.Generic;
using UnityEngine;

public class JudgeOnGround : MonoBehaviour
{
    private List<ContactPoint2D> contacts = new();
    
    // 外部（PlayerMovementなど）から接地しているかを読み取るプロパティ
    public bool isGrounded { get; private set; }
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    
    private void FixedUpdate()
    {
        // 現在Rigidbody2Dが衝突している情報をすべて取得
        rb.GetContacts(contacts);
        
        isGrounded = false;
        
        // すべての衝突箇所をチェックする
        foreach (var c in contacts)
        {
            // 衝突の法線（押し返す向き）のY軸が0.7以上（約45度以上の坂道〜平地）なら地面とみなす
            if (c.normal.y > 0.7f)
            {
                isGrounded = true;
                break; // 地面が見つかればループを抜ける
            }
        }
    }
}
