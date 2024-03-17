using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

public class PlayerScript : MonoBehaviour, IEntity
{
    public float speed = 5f;
    public float jumpingPower = 16f;
    public int health = 100;

    private bool flipped = false;
    private float move = 0f;
    [SerializeField] private Rigidbody2D RB;
    [SerializeField] private Transform GroundCheck;
    [SerializeField] private LayerMask GroundLayer;

    public SpriteRenderer SpriteRenderer => GetComponent<SpriteRenderer>();

    public void AI(float DeltaTime) { /**/ }

    private bool isGrounded()
    {
        return Physics2D.OverlapCircle(GroundCheck.position, 0.2f, GroundLayer);
    }

    private void Update()
    {
        move = Input.GetAxis("Horizontal");
        if (Input.GetButtonDown("Jump") && isGrounded())
        {
            RB.velocity = new Vector2(RB.velocity.x, jumpingPower);
        }
    }

    private void FixedUpdate()
    {
        RB.velocity = new Vector2(move * speed, RB.velocity.y);
    }
}
