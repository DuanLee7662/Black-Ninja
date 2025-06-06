using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Kunai : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject HitVFX;
    public Rigidbody2D rb;
    void Start()
    {
        OnInit();
    }

    public void OnInit()
    {
        rb.velocity = transform.right * 10f;
        Invoke(nameof(OnDespawn), 3f);
    }

    public void OnDespawn()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enermy")
        {
            collision.GetComponent<Character>().OnHit(30f);
            Instantiate(HitVFX, transform.position, transform.rotation);
            OnDespawn();
        }
    }
}
