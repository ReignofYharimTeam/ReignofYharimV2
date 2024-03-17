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
    public int flightTime = 5;

    private bool flipped = false;
    private float move = 0f;
    private bool jump = false;
    private bool jumpCancel = false;
    private int _flightTime;
    [SerializeField] private Rigidbody2D RB;
    [SerializeField] private Transform GroundCheck;
    [SerializeField] private LayerMask GroundLayer;

    public SpriteRenderer SpriteRenderer => GetComponent<SpriteRenderer>();

    private void Start()
    {
        _flightTime = flightTime;
    }

    public void AI(float DeltaTime) { /**/ }

    private bool isGrounded()
    {
        return Physics2D.OverlapCircle(GroundCheck.position, 0.2f, GroundLayer);
    }

    private void Update()
    {
        move = Input.GetAxis("Horizontal");
        
        if (isGrounded())
            _flightTime = flightTime;
        if (Input.GetButtonDown("Jump") && isGrounded())
            jump = true;
        if (Input.GetButtonUp("Jump"))
            jump = false;
    }

    private void FixedUpdate()
    {
        RB.velocity = new Vector2(move * speed, RB.velocity.y);
        if (jump && _flightTime > 0)
        {
            RB.velocity = new Vector2(RB.velocity.x, RB.velocity.y + jumpingPower/10);
            _flightTime--;
            if (_flightTime <= 0)
                jump = false;
        }
    }
}
