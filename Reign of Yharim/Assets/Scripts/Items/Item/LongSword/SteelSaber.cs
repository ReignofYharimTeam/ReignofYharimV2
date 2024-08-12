using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SteelSaber : LongSword
{
    public override string ID => "LongSword_SteelSaber";
    public override int maxStack => 1;

    public TrailRenderer trail;

    public override void onInteractionAnimation(ItemStack stack)
    {
        base.onInteractionAnimation(stack);

        trail.emitting = true;
    }

    public override void onInteractionAnimationFinish(ItemStack stack)
    {
        base.onInteractionAnimationFinish(stack);

        trail.emitting = false;
    }

    public override void onAltInteractionAnimationFinish(ItemStack stack, bool success)
    {
        base.onAltInteractionAnimationFinish(stack, success);

        if (success)
        {
            trail.emitting = true;
        } else
        {
            trail.emitting = false;
        }
    }
}
