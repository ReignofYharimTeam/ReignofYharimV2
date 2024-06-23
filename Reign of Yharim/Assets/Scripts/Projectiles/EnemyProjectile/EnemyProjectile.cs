using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProjectile : Projectile
{
    public bool targetPlayer = false;
    public ProjectileHurtbox hurtBox;
    public DestructableEnemyProjectileHitBox hitBox;

    public virtual void onContactWithPlayer()
    {
        Debug.Log("contact with player");
    }

    public override void AI(float DeltaTime)
    {
        if (targetPlayer)
        {
            this.RB.velocity = ((PlayerScript.instance.position - this.RB.position).normalized * speed);
            this.transform.rotation = Quaternion.AngleAxis(Mathf.Atan2(RB.velocity.normalized.y, RB.velocity.normalized.x) * Mathf.Rad2Deg, Vector3.forward);
        }
        
        if (col.IsTouchingLayers(1 << LayerMask.NameToLayer("Player"))) onContactWithPlayer();
    }

    public virtual void OnDestruction() { /*...*/ }
}