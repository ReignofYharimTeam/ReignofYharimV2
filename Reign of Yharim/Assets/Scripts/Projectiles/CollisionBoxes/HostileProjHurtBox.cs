using System.Collections.Generic;
using UnityEngine;

public class HostileProjHurtbox : MonoBehaviour //box that deals out damage
{
    public NPC npcClass;
    public float XKB = 25f;
    public float YKB = 5f;
    public float YKBJumpUp = 15f;
    public float damage = 1f;
    public HostileProjectile projectile;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out FriendlyNPCHitBox npcHitBox) && transform.parent != collision.transform.parent) //for damaging other NPCs
            npcHitBox.Damage(npcClass.damageValue, XKB, YKB, YKBJumpUp); 

        if (collision.gameObject.TryGetComponent(out PlayerHitBox playerHitBox))
        {
            if (npcClass.canDamagePlayer)
                npcClass.damagePlayer(XKB, YKB, YKBJumpUp, damage);

            projectile.OnHit();
        }
    }
}
