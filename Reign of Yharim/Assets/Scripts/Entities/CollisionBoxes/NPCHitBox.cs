using System.Collections.Generic;
using UnityEngine;

public class NPCHitBox : MonoBehaviour //box that recieves damage
{
    public NPC npcClass;

    private void OnTriggerStay2D(Collider2D collision)
    {

    }

    public void Damage(float damage)
    {
        npcClass.damage(damage);
    }
}
