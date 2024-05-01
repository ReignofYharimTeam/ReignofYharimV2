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

    void Start()
    {
        ItemManager.emptyItemStack = emptyItemStack;
        ItemManager.RegisterItems();
        Instance = this;
    }
}
