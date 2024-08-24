// TODO:
// make this look good

using System.Collections.Generic;
using UnityEngine;

public class HostileNPCHurtbox : MonoBehaviour //box that deals out damage
{
    public NPC npcClass;
    public float XKB = 25f;
    public float YKB = 5f;
    public float YKBJumpUp = 15f;

    private void OnTriggerStay2D(Collider2D collision)
    {
        /* if (collision.gameObject.TryGetComponent(out NPCHitBox npcHitBox) && transform.parent != collision.transform.parent) //for damaging other NPCs
            npcHitBox.Damage(npcClass.damageValue); */


        //for damaging the player (player damage is handled in NPCs)
        if (collision.gameObject.TryGetComponent(out PlayerHitBox playerHitBox))
            if (npcClass.canDamagePlayer)
                npcClass.damagePlayer(XKB, YKB, YKBJumpUp, 1);
    }
}
