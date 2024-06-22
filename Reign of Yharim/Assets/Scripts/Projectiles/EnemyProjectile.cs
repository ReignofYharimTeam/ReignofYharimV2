using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProjectile : Projectile
{
    public virtual void onContactWithPlayer()
    {
        Debug.Log("contact with player");
    }

    public override void AI(float DeltaTime)
    {
        if (col.IsTouchingLayers(LayerMask.GetMask("Player"))) onContactWithPlayer();
    }
}