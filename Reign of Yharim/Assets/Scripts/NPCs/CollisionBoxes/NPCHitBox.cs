// TODO:
// this needs to be removed or simplified, hitbox and hurtbox should be handled
// by the hostile NPC box's only.

using System.Collections.Generic;
using System.Linq.Expressions;
using System.Numerics;
using UnityEngine;

public class NPCHitBox : MonoBehaviour //box that recieves damage
{
    public NPC npcClass;

    private void OnTriggerStay2D(Collider2D collision)
    {

    }

    public void Damage(float damage, float xKB, float yKB, float yKBUp, bool IsCrit = false)
    {
        npcClass.damage(damage, xKB, yKB, yKBUp, IsCrit);
    }
}
