using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSystem : MonoBehaviour
{
    public static ItemSystem Instance;

    [SerializeField] public GameObject emptyItemStack;
    [SerializeField] public GameObject hand;
    [SerializeField] public GameObject InventoryObject;
    [SerializeField] public GameObject WorldItems;
    [SerializeField] public GameObject testItem;
    [SerializeField] public GameObject testItem2;
    [SerializeField] public GameObject wulfrumScrap;

    public float pickupDebounceTime;
    public float ySpeedForDroppingItem;
    public float xSpeedForDroppingItem;

    void Start()
    {
        Instance = this;

        ItemStack.createItemStack(testItem, 1, new Vector2(-50, 30), Vector2.zero);
        ItemStack.createItemStack(testItem, 1, new Vector2(-49, 30), Vector2.zero);
        ItemStack.createItemStack(testItem, 1, new Vector2(-48, 30), Vector2.zero);
        ItemStack.createItemStack(testItem, 1, new Vector2(-47, 30), Vector2.zero);
        ItemStack.createItemStack(testItem, 1, new Vector2(-46, 30), Vector2.zero);
        ItemStack.createItemStack(testItem, 1, new Vector2(-45, 30), Vector2.zero);
        ItemStack.createItemStack(wulfrumScrap, 1, new Vector2(-44, 30), Vector2.zero);
        ItemStack.createItemStack(wulfrumScrap, 1, new Vector2(-43, 30), Vector2.zero);
        ItemStack.createItemStack(wulfrumScrap, 1, new Vector2(-42, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-41, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-40, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-39, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-38, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-37, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-36, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-35, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-34, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-33, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-32, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-31, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-30, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-29, 30), Vector2.zero);
    }
}
