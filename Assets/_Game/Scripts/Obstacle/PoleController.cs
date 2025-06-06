using UnityEngine;

public class PoleController : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isFalling = false;

    [SerializeField] private float torque = 1500f;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation; // Giữ cột đứng yên ban đầu
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isFalling)
        {
            isFalling = true;
            rb.constraints = RigidbodyConstraints2D.None; // Mở khóa xoay
            rb.AddTorque(torque * -1 , ForceMode2D.Impulse); // Đẩy cột đổ ngay lập tức
        }
    }
}
