// TODO:
// Remove this, friendly NPC's will not be engaged in combat so this needs to
// go

using UnityEngine;

public class FriendlyNPCHitBox : MonoBehaviour
{
    public NPC npcClass;
    private void OnTriggerStay2D(Collider2D collision)
    {

    }

    public void Damage(float damage, float xKB, float yKB, float yKBUp)
    {
        npcClass.damage(damage, xKB, yKB, yKBUp, false);
    }
}
