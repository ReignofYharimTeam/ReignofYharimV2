using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSystem : MonoBehaviour
{
    [SerializeField]
    public GameObject emptyItem;
    [SerializeField]
    public static GameObject hand { get; private set; }

    void Start()
    {
        ItemManager.emptyItemStack = emptyItem;
        ItemManager.RegisterItems();
    }
}
