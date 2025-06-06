using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Enermy : Character
{
    // Start is called before the first frame update
    [SerializeField] private float attackRange;
    [SerializeField] private float moveSpeed;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private GameObject attackArea;
    [SerializeField] private GameObject[] dropItems; // Mảng chứa các vật phẩm có thể rơi
    [SerializeField] private float dropChance = 0.5f; // Xác suất rơi (50%)
    private IState currentState;
    private bool isRight = true;
    private Character target;
    public Character Target => target;


    private void Update()
    {
        if (currentState != null && !IsDie)
        {
            currentState.OnExecute(this);
        }
    }

    //Bắt đầu game với hp = 100
    public override void OnInit()
    {
        base.OnInit();
        ChangeState(new IdleState());
        DeActiveAttack();
    }

    //xóa enermy khi hết máu
    public override void OnDespawn()
    {
        base.OnDespawn();
        Destroy(gameObject);
    }

    protected override void OnDeath()
    {
        ChangeState(null);
        base.OnDeath();
        AudioManager.instance.SFXMusic("Die");

        // Ẩn HealthBar khi Enermy chết
    if (healthBar != null)
    {
        healthBar.gameObject.SetActive(false);
    }

        DropItem();
    }

    private void DropItem()
    {
        if (dropItems.Length > 0 && Random.value < dropChance) // Xác suất rơi vật phẩm
        {
            int dropCount = Random.Range(3, 4);

            for (int i = 0; i < dropCount; i++)
            {
                int randomIndex = Random.Range(0, dropItems.Length); // Chọn vật phẩm ngẫu nhiên
                GameObject itemPrefab = Instantiate(dropItems[randomIndex], transform.position, Quaternion.identity);

                // Dịch chuyển vật phẩm một chút để tránh bị chồng lên nhau
                itemPrefab.transform.position += new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(0.2f, 0.5f), 0);
            }
        }
    }

    public void ChangeState(IState newState)
    {
        if (currentState != null)
        {
            currentState.OnExit(this);
        }

        currentState = newState;

        if (currentState != null)
        {
            currentState.OnEnter(this);
        }
    }

    internal void SetTarget(Character character)
    {
        this.target = character;
        if (IsTargetInRange())
        {
            ChangeState(new AttackState());
        }
        else if (Target != null)
        {
            ChangeState(new PatronState());
        }
        else
        {
            ChangeState(new IdleState());
        }
    }

    public void Moving()
    {
        ChangeAnim("run");
        rb.velocity = transform.right * moveSpeed;
    }

    public void StopMoving()
    {
        if (!IsDie)
        {
            ChangeAnim("idle");
            rb.velocity = new Vector2(0, rb.velocity.y);
        }
    }

    public void Attack()
    {
        ChangeAnim("attack");
        ActiveAttack();
        AudioManager.instance.SFXMusic("Attack");
        Invoke(nameof(DeActiveAttack), 0.5f);
    }

    public bool IsTargetInRange()
    {
        if (target != null && Vector2.Distance(target.transform.position, transform.position) <= attackRange)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "EnermyWall")
        {
            ChangeDirection(!isRight);
        }

    }

    public void ChangeDirection(bool isRight)
    {
        this.isRight = isRight;
        transform.rotation = isRight ? Quaternion.Euler(Vector3.zero) : Quaternion.Euler(Vector3.up * 180);
    }

    private void ActiveAttack()
    {
        attackArea.SetActive(true);
    }

    private void DeActiveAttack()
    {
        attackArea.SetActive(false);
    }
}
