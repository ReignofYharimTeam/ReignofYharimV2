using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    public GameObject itemStack = ItemManager.emptyItemStack;
    public Image itemRenderer;
    public Button button;
    public int InventorySlotNum;

    private void clicked()
    {

    }

    void Start()
    { 
        button = GetComponent<Button>();
        button.onClick.AddListener(clicked);
    }

    void Update()
    {
        button.enabled = PlayerUIManager.inventoryOpened;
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
