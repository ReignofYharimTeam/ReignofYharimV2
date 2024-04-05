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

    /* This entire script will be present in the NPC's hitbox and hurtbox only. 
     * The player's hitbox doesn't need anything right now, as attacking will come with the item system.
     * This script needs to get a playerscript for when it encounters the player's hurtbox. It can then damage the player's health. 
     * The player's hurtbox will never need a script, as it only exists for this NPC collider script to be able to damage the player.
     */
    private void Start()
    {
        playerClass = GameObject.Find("JacobBryson").GetComponent<PlayerScript>();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out CollisionBox collisionBox) && transform.parent != collision.transform.parent) 
        {
            if (colliderType == ColliderType.Hurtbox && collisionBox.colliderType == ColliderType.Hitbox) 
            {
                npcClass.damage(collisionBox.npcClass.damageValue); 
            }
        }

        if (collision.gameObject.name == "PlayerHurtBox" && colliderType == ColliderType.Hitbox) 
        {
            if (npcClass.canDamagePlayer == true) 
                playerClass.damage(npcClass.damageValue);
        }
    }
}
