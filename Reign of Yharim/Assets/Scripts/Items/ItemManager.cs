using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class ItemManager
{
    private static Dictionary<string, ItemObject> items = new Dictionary<string, ItemObject>();
    private static Dictionary<string, ItemStack> itemStacks = new Dictionary<string, ItemStack>();

    private static ItemObject Register(GameObject item, String ID)
    {
        ItemObject itemObject = item.GetComponent<ItemObject>();
        if (items.ContainsKey(ID)) Debug.LogErrorFormat("item ID: {} already exists! Overriding.\nIf this was not expected, try renaming the ID for the item.", new object[] {ID});
        if (itemObject != null) items.Add(ID, itemObject);
        else new Exception("Register cannot find itemObject in gameObject. Crashing lmao");
        return itemObject;
    }

    // this is where all the Register(Gameobject) would go.
    private static void RegisterItems()
    {
    }

}
