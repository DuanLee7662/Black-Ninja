using UnityEngine;

public class Tsunami : MonoBehaviour
{
    public float baseSpeed = 3f;
    public float maxDistance = 30f;
    public float catchUpSpeedMultiplier = 10f; // Tốc độ tăng khi quá xa
    private Transform player;
    private Player_ULM playerScript;
    [SerializeField] private float resetOffsetX = -10f; // Khoảng cách phía sau player khi reset

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player == null)
        {
            Debug.LogError("Player with tag 'Player' not found!");
            return;
        }
        playerScript = player.GetComponent<Player_ULM>();
        ResetPosition(); // Reset vị trí khi bắt đầu
    }

    void Update()
    {
        // Di chuyển tsunami theo player
        if (playerScript != null && !playerScript.IsDead())
        {
            float distance = player.position.x - transform.position.x;
            float speed = (distance > maxDistance) ? baseSpeed * catchUpSpeedMultiplier : baseSpeed;
            transform.position += Vector3.right * speed * Time.deltaTime;
        }
    }

    // Đặt lại vị trí của tsunami
    public void ResetPosition()
    {
        if (player != null)
        {
            transform.position = new Vector3(player.position.x + resetOffsetX, transform.position.y, transform.position.z);
            // Debug.Log("Tsunami reset to " + transform.position);
        }
    }
}