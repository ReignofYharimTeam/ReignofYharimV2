using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerProjectile : Projectile
{
    [NonSerialized] public NPC target = null;

    public virtual void onContactWithNPC()
    {
        Debug.Log("contact with npc");
    }

    public override void AI(float DeltaTime)
    {
        if (target)
        {
            this.RB.velocity = ((target.position - this.RB.position).normalized * speed);
            this.transform.rotation = Quaternion.AngleAxis(Mathf.Atan2(RB.velocity.normalized.y, RB.velocity.normalized.x) * Mathf.Rad2Deg, Vector3.forward);
        }

        if (col.IsTouchingLayers(1 << LayerMask.NameToLayer("NPCs"))) onContactWithNPC();
    }
}