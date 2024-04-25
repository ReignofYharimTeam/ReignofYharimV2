using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public enum MouseButton { Left, Right }
public enum State { InInventory, OnGround, InHand }

abstract class ItemObject : MonoBehaviour
{
    [SerializeField]
    public SpriteRenderer Renderer;
    public int maxStack = 1;
    public bool itemAffectedByWorldGravity = true;
    public float pngScaleInInventory = 1.0f;
    public float pngScaleOnGround = 1.0f;
    public string itemName = string.Empty;
    public string itemDesc = string.Empty;
    public bool canDespawn = true;
    public bool isHeld = false;
    public Vector2 offsetFromHand = Vector2.zero;

    public abstract void onDropped();
    public abstract void onDespawn();
    public abstract void OnUpdate();
    public abstract void onUse(MouseButton button, bool isHeld = false);

}
