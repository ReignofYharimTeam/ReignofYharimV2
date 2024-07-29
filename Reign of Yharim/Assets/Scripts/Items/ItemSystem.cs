using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSystem : MonoBehaviour
{
    public static ItemSystem Instance;

    [SerializeField] public ItemStack emptyItemStack;
    [SerializeField] public GameObject hand;
    [SerializeField] public GameObject InventoryObject;
    [SerializeField] public GameObject WorldItems;
    [SerializeField] public BrysonBodyPillow testItem;
    [SerializeField] public WMaidBodyPillow testItem2;
    [SerializeField] public WulfrumScrap wulfrumScrap;
    [SerializeField] public ConsumableBuffItem slurpJuice;
    [SerializeField] public WindBlade windBlade;

    public float pickupDebounceTime;
    public float ySpeedForDroppingItem;
    public float xSpeedForDroppingItem;

    void Start()
    {
        Instance = this;

        ItemStack.createItemStack(windBlade, 1, new Vector2(-50, 30), Vector2.zero);
        ItemStack.createItemStack(testItem, 1, new Vector2(-49, 30), Vector2.zero);
        ItemStack.createItemStack(testItem, 1, new Vector2(-48, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-47, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-46, 30), Vector2.zero);
        ItemStack.createItemStack(testItem2, 1, new Vector2(-45, 30), Vector2.zero);
        ItemStack.createItemStack(slurpJuice, 1, new Vector2(-45, 30), Vector2.zero);

    }
}
