using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSystem : MonoBehaviour
{
    public static ItemSystem Instance;

    [SerializeField] public static GameObject emptyItemStack;
    [SerializeField] public GameObject hand;
    [SerializeField] public GameObject InventoryObject;
    [SerializeField] public GameObject WorldItems;
    [SerializeField] public GameObject testItem;

    void Start()
    {
        ItemManager.emptyItemStack = emptyItemStack;
        ItemManager.RegisterItems();
        Instance = this;

        ItemStack.createItemStack(testItem, 1, new Vector2(-50, 25), Vector2.zero);
    }
}
