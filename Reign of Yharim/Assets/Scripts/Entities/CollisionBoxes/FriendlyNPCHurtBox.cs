using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendlyNPCHurtBox : MonoBehaviour
{
    public NPC npcClass;
    public float XKB = 25f;
    public float YKB = 5f;
    public float YKBJumpUp = 15f;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out HostileNPCHitBox npcHitbox))
            npcHitbox.Damage(npcClass.damageValue, XKB, YKB, YKBJumpUp); 
    }
}
