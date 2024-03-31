using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ColliderType
{
    Hurtbox,
    Hitbox
}

public class CollisionBox : MonoBehaviour
{
    public ColliderType colliderType;
    public NPC npcClass;
    public PlayerScript playerClass;
    public void OnTriggerStay2D(Collider2D collision) 
    {
        if (collision.gameObject.TryGetComponent(out CollisionBox collisionBox) && this.transform.parent != collision.transform.parent) 
        {
            if (colliderType == ColliderType.Hurtbox && collisionBox.colliderType == ColliderType.Hitbox) 
            {
                if (npcClass != null)
                {
                    npcClass.damage(collisionBox.npcClass.damageValue); 
                }
                else if (playerClass != null)
                {
                    playerClass.damage(collisionBox.npcClass.damageValue); 
                }
            }
        }
    }
}
