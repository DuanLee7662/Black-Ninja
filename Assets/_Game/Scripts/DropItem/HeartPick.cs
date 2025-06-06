using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartPick : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
    {
        Player player = other.gameObject.GetComponent<Player>();
        player.GainLife(); // Tăng mạng khi nhặt Heart
        Destroy(gameObject); // Xóa vật phẩm sau khi nhặt
    }
    }
}
