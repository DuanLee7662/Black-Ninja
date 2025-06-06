using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player : Character
{

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float speed = 10f;
    [SerializeField] private LayerMask layerground;
    [SerializeField] private float jumpForce = 10f; // Define jumpForce with an appropriate value
    [SerializeField] private Kunai kunaiPrefab;
    [SerializeField] private Transform throwPoint;
    [SerializeField] private GameObject attackArea;
    [SerializeField] private int lives = 3; // Số mạng tối đa
    [SerializeField] private int shield = 0;
    [SerializeField] private GameObject gameOverPanel; // UI Game Over
    [SerializeField] private GameObject winPanel; // UI Win Game
    [SerializeField] private GameObject heartPrefab; // Prefab trái tim
    [SerializeField] private GameObject[] shieldPrefabs; // Mảng chứa 3 Prefab Shield
    private List<GameObject> activeShields = new List<GameObject>(); // Danh sách các Shield đang hiển thị

    [SerializeField] private Image[] hearts;


    private int gainLives = 0; // Số mạng phụ nhận từ HeartPick

    private bool isGrounded = false;
    private bool isJumping = false;
    private bool isAttacking = false;
    private bool isThrowing = false;

    private Vector3 savePoint;
    private Dictionary<GameObject, Vector3> initialPositions = new Dictionary<GameObject, Vector3>();

    private bool isDie = false;

    private float horizontal;

    void Update()
    {
        if (isDie)
        {
            return;
        }

        isGrounded = CheckGrounded();
        horizontal = Input.GetAxisRaw("Horizontal");

        if (isAttacking || isThrowing)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
            return;
        }

        if (isGrounded)
        {
            if (isJumping)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
            {
                Jump();
            }

            if (Mathf.Abs(horizontal) > 0.01f && isGrounded)
            {
                ChangeAnim("run");
            }
        }

        if (Input.GetMouseButton(0) && isGrounded)
        {
            Attack();
        }

        if (Input.GetMouseButton(1) && isGrounded)
        {
            Throw();
        }

        if (IsTouchingWall() && !isGrounded)
        {
            horizontal = 0; // Chặn nhân vật di chuyển khi chạm tường
        }

        if (!IsTouchingWall()) // Chỉ di chuyển nếu không chạm tường
        {
            rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
        }


        if (!isGrounded && rb.velocity.y < 0)
        {
            ChangeAnim("fall");
        }

        if (isGrounded)
        {
            isJumping = false; // Đặt lại trạng thái Jump khi Player chạm đất
        }

        if (Mathf.Abs(horizontal) > 0.01f && isGrounded)
        {
            ChangeAnim("run");
            rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
            transform.rotation = horizontal > 0 ? Quaternion.Euler(0, 0, 0) : Quaternion.Euler(0, 180, 0);

        }

        else if (isGrounded && !isDie && !isAttacking && !isThrowing && Mathf.Abs(rb.velocity.y) < 0.1f)
        {
            ChangeAnim("idle");
            rb.velocity = Vector2.zero;


        }
        else if (Mathf.Abs(horizontal) > 0.01f && !isGrounded)
        {
            rb.velocity = new Vector2(horizontal * speed, rb.velocity.y);
            transform.rotation = horizontal > 0 ? Quaternion.Euler(0, 0, 0) : Quaternion.Euler(0, 180, 0);
        }
        else if (!isGrounded)
        {
            rb.velocity = new Vector2(0, rb.velocity.y);
        }
    }

    public override void OnInit()
    {
        Time.timeScale = 1; // Đảm bảo game chạy bình thường sau khi restart
        if (lives <= 0)
        {
            ShowGameOver(); // Nếu hết mạng thì hiện màn hình Game Over
            return;
        }

        base.OnInit();
        isDie = false;
        attackArea.SetActive(false); // Đảm bảo Attack Area bị tắt khi reset game

        transform.position = savePoint;
        ChangeAnim("idle");

        SavePoint();

        UIManager.Instance.SetCoin(Coin);
    }

    public override void OnDespawn()
    {
        base.OnDespawn();
        OnInit();
    }

    // Hàm xử lý khi player die
    protected override void OnDeath()
    {
        base.OnDeath();
        isDie = true;

        isAttacking = false;
        isThrowing = false;
        DeActiveAttack();
        AudioManager.instance.SFXMusic("Die"); // Thêm âm thanh khi Player chết
        ChangeAnim("die");
        rb.velocity = Vector2.zero;

        if (gainLives > 0) // Nếu có mạng phụ, trừ mạng phụ trước
        {
            gainLives--;
            heartPrefab.SetActive(false); // Ẩn trái tim khi mất mạng phụ
            UpdateHeartsUI();
            Invoke(nameof(ResetGameObjects), 1f);
        }
        else if (lives > 1) // Nếu không còn mạng phụ, trừ mạng chính
        {
            lives--;
            UpdateHeartsUI();
            Invoke(nameof(ResetGameObjects), 1f);
        }
        else
        {
            lives--;
            UpdateHeartsUI();
            Invoke(nameof(ShowGameOver), 1f);
        }
    }



    // Hàm xử lý khi player bị đánh
    public override void OnHit(float damage)
    {
        if (shield > 0) // Nếu còn Shield, mất Shield trước
        {
            LoseShield();
        }
        else // Nếu hết Shield, mất HP
        {
            base.OnHit(damage);
        }
    }


    // Hàm xử lý reset game khi player die 
    private void ResetGameObjects()
    {
        // Đặt lại vị trí cho tất cả các object đã lưu
        foreach (var item in initialPositions)
        {
            item.Key.transform.position = item.Value;
            Rigidbody2D rb = item.Key.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero; // Reset vận tốc để tránh bị trượt
            }
        }
    }

    // Hàm xử lý khi player nhặt được mạng phụ
    public void GainLife()
{
    if (lives < 3) 
    {
        lives++; // Tăng mạng chính nếu chưa đủ 3
    }
    else if (gainLives == 0) // Khi mạng chính đủ 3 mới xét mạng phụ
    {
        gainLives = 1;
        heartPrefab.SetActive(true); // Hiển thị trái tim cho mạng phụ
    }
    UpdateHeartsUI();
}


    // Hàm xử lý khi player nhặt được Khiên
    public void GainShield()
    {
        if (shield < 3) // Giới hạn tối đa 3 Shield
        {
            shieldPrefabs[shield].SetActive(true); // Bật hình ảnh Shield tương ứng
            shield++; // Tăng số lượng Shield hiện có
        }
    }


    // Hàm xử lý khi mất khiên
    public void LoseShield()
    {
        if (shield > 0)
        {
            shield--; // Giảm số lượng Shield
            shieldPrefabs[shield].SetActive(false); // Tắt Shield tương ứng
        }
    }



    //Update UI số lượng mạng của player
    private void UpdateHeartsUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].enabled = (i < lives + gainLives); // Hiển thị cả mạng chính và mạng phụ
        }
    }


    // Hàm xử lý khi player hết mạng
    private void ShowGameOver()
    {
        AudioManager.instance.SFXMusic("Lose"); // Thêm âm thanh khi Game Over
        gameOverPanel.SetActive(true);

    }

    // Hàm xử lý khi player chạm tường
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




    private bool CheckGrounded()
    {
        float raycastDistance = 1.1f; // Adjust this value if necessary
        Vector3 raycastOrigin = transform.position;
        Vector3 raycastDirection = Vector3.down;

        Debug.DrawLine(raycastOrigin, raycastOrigin + raycastDirection * raycastDistance, Color.red);
        RaycastHit2D hit = Physics2D.Raycast(raycastOrigin, raycastDirection, raycastDistance, layerground);
        return hit.collider != null;
    }

    public void Attack()
    {
        if (isDie) return; // Prevent attack if dead

        isAttacking = true;
        ChangeAnim("attack");
        AudioManager.instance.SFXMusic("Attack"); // Thêm âm thanh khi tấn công
        Invoke(nameof(ResetAttack), 0.5f);
        ActiveAttack();
        Invoke(nameof(DeActiveAttack), 0.5f);
    }

    public void Throw()
    {
        if (isDie) return; // Prevent throw if dead

        if (!isThrowing)
        {
            StartCoroutine(ThrowKunai());
        }
    }

    private IEnumerator ThrowKunai()
    {
        isThrowing = true;
        ChangeAnim("throw");
        AudioManager.instance.SFXMusic("Attack"); // Thêm âm thanh khi ném kunai

        yield return new WaitForSeconds(0.25f); // Wait 0.25s before creating kunai

        Instantiate(kunaiPrefab, throwPoint.position, throwPoint.rotation);

        yield return new WaitForSeconds(0.25f); // Wait another 0.25s to complete the animation

        isThrowing = false; // Reset throwing state after completion
        ChangeAnim("idle"); // Return to idle after throwing
    }

    public void Jump()
    {
        if (isDie) return; // Prevent jump if dead
        AudioManager.instance.SFXMusic("Jump"); // Thêm âm thanh khi nhảy
        isJumping = true;
        ChangeAnim("jump");
        rb.AddForce(Vector2.up * jumpForce);
        
    }


    private void ResetAttack()
    {
        isAttacking = false;
        isThrowing = false;

        if (!isDie) // Chỉ đặt về idle nếu chưa chết
        {
            ChangeAnim("idle");
        }
    }


    internal void SavePoint()
    {
        savePoint = transform.position;
    }

    private void ActiveAttack()
    {
        attackArea.SetActive(true);
    }

    private void DeActiveAttack()
    {
        attackArea.SetActive(false);
    }

    private void ShowWinScreen()
    {
        winPanel.SetActive(true); // Hiện UI Win Game
        Time.timeScale = 0; // Dừng game
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            AddCoin(1); //Thêm 1 coin khi nhặt được
            AudioManager.instance.SFXMusic("Coin"); // Thêm âm thanh khi nhặt coin
            Destroy(collision.gameObject);
        }


        if (collision.gameObject.tag == "DeathZone")
        {
            if (!isDie) // Kiểm tra nếu chưa chết thì mới xử lý
            {
                isDie = true;
                ChangeAnim("die");
                AudioManager.instance.SFXMusic("Die"); // Thêm âm thanh khi chết
                OnDeath(); // Gọi OnDeath(), trừ mạng chỉ thực hiện ở đây
            }
        }

        if (collision.gameObject.tag == "Winzone") // Xử lý khi chạm vào Win Zone
        {
            AudioManager.instance.SFXMusic("Win"); // Thêm âm thanh khi thắng
            ShowWinScreen();
        }
    }
}