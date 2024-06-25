using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendlyProjectile : Projectile
{
    [NonSerialized] public NPC target = null;
    public FriendlyProjHurtBox hurtBox;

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
    }
}