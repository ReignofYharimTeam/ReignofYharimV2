using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySwitcher : MonoBehaviour, IPointerClickHandler
{
    public ObjectType switcherType;
    public ItemStack[] itemList = new ItemStack[9];

    public void OnPointerClick(PointerEventData eventData)
    {
        if (PlayerUIManager.inventoryOpened && PlayerUIManager.canSwitchItem && PlayerUIManager.Instance.inPlayerCursorItemObject.EmptyItemStack)
        {
            foreach (var tab in PlayerUIManager.Instance.inventoryTabs)
            {
                if (tab.type.Equals(switcherType))
                {
                    PlayerUIManager.Instance.currentInventoryTab = tab;
                    break;
                }
            }
        }
    }

    void Start()
    {
        Debug.Log(itemList);
    }
}
