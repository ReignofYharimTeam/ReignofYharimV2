using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestProjectile : FriendlyProjectile
{
    public override void AI(float DeltaTime)
    {
        RB.velocity = Vector2.MoveTowards(RB.velocity, Vector2.up, DeltaTime);
    }
}
