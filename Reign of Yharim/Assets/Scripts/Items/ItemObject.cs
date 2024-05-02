using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public enum MouseButton { Left, Right }
public enum State { InInventory, OnGround, InHand }

public abstract class ItemObject : MonoBehaviour
{
    public SpriteRenderer ItemRenderer { get; set; }
    public BoxCollider2D WorldItemCollider { get; private set; }
    public Rigidbody2D WorldItemRigidBody { get; private set; }

    public abstract int maxStack { get; }
    public abstract bool itemAffectedByWorldGravity { get; }
    public abstract bool WorldItemCanGoThroughBlocks { get; }
    public abstract float pngScaleInInventory { get; }
    public abstract float pngScaleOnGround { get; }
    public abstract string itemName { get; }
    public abstract string itemDesc { get; }
    public abstract bool canDespawn { get; }
    public abstract bool canBeHeld { get; }

    public abstract string ID { get; }

    public abstract void onDropped();
    public abstract void onDespawn();
    public abstract void OnUpdate();
    public abstract void onUse(MouseButton button);
    public abstract void UpdateInInventory();
    public abstract void UpdateInHand();
    public abstract void UpdateOnGround();
    public abstract void onStateChanged(State newState);
    public abstract void onCreation();

    public void Create()
    {
        WorldItemCollider = GetComponent<BoxCollider2D>();
        WorldItemRigidBody = GetComponent<Rigidbody2D>();

        onCreation();
    }
}
