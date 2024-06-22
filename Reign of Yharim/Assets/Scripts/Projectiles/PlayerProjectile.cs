using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerProjectile : Projectile
{
    public virtual void onContactWithNPC()
    {
        Debug.Log("contact with npc");
    }

    public override void AI(float DeltaTime)
    {
        if (col.IsTouchingLayers(LayerMask.GetMask("Player"))) onContactWithNPC();
    }
}
