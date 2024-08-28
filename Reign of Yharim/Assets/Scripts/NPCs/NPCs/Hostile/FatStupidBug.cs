using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FatStupidBug : GroundNPC
{
    bool PlayerSpotted = false;
    float maxSpeed = 3f;
    bool goRight = false;
    bool attacking = false;
    bool canContinueAction = true;
    float delteTimeMultiplier = 25;
    [SerializeField] Transform ledgeCheckPos;
    [SerializeField] TrailRenderer redEyeOne;
    [SerializeField] TrailRenderer redEyeTwo;

    public override void AIStart()
    {
        base.AIStart();
    }

    public override void AI(float DeltaTime)
    {
        base.AI(DeltaTime);

        if (!PlayerSpotted)
            if (Vector2.Distance(PlayerScript.instance.position, position) < 20)
            {
                velocity += new Vector2(0, 5);
                PlayerSpotted = true;
                Debug.Log("spotted");
            }

        if (PlayerSpotted)
        {
            if (!attacking && canContinueAction)
            {
                if (PlayerScript.instance.position.x > position.x)
                    goRight = true;
                else
                    goRight = false;

                if (goRight)
                {
                    velocity = new Vector2(Mathf.MoveTowards(velocity.x, maxSpeed, DeltaTime * delteTimeMultiplier), velocity.y);
                }
                else
                {
                    velocity = new Vector2(Mathf.MoveTowards(velocity.x, -maxSpeed, DeltaTime * delteTimeMultiplier), velocity.y);
                }
            }

            if ((isGrounded && Physics2D.Raycast(ledgeCheckPos.position, Vector2.left, 2.25f, NPCManager.GroundLayer)) ||
                (isGrounded && Physics2D.Raycast(ledgeCheckPos.position, Vector2.right, 2.25f, NPCManager.GroundLayer)))
            {
                velocity = new Vector2(velocity.x, 6);

            }
        }

        if (Vector2.Distance(PlayerScript.instance.position, position) < 10 && isGrounded)
        {
            canContinueAction = false;

            doAfterFrames(10, attack);
        }

        Debug.DrawLine(ledgeCheckPos.position, ledgeCheckPos.position + new Vector3(2.25f, 0), Color.blue);
        Debug.DrawLine(ledgeCheckPos.position, ledgeCheckPos.position - new Vector3(2.25f, 0), Color.blue);
    }

    void attack()
    {
        if (!attacking)
        {
            attacking = true;
            redEyeOne.emitting = true;
            redEyeTwo.emitting = true;

            canDamagePlayer = true;
            parryable = true;

            Vector2 vel = (PlayerScript.instance.position - position).normalized;

            if (vel.y > 0.8f)
            {
                vel.Set(vel.x, 0.8f);
            }

            velocity = (vel * 10) + new Vector2(0, 2);

            doAfterFrames(25, () =>
            {
                parryable = false;
                canDamagePlayer = false;
                redEyeOne.emitting = false;
                redEyeTwo.emitting = false;

                doAfterFrames(25, () =>
                {
                    attacking = false;
                    canContinueAction = true;
                });
            });
        }
    }
}
