using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

class ItemStack : MonoBehaviour
{
    public GameObject ItemObjectPrefab;
    public SpriteRenderer Renderer;
    public BoxCollider2D Collider;
    public Rigidbody2D RB;
    public ItemObject ItemObject { get; private set; }
    public uint itemStackValue;
    public ItemStackState state { get; private set; }


    public enum ItemStackState
    {
        Inventory,
        Ground,
        Hand
    }

    public static GameObject createItemStack(GameObject itemPrefab, uint signedValue, ItemStackState state = ItemStackState.Ground)
    {
        GameObject newStack = Instantiate(ItemManager.emptyItemStack);
        ItemStack itemStack = newStack.GetComponent<ItemStack>();
        if (itemStack == null)
        {
        }
        itemStack.ItemObjectPrefab = Instantiate(itemPrefab, newStack.transform);
        itemStack.state = state;
        itemStack.itemStackValue = signedValue;
        itemStack.ItemObject = itemStack.ItemObjectPrefab.GetComponent<ItemObject>();
        ComponentHelper.CopyFieldsOverToComponent(itemPrefab.GetComponent<SpriteRenderer>(), newStack);
        ComponentHelper.CopyFieldsOverToComponent(itemPrefab.GetComponent<BoxCollider2D>(), newStack);
        ComponentHelper.CopyFieldsOverToComponent(itemPrefab.GetComponent<Rigidbody2D>(), newStack);

        if (itemStack.ItemObject == null)
        {
            Debug.LogErrorFormat("ItemObject does not exist in given ItemPrefab: {}", itemPrefab);
        }

        return newStack;
    }

    private void FixedUpdate()
    {
        ItemObject.OnUpdate();
        switch (state)
        {
            case ItemStackState.Inventory:
                UpdateInInventory();
                break;
            case ItemStackState.Hand:
                UpdateInHand();
                break;
            case ItemStackState.Ground:
                updateOnGround();
                break;
        }
    }

    private void updateOnGround()
    {
        if (ItemObject.itemAffectedByWorldGravity)
            RB.velocity = EntityHelper.gravityCalculator(RB.velocity, 5f, Time.deltaTime, 25f);
        else
            RB.velocity = new Vector2(RB.velocity.x, Mathf.MoveTowards(RB.velocity.y, 0, 0.25f));
        RB.velocity = new Vector2(Mathf.MoveTowards(RB.velocity.x, 0, 0.25f), RB.velocity.y);

        if (Collider.IsTouching(PlayerScript.instance.gameObject.GetComponent<BoxCollider2D>()))
        {
            if (changeStateToInventory())
            {
                Renderer.enabled = false;
            }
        }

        ItemObject.UpdateOnGround();
    }

    private void UpdateInHand()
    {
        ItemObject.UpdateInHand();
    }

    private void UpdateInInventory()
    {
        ItemObject.UpdateInInventory();
    }

    public void changeStateToGround(Vector2 position, Vector2 vel)
    {
        state = ItemStackState.Ground;
        RB.velocity = vel;
        RB.position = position;
        this.gameObject.transform.SetParent(ItemSystem.Instance.WorldItems.transform, true);
        ItemObject.onStateChanged(State.OnGround);
    }

    public ItemObject changeStateToHand()
    {
        PlayerUIManager.setHand(Instantiate(ItemObjectPrefab));
        state = ItemStackState.Hand;
        ItemObject.onStateChanged(State.InHand);
        return ItemObject;
    }

    public bool changeStateToInventory(int inventoryPos = -1)
    {
        if (inventoryPos == -1)
        {
            foreach (var slot in PlayerUIManager.Slots)
            {
                ItemSlot itemSlot = slot.GetComponent<ItemSlot>();
                ItemStack stack = itemSlot.GetComponent<ItemStack>();
                if (stack.ItemObject.ID == ItemObject.ID && stack.itemStackValue < ItemObject.maxStack)
                {
                    stack.itemStackValue++;
                    stack.ItemObject.onStateChanged(State.InInventory);
                    Destroy(this.gameObject);
                    return true;
                }
            }

            foreach (var slot in PlayerUIManager.Slots)
            {
                ItemSlot itemSlot = slot.GetComponent<ItemSlot>();
                if (itemSlot.itemStack == ItemManager.emptyItemStack)
                {
                    state = ItemStackState.Inventory;
                    slot.GetComponent<ItemSlot>().itemStack = this.gameObject;
                    this.gameObject.transform.SetParent(ItemSystem.Instance.InventoryObject.transform);
                    ItemObject.onStateChanged(State.InInventory);
                    return true;
                }
            }
            return false;
        } else if (inventoryPos > PlayerUIManager.Slots.Count-1) return false;
        else
        {
            ItemSlot slot = PlayerUIManager.Slots[inventoryPos].GetComponent<ItemSlot>();
            ItemStack stack = slot.GetComponent<ItemStack>();
            if (slot.itemStack == ItemManager.emptyItemStack)
            {
                state = ItemStackState.Inventory;
                slot.itemStack = this.gameObject;
                this.gameObject.transform.SetParent(ItemSystem.Instance.InventoryObject.transform);
                ItemObject.onStateChanged(State.InInventory);
                return true;
            } else if (stack.ItemObject.ID == this.ItemObject.ID && stack.itemStackValue < ItemObject.maxStack)
            {
                stack.itemStackValue++;
                stack.ItemObject.onStateChanged(State.InInventory);
                Destroy(this.gameObject);
                return true;
            }

            return false;
        }
    }
}