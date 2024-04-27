using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSystem : MonoBehaviour
{
    [SerializeField]
    public GameObject emptyItem;

    void Start()
    {
        ItemManager.emptyItemStack = emptyItem;
        ItemManager.RegisterItems();
    }
}
