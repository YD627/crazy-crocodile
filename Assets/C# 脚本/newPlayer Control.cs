using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class newPlayerControl : MonoBehaviour
{
    // --- 公共变量，可以在 Unity 编辑器中调整 ---
    public int hp = 1;
    public TextMeshPro restartText;

    [Header("移动设置")]
    public float moveSpeed = 5f; // 玩家移动速度

    [Header("跳跃设置")]
    public float jumpForce = 400f; // 跳跃力
    public int maxJumps = 2; // 最大跳跃次数

    [Header("物理设置")]
    public float normalGravityScale = 1f; // 正常的重力
    public float fallingGravityScale = 3f; // 下落时的重力

    // --- 私有变量 ---
    private Animator animator;
    private Rigidbody2D rBody;
    private SpriteRenderer sRenderer;
    private bool isGameOver = false;
    private int jumpsLeft; // 剩余跳跃次数


    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        rBody = GetComponent<Rigidbody2D>();
        sRenderer = GetComponent<SpriteRenderer>();

        // 确保必要的组件存在
        if (sRenderer == null)
        {
            Debug.LogError("PlayerControl script requires a SpriteRenderer component.");
        }
        if (rBody == null)
        {
            Debug.LogError("PlayerControl script requires a Rigidbody2D component.");
        }
        // 隐藏重启游戏的标志
        if (restartText != null)
        {
            restartText.gameObject.SetActive(false);
        }

        rBody.gravityScale = normalGravityScale;
    }

    // Update is called once per frame
    void Update()
    {
        // 游戏结束时的逻辑
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
            }
            return;
        }

        // 检查玩家是否死亡
        if (hp <= 0)
        {
            isGameOver = true;
            if (animator != null)
            {
                animator.SetBool("Die", true);
            }
            // 确保播放死亡音效
            AudioManager.Instance.PlayDie();
            return;
        }

        // --- 玩家左右移动逻辑 ---
        float horizontal = Input.GetAxis("Horizontal");

        rBody.velocity = new Vector2(horizontal * moveSpeed, rBody.velocity.y);

        // 使用 flipX 来翻转 Sprite Renderer
        if (sRenderer != null)
        {
            if (horizontal > 0)
            {
                sRenderer.flipX = false;
            }
            else if (horizontal < 0)
            {
                sRenderer.flipX = true;
            }
        }

        // 更新跑步动画状态
        if (animator != null)
        {
            if (Mathf.Abs(horizontal) > 0.1f)
            {
                animator.SetBool("isRun", true);
            }
            else
            {
                animator.SetBool("isRun", false);
            }
        }


        // --- 跳跃逻辑 ---
        if (Input.GetKeyDown(KeyCode.UpArrow) && jumpsLeft > 0)
        {
            rBody.velocity = new Vector2(rBody.velocity.x, 0);
            rBody.AddForce(Vector2.up * jumpForce);

            if (animator != null)
            {
                animator.SetBool("isJump", true);
            }
            AudioManager.Instance.PlayJump();

            jumpsLeft--;
        }

        // --- 跳跃后加速下落逻辑 ---
        if (rBody.velocity.y < 0)
        {
            rBody.gravityScale = fallingGravityScale;
        }
        else
        {
            rBody.gravityScale = normalGravityScale;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.tag == "Ground")
        {
            if (animator != null)
            {
                animator.SetBool("isJump", false);
            }
            jumpsLeft = maxJumps;
        }
        if (collision.collider.tag == "Monster")
        {
            hp--;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.tag == "Ground")
        {
            if (animator != null)
            {
                animator.SetBool("isJump", true);
            }
        }
    }

    // 重新开始游戏
    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}