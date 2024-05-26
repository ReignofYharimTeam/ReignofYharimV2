using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour
{
    public GameObject itemStack;
    public Image itemRenderer;
    public Button button;
    public int InventorySlotNum;
    public TextMeshProUGUI text;

    private void clicked()
    {
        if (PlayerUIManager.inventoryOpened)
        {
            if (PlayerUIManager.inPlayerCursorItemSlot != -1)
            {
                ItemSlot swappingSlot = PlayerUIManager.Slots[PlayerUIManager.inPlayerCursorItemSlot];
                GameObject swappingItemWithThis = swappingSlot.itemStack;

                swappingSlot.itemStack = itemStack;
                itemStack = swappingItemWithThis;

                if (swappingSlot.itemStack.GetComponent<ItemStack>().EmptyItemStack || itemStack.GetComponent<ItemStack>().EmptyItemStack)
                    PlayerUIManager.inPlayerCursorItemSlot = -1;
                else PlayerUIManager.inPlayerCursorItemSlot = InventorySlotNum;

            } else if (!itemStack.GetComponent<ItemStack>().EmptyItemStack)
            {
                PlayerUIManager.inPlayerCursorItemSlot = InventorySlotNum;
            }
        }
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
            text.text = string.Empty;
        } else
        {
            itemRenderer.sprite = itemStack.GetComponent<ItemStack>().Renderer.sprite;
            itemRenderer.color = Color.white;
            int val = (int) itemStack.GetComponent<ItemStack>().itemStackValue;
            if (val > 1)
                text.text = val.ToString();
            else
                text.text = string.Empty;
        }
    }
}
