using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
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
            if (PlayerUIManager.inventoryOpened && PlayerUIManager.canSwitchItem)
            {
                if (PlayerUIManager.selectedHand == InventorySlotNum && !itemStack.GetComponent<ItemStack>().EmptyItemStack)
                {
                    itemStack.GetComponent<ItemStack>().changeStateToInventoryFromHand();
                }
                (PlayerUIManager.Instance.inPlayerCursorItemObject, itemStack) = (itemStack.GetComponent<ItemStack>(), PlayerUIManager.Instance.inPlayerCursorItemObject.gameObject);

                PlayerUIManager.Instance.setHand();

                if (!PlayerUIManager.Instance.inPlayerCursorItemObject.EmptyItemStack)
                {
                    PlayerUIManager.Instance.ItemInfoScreen.SetActive(true);
                    PlayerUIManager.Instance.ItemInfoTitle.text = PlayerUIManager.Instance.inPlayerCursorItemObject.itemObject.itemName;
                    PlayerUIManager.Instance.ItemInfoDescription.text = PlayerUIManager.Instance.inPlayerCursorItemObject.itemObject.itemDesc;
                }
            }
        } else if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (itemStack.GetComponent<ItemStack>().EmptyItemStack) {
                PlayerUIManager.Instance.ItemInfoScreen.SetActive(false);
                PlayerUIManager.Instance.ItemInfoTitle.text = string.Empty;
                PlayerUIManager.Instance.ItemInfoDescription.text = string.Empty;
            } else
            {
                PlayerUIManager.Instance.ItemInfoScreen.SetActive(true);
                PlayerUIManager.Instance.ItemInfoTitle.text = itemStack.GetComponent<ItemStack>().itemObject.itemName;
                PlayerUIManager.Instance.ItemInfoDescription.text = itemStack.GetComponent<ItemStack>().itemObject.itemDesc;
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (PlayerUIManager.Instance.inPlayerCursorItemObject.EmptyItemStack)
        {
            if (!itemStack.GetComponent<ItemStack>().EmptyItemStack)
            {
                PlayerUIManager.Instance.ItemInfoScreen.SetActive(true);
                PlayerUIManager.Instance.ItemInfoTitle.text = itemStack.GetComponent<ItemStack>().itemObject.itemName;
                PlayerUIManager.Instance.ItemInfoDescription.text = itemStack.GetComponent<ItemStack>().itemObject.itemDesc;
            }
            else
            {
                PlayerUIManager.Instance.ItemInfoScreen.SetActive(false);
                PlayerUIManager.Instance.ItemInfoTitle.text = string.Empty;
                PlayerUIManager.Instance.ItemInfoDescription.text = string.Empty;
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (PlayerUIManager.Instance.inPlayerCursorItemObject.EmptyItemStack)
        {
            PlayerUIManager.Instance.ItemInfoScreen.SetActive(false);
            PlayerUIManager.Instance.ItemInfoTitle.text = string.Empty;
            PlayerUIManager.Instance.ItemInfoDescription.text = string.Empty;
        }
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
