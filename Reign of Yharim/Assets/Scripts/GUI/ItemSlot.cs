using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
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
                if (PlayerUIManager.selectedHand == InventorySlotNum && !PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum].EmptyItemStack)
                {
                    PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum].changeStateToInventoryFromHand();
                }

                if (!PlayerUIManager.Instance.inPlayerCursorItemObject.EmptyItemStack && PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum].EmptyItemStack)
                {
                    if (PlayerUIManager.Instance.currentInventoryTab.type.Equals(PlayerUIManager.Instance.inPlayerCursorItemObject.itemObject.type))
                    {
                        PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum] = PlayerUIManager.Instance.inPlayerCursorItemObject;
                        PlayerUIManager.Instance.inPlayerCursorItemObject = ItemSystem.Instance.emptyItemStack;

                        PlayerUIManager.Instance.setHand();
                    }
                }
                else
                {
                    (PlayerUIManager.Instance.inPlayerCursorItemObject, PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum]) =
                        (PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum], PlayerUIManager.Instance.inPlayerCursorItemObject);
                    
                    PlayerUIManager.Instance.setHand();
                }

                Debug.Log("ITEM IN CURSOR: " + PlayerUIManager.Instance.inPlayerCursorItemObject);
                Debug.Log("ITEM SWAPPED WITH CURSOR: " + PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum]);

                if (!PlayerUIManager.Instance.inPlayerCursorItemObject.EmptyItemStack)
                {
                    PlayerUIManager.Instance.ItemInfoScreen.SetActive(true);
                    PlayerUIManager.Instance.ItemInfoTitle.text = PlayerUIManager.Instance.inPlayerCursorItemObject.itemObject.itemName;
                    PlayerUIManager.Instance.ItemInfoDescription.text = PlayerUIManager.Instance.inPlayerCursorItemObject.itemObject.itemDesc;
                }
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            if (PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum].EmptyItemStack)
            {
                PlayerUIManager.Instance.ItemInfoScreen.SetActive(false);
                PlayerUIManager.Instance.ItemInfoTitle.text = string.Empty;
                PlayerUIManager.Instance.ItemInfoDescription.text = string.Empty;
            }
            else
            {
                PlayerUIManager.Instance.ItemInfoScreen.SetActive(true);
                PlayerUIManager.Instance.ItemInfoTitle.text = PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum].itemObject.itemName;
                PlayerUIManager.Instance.ItemInfoDescription.text = PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum].itemObject.itemDesc;
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (PlayerUIManager.Instance.inPlayerCursorItemObject.EmptyItemStack)
        {
            if (!PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum].EmptyItemStack)
            {
                PlayerUIManager.Instance.ItemInfoScreen.SetActive(true);
                PlayerUIManager.Instance.ItemInfoTitle.text = PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum].itemObject.itemName;
                PlayerUIManager.Instance.ItemInfoDescription.text = PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum].itemObject.itemDesc;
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
        if (PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum].EmptyItemStack)
        {
            itemRenderer.color = Color.clear;
            text.text = string.Empty;
        }
        else
        {
            itemRenderer.sprite = PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum].itemObject.ItemSlotSprite;
            itemRenderer.color = Color.white;
            int val = (int)PlayerUIManager.Instance.currentInventoryTab.Tab.itemList[InventorySlotNum].itemStackValue;
            if (val > 1)
                text.text = val.ToString();
            else
                text.text = string.Empty;
        }
    }
}
