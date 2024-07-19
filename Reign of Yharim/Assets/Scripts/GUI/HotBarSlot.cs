using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HotBarSlot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public Image itemRenderer;
    public Button button;
    public int SlotNum;
    public ItemStack item;
    public TextMeshProUGUI text;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (PlayerUIManager.inventoryOpened && PlayerUIManager.canSwitchItem)
            {
                if (PlayerUIManager.selectedHand == SlotNum && !item.EmptyItemStack)
                {
                    item.changeStateToInventoryFromHand();
                }
                (PlayerUIManager.Instance.inPlayerCursorItemObject, item) = (item, PlayerUIManager.Instance.inPlayerCursorItemObject);

                PlayerUIManager.Instance.setHand();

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
            if (item.EmptyItemStack)
            {
                PlayerUIManager.Instance.ItemInfoScreen.SetActive(false);
                PlayerUIManager.Instance.ItemInfoTitle.text = string.Empty;
                PlayerUIManager.Instance.ItemInfoDescription.text = string.Empty;
            }
            else
            {
                PlayerUIManager.Instance.ItemInfoScreen.SetActive(true);
                PlayerUIManager.Instance.ItemInfoTitle.text = item.itemObject.itemName;
                PlayerUIManager.Instance.ItemInfoDescription.text = item.itemObject.itemDesc;
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (PlayerUIManager.Instance.inPlayerCursorItemObject.EmptyItemStack)
        {
            if (!item.EmptyItemStack)
            {
                PlayerUIManager.Instance.ItemInfoScreen.SetActive(true);
                PlayerUIManager.Instance.ItemInfoTitle.text = item.itemObject.itemName;
                PlayerUIManager.Instance.ItemInfoDescription.text = item.itemObject.itemDesc;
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
        if (item.EmptyItemStack)
        {
            itemRenderer.color = Color.clear;
            text.text = string.Empty;
        }
        else
        {
            itemRenderer.sprite = item.Renderer.sprite;
            itemRenderer.color = Color.white;
            int val = (int) item.itemStackValue;
            if (val > 1)
                text.text = val.ToString();
            else
                text.text = string.Empty;
        }
    }
}
