using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartPickup : MonoBehaviour
{
    public float healAmount;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Character thePlayer = other.gameObject.GetComponent<Character>();
            thePlayer.addHP(healAmount);
            Destroy(gameObject);
            // PlayerHP thePlayerHP = other.gameObject.GetComponent<PlayerHP>();
            // thePlayerHP.addHealth(healAmount);
        }
    }
}
