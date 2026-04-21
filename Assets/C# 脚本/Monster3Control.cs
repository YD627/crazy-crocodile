using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Monster3Control : MonoBehaviour
{
    private PlayerControl pc;
    private Rigidbody2D rb;

    // 移动速度，替代了 transform.Translate
    public float moveSpeed = 4f;
    // 跳跃力
    public float jumpForce = 5f;

    // 随机跳跃时间间隔的最小值
    public float minJumpInterval = 2f;
    // 随机跳跃时间间隔的最大值
    public float maxJumpInterval = 4f;

    // Start is called before the first frame update
    void Start()
    {
        pc = GameObject.FindWithTag("Player").GetComponent<PlayerControl>();
        // 获取 Rigidbody2D 组件
        rb = GetComponent<Rigidbody2D>();
        // 启动跳跃协程
        StartCoroutine(JumpRoutine());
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

        // 使用 Rigidbody2D.velocity 控制水平移动
        // 保留当前的垂直速度（跳跃或下落）
        rb.velocity = new Vector2(-moveSpeed, rb.velocity.y);
    }

    // 处理定时跳跃的协程
    IEnumerator JumpRoutine()
    {
        // 循环执行
        while (true)
        {
            // 在指定范围内生成一个随机等待时间
            float randomJumpTime = Random.Range(minJumpInterval, maxJumpInterval);
            // 等待
            yield return new WaitForSeconds(randomJumpTime);

            // 如果玩家还活着，则执行跳跃
            if (pc.hp >= 1)
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }
    }
}