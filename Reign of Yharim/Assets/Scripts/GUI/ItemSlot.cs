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
            itemRenderer.color = Color.white;
            itemRenderer.sprite = itemStack.GetComponent<ItemStack>().Renderer.sprite;
            int val = (int) itemStack.GetComponent<ItemStack>().itemStackValue;
            if (val > 1)
                text.text = itemStack.GetComponent<ItemStack>().itemStackValue.ToString();
            else
                text.text = string.Empty;
        }
    }
}
