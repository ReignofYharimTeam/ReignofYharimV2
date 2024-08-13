using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendlyNPCHitBox : MonoBehaviour
{
    public NPC npcClass;
    private void OnTriggerStay2D(Collider2D collision)
    {

    }

    public void Damage(float damage, float xKB, float yKB, float yKBUp)
    {
        npcClass.damage(damage, xKB, yKB, yKBUp, false, FMODEvents.instance.fireinthehole);
    }
}
