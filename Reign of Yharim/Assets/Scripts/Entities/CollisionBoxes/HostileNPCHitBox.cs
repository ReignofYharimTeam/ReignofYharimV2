using System.Collections.Generic;
using UnityEngine;

public class HostileNPCHitBox : MonoBehaviour //box that recieves damage
{
    public NPC npcClass;

    private void OnTriggerStay2D(Collider2D collision)
    {

    }

    public void Damage(float damage, float xKB, float yKB, float yKBUp, bool crit = false)
    {
        npcClass.damage(damage, xKB, yKB, yKBUp, crit);
    }
}
