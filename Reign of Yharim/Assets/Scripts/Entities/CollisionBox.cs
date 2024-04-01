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
    private static PlayerScript player;
    private static GameObject playerColliderParent;
    private static List<Collider2D> playerHurtColliders = new List<Collider2D>();

    private void Start()
    {
        player = GameObject.Find("JacobBryson").GetComponent<PlayerScript>();

        // get's hitbox parent
        foreach (Transform child in player.transform)
        {
            if (child.name.Equals("HurtBoxes"))
            {
                playerColliderParent = child.gameObject;
                break;
            }
        }

        // get's all colliders
        foreach (Transform child in playerColliderParent.transform)
        {
            playerHurtColliders.Add(child.gameObject.GetComponent<BoxCollider2D>());
        }
    }

    public void OnTriggerStay2D(Collider2D collision)
    {
        foreach (Collider2D child in playerHurtColliders)
        {
            Debug.Log("check children");
            if (collision == child)
            {
                Debug.Log("hit Player");
                if (collision.gameObject.TryGetComponent(out CollisionBox collisionBox) && this.transform.parent != collision.transform.parent)
                {

                    if (colliderType == ColliderType.Hurtbox && collisionBox.colliderType == ColliderType.Hitbox)
                    {
                        if (npcClass != null)
                        {
                            Debug.Log("gaming!!");
                            npcClass.damage(collisionBox.npcClass.damageValue);
                        }
                        else if (player != null)
                        {
                            Debug.Log("youch!!");
                            player.damage(collisionBox.npcClass.damageValue);
                        }
                    }
                }
                break;
            }
        }
    }
}
