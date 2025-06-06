using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Player_ULM : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator anim;
    [SerializeField] private float speed = 6f;
    [SerializeField] private LayerMask layerground;
    [SerializeField] private float jumpForce = 450f;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Image[] hearts;
    [SerializeField] private Tsunami tsunami;
    [SerializeField] private Text coinText;

    private int lives = 3;
    public int coinCount = 0;
    private bool isGrounded = false;
    private float horizontal;
    private string currentAnimName;
    private bool isDie = false;
    private Vector3 initialPlayerPosition;
    private float lastHorizontal = 1f;

    void Start()
    {
        Time.timeScale = 1;
        coinText.text = 0.ToString();
        initialPlayerPosition = transform.position;
        UpdateHeartsUI();
        if (tsunami == null)
        {
            tsunami = FindObjectOfType<Tsunami>();
            if (tsunami == null)
                Debug.LogError("Tsunami not found in scene!");
        }
    }

    void Update()
    {
        if (isDie) return;

        isGrounded = CheckGrounded();
        horizontal = Input.GetAxisRaw("Horizontal");

        if (IsTouchingWall() && !isGrounded) horizontal = 0;

        if (!IsTouchingWall()) rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);

        if (isGrounded && Input.GetKeyDown(KeyCode.Space)) Jump();

        if (horizontal != 0)
        {
            transform.rotation = (horizontal > 0) ? Quaternion.Euler(0, 0, 0) : Quaternion.Euler(0, 180, 0);
            lastHorizontal = horizontal;
        }

        UpdateAnimation();
        Move();
    }

    void Move()
    {
        float airControl = isGrounded ? 1f : 0.6f;
        rb.velocity = new Vector2(horizontal * speed * airControl, rb.velocity.y);
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, 0);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);  
        AudioManager.instance.SFXMusic("Jump"); 
    }

    bool CheckGrounded()
    {
        float raycastDistance = 1.1f;
        return Physics2D.Raycast(transform.position, Vector3.down, raycastDistance, layerground);
    }

    void UpdateAnimation()
    {
        if (isGrounded)
            ChangeAnim((Mathf.Abs(horizontal) > 0.01f) ? "run" : "idle");
        else
            ChangeAnim((rb.velocity.y > 0) ? "jump" : "fall");
    }

    void ChangeAnim(string animName)
    {
        if (currentAnimName != animName)
        {
            anim.ResetTrigger(currentAnimName);
            currentAnimName = animName;
            anim.SetTrigger(currentAnimName);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            coinCount++;
            collision.gameObject.SetActive(false);
            AudioManager.instance.SFXMusic("Coin"); // Thêm âm thanh khi nhặt coin

            // Cập nhật coin vào Game.Instance
            if (Game.Instance != null)
            {
                Game.Instance.AddCoins(1);
            }

            coinText.text = coinCount.ToString();
        }
        else if (collision.CompareTag("DeathZone"))
        {
            AudioManager.instance.SFXMusic("Die"); // Thêm âm thanh khi chết
            LoseLife();
        }
    }

    void LoseLife()
    {
        if (isDie) return;

        lives--;
        UpdateHeartsUI();
        isDie = true;
        ChangeAnim("die");

        if (lives > 0)
            Invoke(nameof(ResetGameState), 1f);
        else
            Invoke(nameof(ShowGameOver), 1f);
    }

    private bool IsTouchingWall()
    {
        float raycastDistance = 0.6f;

        // Kiểm tra cả bên trái và bên phải
        RaycastHit2D hitRight = Physics2D.Raycast(transform.position, Vector2.right, raycastDistance, layerground);
        RaycastHit2D hitLeft = Physics2D.Raycast(transform.position, Vector2.left, raycastDistance, layerground);

        // Vẽ debug ray để kiểm tra trong Scene
        Debug.DrawLine(transform.position, transform.position + Vector3.right * raycastDistance, Color.red);
        Debug.DrawLine(transform.position, transform.position + Vector3.left * raycastDistance, Color.red);

        return hitRight.collider != null || hitLeft.collider != null;
    }

    void UpdateHeartsUI()
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].enabled = (i < lives);
    }

    void ShowGameOver()
    {
        AudioManager.instance.SFXMusic("Lose"); // Thêm âm thanh khi game over
        gameOverPanel.SetActive(true);

        // Lưu coinCount vào Game hoặc PlayerPrefs
        if (Game.Instance != null)
        {
            Game.Instance.AddCoins(coinCount);
        }
        else
        {
            Game.StoreTempCoins(coinCount); // Lưu tạm vào PlayerPrefs
        }
    }

    public bool IsDead() => isDie;

    void ResetGameState()
    {
        transform.position = initialPlayerPosition;
        rb.velocity = Vector2.zero;
        isDie = false;
        ChangeAnim("idle");
        if (tsunami != null)
        {
            tsunami.ResetPosition();
        }
    }
}