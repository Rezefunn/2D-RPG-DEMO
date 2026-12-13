using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("移动设置")]
    public Transform pointA;
    public Transform pointB;
    public float speed = 4f;

    private Rigidbody2D rb;
    private Vector2 vector;

    public Vector2 platformVector { get; private set; }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        vector = new Vector2(speed, 0);

        if (pointA == null || pointB == null)
        {
            Debug.Log("请为移动平台设置 Point A 和 Point B！", this);
            enabled = false;
            return;
        }

        transform.position = pointA.position;
    }

    private void Update()
    {
        if (transform.position.x <= pointA.position.x)
            rb.velocity = vector;

        if (transform.position.x >= pointB.position.x)
            rb.velocity = -vector;

        platformVector = rb.velocity;
    }
}