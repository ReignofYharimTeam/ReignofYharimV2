public class EmptyItem : ItemObject
{
    public override int maxStack => 1;
    public override bool itemAffectedByWorldGravity => false;
    public override string itemName => "";
    public override string itemDesc => "";
    public override bool canDespawn => false;
    public override bool canBeHeld => false;
    public override string ID => "";
    public override void onCreation(ItemStack stack) { /* ... */ }
    public override void onDespawn(ItemStack stack) { /* ... */ }
    public override void onDropped(ItemStack stack) { /* ... */ }
    public override void onStateChanged(ItemStack stack, State newState) { /* ... */ }
    public override void OnUpdate(ItemStack stack) { /* ... */ }
    public override void onUse(ItemStack stack, MouseButton button) { /* ... */ }
    public override void UpdateInHand(ItemStack stack) { /* ... */ }
    public override void UpdateInInventory(ItemStack stack) { /* ... */ }
    public override void UpdateOnGround(ItemStack stack) { /* ... */ }
}
