using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    public GameObject itemStack;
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
        if (itemStack.GetComponent<ItemStack>().EmptyItemStack)
        {
            itemRenderer.color = Color.clear;
        } else
        {
            itemRenderer.color = Color.white;
            itemRenderer.sprite = itemStack.GetComponent<ItemStack>().Renderer.sprite;
        }
    }
}
