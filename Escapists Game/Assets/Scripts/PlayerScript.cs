using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float moveSpeed = 5f;               // Movement speed
    private Rigidbody2D rb;                    // Reference to the Rigidbody2D
    private Vector2 moveInput;                 // Store player input

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();      // Get the Rigidbody2D component
    }

    void Update()
    {
        // Get input from keyboard (WASD or Arrow keys)
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput = moveInput.normalized;      // Normalize to prevent faster diagonal movement
    }

    void FixedUpdate()
    {
        // Apply movement to the Rigidbody2D
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }
}
