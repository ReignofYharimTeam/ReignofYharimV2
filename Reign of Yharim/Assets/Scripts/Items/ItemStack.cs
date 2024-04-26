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
    public ItemStackState state;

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
        if (itemStack == null )
        {
        }
        itemStack.ItemObjectPrefab = itemPrefab;
        itemStack.state = state;
        itemStack.itemStackValue = signedValue;
        itemStack.ItemObject = itemPrefab.GetComponent<ItemObject>();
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
                ItemObject.UpdateInInventory();
                break;
            case ItemStackState.Hand:
                ItemObject.UpdateInHand();
                break;
            case ItemStackState.Ground:
                ItemObject.UpdateOnGround();
                break;
        }

        if (ItemObject.itemAffectedByWorldGravity)
        {
            RB.velocity = EntityHelper.gravityCalculator(RB.velocity, 5f, Time.deltaTime, 25f);
        }
    }
}