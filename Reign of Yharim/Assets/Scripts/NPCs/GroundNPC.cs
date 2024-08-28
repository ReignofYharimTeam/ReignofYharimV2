using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GroundNPC : NPC
{
    public bool gravity = true;
    public float gravityMultiplier = 2f;
    public bool isGrounded = false;
    public float terminalVelocity = 30f;
    public BoxCollider2D groundCollisionDetector;

    public override void AI(float DeltaTime)
    {
        if (groundCollisionDetector.IsTouchingLayers(NPCManager.GroundLayer)) isGrounded = true;
        else isGrounded = false;

        if (gravity && !isGrounded)
            velocity = Vector2.MoveTowards(velocity, new Vector2(velocity.x, -terminalVelocity), DeltaTime * gravityMultiplier);
    }
}
