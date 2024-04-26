using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    public GameObject itemStack = ItemManager.emptyItemStack;
    public Image itemRenderer;

    void Start() { /* save/load goes here later on lol */ }

    void Update()
    {
        if (itemStack.Equals(ItemManager.emptyItemStack)) 
        {
            itemRenderer.color = Color.clear;
        } else
        {
            itemRenderer.color = Color.white;
            itemRenderer.sprite = itemStack.GetComponent<ItemStack>().Renderer.sprite;
        }
    }
}
