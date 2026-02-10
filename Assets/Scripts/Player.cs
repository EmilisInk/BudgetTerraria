using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    public float speed = 7;
    public float acceleration = 60;
    public float deceleration = 80;


    private Rigidbody2D rb;
    private float moveInput;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");
    }

    private void FixedUpdate()
    {
        var targetSpeed = moveInput * speed;
        var speedDiff = targetSpeed - rb.velocity.x;

        var accelRate = (Mathf.Abs(speedDiff) > 0.01f)? acceleration : deceleration;

        var movement = speedDiff * accelRate * Time.fixedDeltaTime;

        rb.velocity = new Vector2(rb.velocity.x + movement, rb.velocity.y);
    }
}
