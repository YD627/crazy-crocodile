using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerControl : MonoBehaviour
{
    // --- 公共变量，可以在 Unity 编辑器中调整 ---
    public int hp = 1;
    public BGControl BGControl;
    public TextMeshProUGUI restartText;
    public TextMeshProUGUI scoreText;

    [Header("跳跃设置")]
    public float jumpForce = 400f; // 跳跃力
    public int maxJumps = 2; // 最大跳跃次数

    [Header("物理设置")]
    public float normalGravityScale = 1f; // 正常的重力
    public float fallingGravityScale = 3f; // 下落时的重力

    // --- 私有变量 ---
    private Animator animator;
    private Rigidbody2D rBody;
    private bool isGround;
    private bool isGameOver = false;
    private float score = 0f;


    private int jumpsLeft; // 剩余跳跃次数

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        rBody = GetComponent<Rigidbody2D>();

        // 初始化时，确保 UI 和重力设置正确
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

        // 游戏进行中的逻辑

        // 实时增加得分
        score += Time.deltaTime;
        UpdateScoreUI();

        // 检查玩家是否死亡
        if (hp <= 0)
        {
            isGameOver = true;
            animator.SetBool("Die", true);
            // 确保播放死亡音效
            AudioManager.Instance.PlayDie();

            if (restartText != null)
            {
                restartText.gameObject.SetActive(true);
            }
            return;
        }

        // --- 玩家移动逻辑 ---
        float horizontal = Input.GetAxis("Horizontal");
        if (horizontal != 0)
        {
            animator.SetBool("isRun", true);
            BGControl.move(horizontal);
        }
        else
        {
            animator.SetBool("isRun", false);
        }

        // --- 二段跳逻辑 ---
        if (Input.GetKeyDown(KeyCode.UpArrow) && jumpsLeft > 0)
        {
            // 清除之前的垂直速度，这样每次跳跃力都是一致的
            rBody.velocity = new Vector2(rBody.velocity.x, 0);

            rBody.AddForce(Vector2.up * jumpForce);
            animator.SetBool("isJump", true);
            AudioManager.Instance.PlayJump();

            jumpsLeft--; // 每次跳跃后减少剩余次数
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
            isGround = true;
            animator.SetBool("isJump", false);
            // 落地时重置跳跃次数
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
            isGround = false;
            animator.SetBool("isJump", true);
        }
    }

    // 更新得分UI的方法
    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + Mathf.FloorToInt(score).ToString();
        }
    }

    // 重新开始游戏
    void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}