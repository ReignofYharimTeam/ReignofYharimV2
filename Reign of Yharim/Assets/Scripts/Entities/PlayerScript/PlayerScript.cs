using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

public class PlayerScript : MonoBehaviour, IEntity
{
    public float speed = 5f;
    public float jumpingPower = 16f;
    public int health = 100;
    public int flightTime = 5;
    public float slamSpeed = 15f;
    public float camYOffset = 4;

    private bool flipped = false;
    private float move = 0f;
    private bool jump = false;
    private bool slam = false;
    private int _flightTime;
    private RaycastHit2D _hit;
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
        return Physics2D.OverlapBox(GroundCheck.position, new Vector2(0.4f, 0.2f), 0, GroundLayer);
    }

    private bool onSlope()
    {
        if (jump)
            return false;
        RaycastHit2D hit = Physics2D.Raycast(GroundCheck.position, Vector2.down, 0.5f, GroundLayer);
        if (hit && Mathf.Abs(hit.normal.x) > 0.1f)
        {
            _hit = hit;
            return true;
        }
        return false;
    }

    private void gravity()
    {
        if (RB.velocity.y > -8)
        {
            RB.velocity = new Vector2(RB.velocity.x, RB.velocity.y - 8f*Time.fixedDeltaTime);
        }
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
        if (Input.GetButtonDown("Vertical") && Input.GetAxis("Vertical") < 0)
            slam = true;
        if (Input.GetButtonUp("Vertical") && Input.GetAxis("Vertical") < 0)
            slam = false;

        Camera.main.transform.position = new Vector3(transform.position.x, transform.position.y + camYOffset, -10);
    }

    private void FixedUpdate()
    {
        Debug.Log(RB.velocity.y);
        if (isGrounded() && onSlope())
        {
            Vector2 slopeNormalPerp = Vector2.Perpendicular(_hit.normal).normalized;
            RB.velocity = new Vector2(-move * speed * slopeNormalPerp.x, -move * speed * slopeNormalPerp.y);
        }
        else RB.velocity = new Vector2(move * speed, RB.velocity.y);
        
        if (jump && _flightTime > 0)
        {
            RB.velocity = new Vector2(RB.velocity.x, RB.velocity.y + jumpingPower/10);
            _flightTime--;
            if (_flightTime <= 0)
                jump = false;
        }
        if (!jump && slam)
        {
            RB.velocity = new Vector2(RB.velocity.x, -slamSpeed);
        }
        if (!isGrounded() && !onSlope()) gravity();
    }
}
