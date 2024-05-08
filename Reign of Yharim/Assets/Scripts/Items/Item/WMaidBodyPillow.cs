using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WMaidBodyPillow : ItemObject
{
    public override string ID => "WMmaidBodyPillow";
    public override int maxStack => 1;
    public override bool itemAffectedByWorldGravity => true;
    public override bool WorldItemCanGoThroughBlocks => false;
    public override float pngScaleInInventory => 1f;
    public override float pngScaleOnGround => 1f;
    public override string itemName => "test item";
    public override string itemDesc => "idk lmao";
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
