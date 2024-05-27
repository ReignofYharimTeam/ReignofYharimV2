using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IPointerClickHandler
{
    public GameObject itemStack;
    public Image itemRenderer;
    public Button button;
    public int InventorySlotNum;
    public TextMeshProUGUI text;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (PlayerUIManager.inventoryOpened)
            {
                if (PlayerUIManager.selectedHand == InventorySlotNum)
                {
                    itemStack.GetComponent<ItemStack>().changeStateToInventoryFromHand();
                }
                (PlayerUIManager.Instance.inPlayerCursorItemObject, itemStack) = (itemStack.GetComponent<ItemStack>(), PlayerUIManager.Instance.inPlayerCursorItemObject.gameObject);

                PlayerUIManager.Instance.setHand();
            }
        }
    }

    void Start()
    {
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
