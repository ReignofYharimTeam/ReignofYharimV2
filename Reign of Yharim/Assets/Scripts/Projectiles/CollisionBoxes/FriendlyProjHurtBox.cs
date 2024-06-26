using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendlyProjHurtBox : MonoBehaviour
{
    public NPC npcClass; //for if a friendly NPC fires a projectile in the future
    public float XKB = 25f;
    public float YKB = 5f;
    public float YKBJumpUp = 15f;
    public float damage = 1f;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (npcClass == null)
        {
            if (collision.gameObject.TryGetComponent(out HostileNPCHitBox npcHitbox))
                npcHitbox.Damage(damage, 25f, 5f, 15f);
        }
        else //for friendly projectiles fired by an NPC
        {
            if (collision.gameObject.TryGetComponent(out HostileNPCHitBox npcHitBox) && transform.parent != collision.transform.parent) //for damaging other NPCs
                npcHitBox.Damage(npcClass.damageValue, 25f, 5f, 15f);
        }
    }
}
