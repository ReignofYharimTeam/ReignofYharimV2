using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmptyItem : ItemObject
{
    public override int maxStack => 1;

    public override bool itemAffectedByWorldGravity => false;

    public override bool WorldItemCanGoThroughBlocks => false;

    public override float pngScaleInInventory => 1f;

    public override float pngScaleOnGround => 1f;

    public override string itemName => "";

    public override string itemDesc => "";

    public override bool canDespawn => false;

    public override bool canBeHeld => false;

    public override string ID => "";

    public override void onCreation() { /* ... */ }

    public override void onDespawn() { /* ... */ }

    public override void onDropped() { /* ... */ }

    public override void onStateChanged(State newState) { /* ... */ }

    public override void OnUpdate() { /* ... */ }

    public override void onUse(MouseButton button) { /* ... */ }

    public override void UpdateInHand() { /* ... */ }

    public override void UpdateInInventory() { /* ... */ }

    public override void UpdateOnGround() { /* ... */ }
}
