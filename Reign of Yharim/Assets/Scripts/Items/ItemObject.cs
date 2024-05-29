using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public enum MouseButton { Left, Right }
public enum State { InInventory, OnGround, InHand }

public abstract class ItemObject : MonoBehaviour
{
    [SerializeField] public SpriteRenderer ItemRenderer;

    public abstract int maxStack { get; }
    public abstract bool itemAffectedByWorldGravity { get; }
    public abstract string itemName { get; }
    public abstract string itemDesc { get; }
    public abstract bool canDespawn { get; }
    public abstract bool canBeHeld { get; }

    public abstract string ID { get; }

    public abstract void onDropped(ItemStack stack);
    public abstract void onDespawn(ItemStack stack);
    public abstract void OnUpdate(ItemStack stack);
    public abstract void onUse(ItemStack stack, MouseButton button);
    public abstract void UpdateInInventory(ItemStack stack);
    public abstract void UpdateInHand(ItemStack stack);
    public abstract void UpdateOnGround(ItemStack stack);
    public abstract void onStateChanged(ItemStack stack, State newState);
    public abstract void onCreation(ItemStack stack);
}
