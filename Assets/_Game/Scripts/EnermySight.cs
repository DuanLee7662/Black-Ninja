using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnermySight : MonoBehaviour
{
    public Enermy enermy;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            enermy.SetTarget(collision.GetComponent<Character>());
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            enermy.SetTarget(null);
        }
    }
}
