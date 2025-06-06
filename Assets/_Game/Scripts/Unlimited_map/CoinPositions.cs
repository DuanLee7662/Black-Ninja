using UnityEngine;

public class CoinPositions : MonoBehaviour
{
    [SerializeField] private Vector3[] coinPositions; // Mảng vị trí coin trong tọa độ cục bộ

    // Getter để lấy vị trí coin trong không gian thế giới
    public Vector3[] GetWorldCoinPositions()
    {
        Vector3[] worldPositions = new Vector3[coinPositions.Length];
        for (int i = 0; i < coinPositions.Length; i++)
        {
            worldPositions[i] = transform.position + coinPositions[i]; // Chuyển từ local sang world space
        }
        return worldPositions;
    }

#if UNITY_EDITOR
    // Hiển thị vị trí coin trong Scene view để dễ chỉnh sửa
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        foreach (Vector3 pos in coinPositions)
        {
            Gizmos.DrawSphere(transform.position + pos, 0.2f); // Vẽ hình cầu tại vị trí coin
        }
    }
#endif
}