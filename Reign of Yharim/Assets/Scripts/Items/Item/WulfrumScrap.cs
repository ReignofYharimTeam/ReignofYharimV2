using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WulfrumScrap : ItemObject
{
    public override string ID => "WulfrumScrap";
    public override int maxStack => 100;
    public override bool itemAffectedByWorldGravity => true;
    public override string itemName => "Wulfrum Scrap";
    public override string itemDesc => "the creation of john";
    public override bool canDespawn => false;
    public override bool canBeHeld => false;

    public override void onCreation(ItemStack stack) { /* ... */}
    public override void onDespawn(ItemStack stack) { /* ... */}
    public override void onDropped(ItemStack stack) { /* ... */}
    public override void onStateChanged(ItemStack stack, State newState) { /* ... */}
    public override void OnUpdate(ItemStack stack) { /* ... */}

    public override void onUse(ItemStack stack, MouseButton button)
    {
        if (button == MouseButton.Left)
        {
            Debug.Log("ayy left click lmaooooo");
        } else
        {
            Debug.Log("ayy right click lmaooooo");
        }
    }

    public override void UpdateInHand(ItemStack stack) { /* ... */ }
    public override void UpdateInInventory(ItemStack stack) { /* ... */ }
    public override void UpdateOnGround(ItemStack stack) { /* ... */ }
}
