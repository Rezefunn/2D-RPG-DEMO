using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Arrow_RedHood : MonoBehaviour
{
    private Rigidbody2D rb;

    private int speed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Init()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        rb.velocity = Vector3.zero;

        ArrowPool.instance.Return(this);
    }
}
