using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialMonster3Control : MonoBehaviour
{
    private Rigidbody2D rb;
    private newPlayerControl pc;

    public float jumpForce = 5f;
    // 随机跳跃时间间隔的最小值
    public float minJumpInterval = 2f;
    // 随机跳跃时间间隔的最大值
    public float maxJumpInterval = 4f;
    // Start is called before the first frame update
    void Start()
    {
        pc = GameObject.FindWithTag("Player").GetComponent<newPlayerControl>();
        rb = GetComponent<Rigidbody2D>();
        // 启动协程
        StartCoroutine(JumpRountine());
    }

    // Update is called once per frame
    void Update()
    {
        if(pc.hp < 1)
        {
            rb.velocity = Vector2.zero;
            return;
        }

    }
    IEnumerator JumpRountine()
    {
        while (true)
        {
            float randomJumpTime = Random.Range(minJumpInterval, maxJumpInterval);
            // 等待
            yield return new WaitForSeconds(randomJumpTime);

            if (pc.hp >= 1)
            {
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
        }
    }
}
