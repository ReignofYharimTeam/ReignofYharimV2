using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

class ItemStack : MonoBehaviour
{
    public GameObject ItemObjectPrefab;
    public ItemObject ItemObject { get; private set; }
    public uint itemStackValue;
    public ItemStackState state;

    [SerializeField] public static GameObject EmptyObject;

    public enum ItemStackState
    {
        Inventory,
        Ground,
        Hand
    }

    public static GameObject createItemStack(GameObject itemPrefab, uint signedValue, ItemStackState state = ItemStackState.Ground)
    {
        GameObject newStack = Instantiate(EmptyObject);
        ItemStack itemStack = newStack.GetComponent<ItemStack>();
        if (itemStack == null )
        {
        }
        itemStack.ItemObjectPrefab = itemPrefab;
        itemStack.state = state;
        itemStack.itemStackValue = signedValue;
        itemStack.ItemObject = itemPrefab.GetComponent<ItemObject>();

        if (itemStack.ItemObject == null )
        {
            Debug.LogErrorFormat("ItemObject does not exist in given ItemPrefab: {}", itemPrefab);
        }

        return newStack;
    }

    private void FixedUpdate()
    {

    }
}