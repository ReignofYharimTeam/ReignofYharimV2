using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public enum MouseButton { Left, Right }
public enum State { InInventory, OnGround, InHand }

abstract class ItemObject : MonoBehaviour
{
    [SerializeField] public SpriteRenderer ItemRenderer;
    [SerializeField] public BoxCollider2D WorldItemCollider;
    [SerializeField] public Rigidbody2D WorldItemRigidBody;
    
    public int maxStack = 1;
    public bool itemAffectedByWorldGravity = true;
    public bool WorldItemCanGoThroughBlocks = false;
    public float pngScaleInInventory = 1.0f;
    public float pngScaleOnGround = 1.0f;
    public string itemName = string.Empty;
    public string itemDesc = string.Empty;
    public bool canDespawn = true;
    public bool canBeHeld = false;

    public abstract string ID { get; }

    public abstract void onDropped();
    public abstract void onDespawn();
    public abstract void OnUpdate();
    public abstract void onUse(MouseButton button);
    public abstract void UpdateInInventory();
    public abstract void UpdateInHand();
    public abstract void UpdateOnGround();
    public abstract void onStateChanged(State newState);
}
