using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public int coinAmount;
    void OnTriggerEnter2D(Collider2D other)
{
    Character thePlayer = other.gameObject.GetComponent<Character>();

    if (thePlayer != null) // Kiểm tra xem có phải là Character không
    {
        thePlayer.AddCoin(coinAmount);
        Destroy(gameObject);
    }
}

}
