using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestructableEnemyProjectileHitBox : MonoBehaviour
{
    HostileProjectile projectile;

    private void OnTriggerStay2D(Collider2D collision)
    {
        // TODO: Implement the attacking system shit here
        // projectile.onDestruction();
    }
}
