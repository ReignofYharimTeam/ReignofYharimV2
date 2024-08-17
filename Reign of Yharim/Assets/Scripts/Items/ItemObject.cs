using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public enum MouseButton { Left, Right }
public enum State { InInventory, OnGround, InHand }
public enum ItemType { weapon, consumable, miscellaneous, keyItem }

public abstract class ItemObject : MonoBehaviour
{
    [SerializeField] public SpriteRenderer ItemRenderer;
    [SerializeField] public Sprite ItemSlotSprite;

    public string itemName;
    [TextAreaAttribute] public string itemDesc;
    public bool canDespawn;
    public bool canBeHeld;
    public bool itemAffectedByWorldGravity;
    public ItemType type;

    public abstract string ID { get; }
    public abstract int maxStack { get; }

    public virtual void onDropped(ItemStack stack) { }
    public virtual void onDespawn(ItemStack stack) { }
    public virtual void OnUpdate(ItemStack stack) { }
    public virtual void onUse(ItemStack stack, MouseButton button) { }
    public virtual void onMouseDown(ItemStack stack, MouseButton button) { }
    public virtual void onMouseUp(ItemStack stack, MouseButton button) { }
    public virtual void UpdateInInventory(ItemStack stack) { }
    public virtual void UpdateInHand(ItemStack stack) { }
    public virtual void UpdateOnGround(ItemStack stack) { }
    public virtual void onStateChanged(ItemStack stack, State newState) { }
    public virtual void onCreation(ItemStack stack) { }
    public virtual void onDeletionScheduled(ItemStack stack) { }
    public virtual void onAbsorbIntoAnotherStack(ItemStack stack, ItemStack stackAbsorbing) { }
}
