using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform aPoint; // Điểm A (child của map)
    [SerializeField] private Transform bPoint; // Điểm B (child của map)
    [SerializeField] private float speed = 1f;
    private Vector3 target;

    void Start()
    {
        ResetPlatform(); // Khởi tạo ban đầu bằng hàm reset
    }

    void Update()
    {
        // Di chuyển platform từ A đến B và ngược lại
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector2.Distance(transform.position, aPoint.position) < 0.1f)
        {
            target = bPoint.position;
        }
        else if (Vector2.Distance(transform.position, bPoint.position) < 0.1f)
        {
            target = aPoint.position;
        }
    }

    // Hàm xử lý khi player va chạm với platform
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.transform.SetParent(transform);
        }
    }

    // Hàm xử lý khi player rời khỏi platform
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.transform.SetParent(null);
        }
    }

    // Hàm reset để đặt lại vị trí và mục tiêu khi tái sử dụng
    public void ResetPlatform()
    {
        transform.position = aPoint.position; // Đặt lại về vị trí A
        target = bPoint.position; // Mục tiêu ban đầu là B
    }
}