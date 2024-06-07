using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHurtBox : MonoBehaviour
{
    public PlayerScript playerScript;
    /* functionality will be added here when the attacking system is added. Until then, the player cannot attack so nothing is needed */

    private void Start()
    {
        playerScript = GameObject.Find("JacobBryson").GetComponent<PlayerScript>();
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out NPCHitBox npcHitbox))
        {
            npcHitbox.Damage(5f, 25f, 5f, 15f); //until the damage value of items can be acessed
        }
    }
}
