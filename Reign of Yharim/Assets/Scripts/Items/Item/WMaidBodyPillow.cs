using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WMaidBodyPillow : ItemObject
{
    public override string ID => "WMmaidBodyPillow";
    public override int maxStack => 100;

    [SerializeField] public GameObject testProj;

    static FriendlyProjectile proj;

    public override void onUse(ItemStack stack, MouseButton button)
    {
        if (button == MouseButton.Left)
        {
            proj = Projectile.SpawnFriendlyProjectile(testProj.GetComponent<FriendlyProjectile>(), PlayerScript.instance.position,
                ((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) - PlayerScript.instance.position).normalized, 5f);
        }
    }

    public override void UpdateInHand(ItemStack stack)
    {
        if (proj)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(proj.RB.position, transform.right, 10f, 1 << LayerMask.NameToLayer("NPCs"));
            foreach (var hit in hits)
            {
                if (hit.collider.gameObject.TryGetComponent<SlimeNPC>(out SlimeNPC npc))
                {
                    proj.target = npc;
                }
            }
        }
    }
}
