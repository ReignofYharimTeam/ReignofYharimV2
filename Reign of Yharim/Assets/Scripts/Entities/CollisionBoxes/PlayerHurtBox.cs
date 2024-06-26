using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHurtBox : MonoBehaviour
{
    public PlayerScript playerScript;

    private void Start()
    {
        playerScript = GameObject.Find("JacobBryson").GetComponent<PlayerScript>();
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out HostileNPCHitBox npcHitbox))
            npcHitbox.Damage(5f, 25f, 5f, 15f); //until the item damage system is implemented, deal 5 damage from every player hurtbox

        if (collision.gameObject.TryGetComponent(out HostileProjHitBox projHitBox))
        {
            Debug.Log("Hit the projectile that should be destroyed");
            Destroy(collision.gameObject);
        }
            
    }
}
