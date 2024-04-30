using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField] private GameObject inventoryObject;
    [SerializeField] private GameObject Hotbar;
    [SerializeField] private Sprite SelectedHotbar;
    [SerializeField] private Sprite RegularHotbar;
    public static bool inventoryOpened;
    private int selectedHand = 0;
    public static List<GameObject> Slots = new List<GameObject>();
    private KeyCode[] numberKeyCodes = {
        KeyCode.Alpha1,
        KeyCode.Alpha2,
        KeyCode.Alpha3,
        KeyCode.Alpha4,
        KeyCode.Alpha5,
    };

    private static GameObject itemObjectInHand;

    private void Start()
    {
        Slots.Clear();
        inventoryObject.SetActive(false);

        foreach (Transform child in Hotbar.transform)
        {
            child.GetComponent<ItemSlot>().InventorySlotNum = Slots.Count;
            Slots.Add(child.gameObject);
        }
        foreach (Transform child in inventoryObject.transform)
        {
            child.GetComponent<ItemSlot>().InventorySlotNum = Slots.Count;
            Slots.Add(child.gameObject);
        }

        Slots[selectedHand].GetComponent<Image>().sprite = SelectedHotbar;
    }

    public static bool setHand(GameObject itemObject)
    {
        ItemStack stack = itemObject.GetComponent<ItemStack>();
        if (!stack.Equals(ItemManager.emptyItemStack))
        {
            itemObjectInHand = Instantiate(stack.ItemObjectPrefab, ItemSystem.Instance.hand.transform);
            return true;
        }
        Debug.LogErrorFormat("Attempted to set {} as hand. GameObject does not contain ItemStack.", itemObject);
        return false;
    }

    private void Update()
    {
        if (Input.GetButtonDown("Submit"))
        {
            inventoryOpened = !inventoryOpened;
            inventoryObject.SetActive(inventoryOpened);
            Debug.Log(inventoryOpened);
        }

        for (int i = 0; i < numberKeyCodes.Length; i++)
        {
            if (Input.GetKeyDown(numberKeyCodes[i]))
            {
                Slots[selectedHand].GetComponent<Image>().sprite = RegularHotbar;
                selectedHand = i;
                Slots[selectedHand].GetComponent<Image>().sprite = SelectedHotbar;

                if (Slots[selectedHand].GetComponent<ItemSlot>().itemStack.Equals(ItemManager.emptyItemStack))
                {
                    Destroy(itemObjectInHand);
                    itemObjectInHand = null;
                }
                break;
            }
        }
    }
}
