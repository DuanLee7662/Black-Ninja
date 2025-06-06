using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset;
    public float speed = 5.0f;

    // Start is called before the first frame update
    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }
        else
        {
            Debug.LogError("Không tìm thấy Player sau khi chờ!");
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, target.position + offset, speed);
    }

    //     IEnumerator FindPlayerWithDelay()
    // {
    //     GameObject player = GameObject.FindWithTag("Player");
    //     if (player != null)
    //     {
    //         target = player.transform;
    //     }
    //     else
    //     {
    //         Debug.LogError("Không tìm thấy Player sau khi chờ!");
    //     }
    // }
}
