using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindBlade : ItemObject
{
    public override string ID => "WindBlade";
    public override int maxStack => 1;
    public override bool itemAffectedByWorldGravity => true;
    public override string itemName => "Wind Blade";
    public override string itemDesc => "A very light sword";
    public override bool canDespawn => false;
    public override bool canBeHeld => true;

    private Animator itemAnim;

    public override void onCreation(ItemStack stack) { /* ... */}
    public override void onDespawn(ItemStack stack) { /* ... */}
    public override void onDropped(ItemStack stack) { /* ... */}
    public override void onStateChanged(ItemStack stack, State newState) { /* ... */}
    public override void OnUpdate(ItemStack stack) { /* ... */}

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

    public override void UpdateInHand(ItemStack stack) { /* ... */ }
    public override void UpdateInInventory(ItemStack stack) { /* ... */ }
    public override void UpdateOnGround(ItemStack stack) { /* ... */ }
}
