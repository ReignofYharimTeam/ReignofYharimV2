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

    public override void onCreation() { /* ... */}
    public override void onDespawn() { /* ... */}
    public override void onDropped() { /* ... */}
    public override void onStateChanged(State newState) { /* ... */}
    public override void OnUpdate() { /* ... */}

    public override void onUse(MouseButton button)
    {
        if (button == MouseButton.Left)
        {
            Debug.Log("ayy left click lmaooooo");
        } else
        {
            Debug.Log("ayy right click lmaooooo");
        }
    }

    public override void UpdateInHand() { /* ... */ }
    public override void UpdateInInventory() { /* ... */ }
    public override void UpdateOnGround() { /* ... */ }
}
