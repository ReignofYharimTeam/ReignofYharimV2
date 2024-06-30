using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProjectile : Projectile
{
    public bool targetPlayer = false;
    public ProjectileHurtbox hurtBox;
    public DestructableEnemyProjectileHitBox hitBox;

    public override void AI(float DeltaTime)
    {
        if (targetPlayer)
        {
            this.RB.velocity = ((PlayerScript.instance.position - this.RB.position).normalized * speed);
            this.transform.rotation = Quaternion.AngleAxis(Mathf.Atan2(RB.velocity.normalized.y, RB.velocity.normalized.x) * Mathf.Rad2Deg, Vector3.forward);
        }
    }

    public virtual void OnDestruction() { /*...*/ }
    public virtual void OnHit() 
    { 
        Debug.Log("contact with player");
        if (pierces == 0)
            Destroy(this.gameObject);
        else pierces--;
    }
}