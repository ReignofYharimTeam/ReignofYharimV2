using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteelSaber : LongSword
{
    public override string ID => "LongSword_SteelSaber";
    public override int maxStack => 1;

    public override void altInteractionButtonDown(ItemStack stack)
    {
        base.altInteractionButtonDown(stack);
    }

    public override void altInteractionButtonUp(ItemStack stack)
    {
        base.altInteractionButtonUp(stack);
    }
}
