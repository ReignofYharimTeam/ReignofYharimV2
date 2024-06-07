using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindBlade : ItemObject
{
    public override string ID => "WindBlade";
    public override int maxStack => 1;

    private Animator itemAnim;

    private void Awake()
    {
        itemAnim = GetComponent<Animator>();
    }

    public override void onUse(ItemStack stack,MouseButton button)
    {
        if (button == MouseButton.Left)
        {
            itemAnim.SetBool("Attack", true);
        } else
        {
            itemAnim.SetBool("Attack", false);
        }
    }
}
