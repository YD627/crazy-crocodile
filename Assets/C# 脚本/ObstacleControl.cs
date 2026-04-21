using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleControl : MonoBehaviour
{
    private PlayerControl pc;
    private Rigidbody2D rb;

    public float moveSpeed = 4f;
    // Start is called before the first frame update
    void Start()
    {
        pc = GameObject.FindWithTag("Player").GetComponent<PlayerControl>();
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // 如果玩家死亡，停止所有移动
        if (pc.hp < 1)
        {
            rb.velocity = Vector2.zero;
            return;
        }
        // 移除屏幕外时销毁
        if (transform.position.x < -12f)
        {
            Destroy(gameObject);
        }
        rb.velocity = new Vector2(-moveSpeed,rb.velocity.y);
    }
}
