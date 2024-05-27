using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField] private GameObject inventoryObject;
    [SerializeField] private GameObject Hotbar;
    [SerializeField] private Sprite SelectedHotbar;
    [SerializeField] private Sprite RegularHotbar;
    public static bool inventoryOpened = false;

    public static int selectedHand { get; private set; } = 0;
    public static List<ItemSlot> Slots = new List<ItemSlot>();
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
            ItemSlot slot = child.GetComponent<ItemSlot>();
            slot.InventorySlotNum = Slots.Count;
            Slots.Add(slot);
        }
        foreach (Transform child in inventoryObject.transform)
        {
            ItemSlot slot = child.GetComponent<ItemSlot>();
            slot.InventorySlotNum = Slots.Count;
            Slots.Add(slot);
        }

        Slots[selectedHand].GetComponent<Image>().sprite = SelectedHotbar;
    
}

    public static bool setHand(GameObject itemObject)
    {
        if (itemObjectInHand != null) 
        {
            Destroy(itemObjectInHand);
            itemObjectInHand = null;
        }
        
        itemObjectInHand = itemObject;
        itemObjectInHand.transform.SetParent(ItemSystem.Instance.hand.transform, false);
        return true;
    }

    private void Update()
    {
        if (Input.GetButtonDown("Submit"))
        {
            inventoryOpened = !inventoryOpened;
            inventoryObject.SetActive(inventoryOpened);
        }

        if (Input.GetMouseButtonDown(0) && itemObjectInHand != null)
        {
            itemObjectInHand.GetComponent<ItemObject>().onUse(MouseButton.Left);
        }

        if (Input.GetMouseButtonDown(1) && itemObjectInHand != null)
        {
            itemObjectInHand.GetComponent<ItemObject>().onUse(MouseButton.Right);
        }

        for (int i = 0; i < numberKeyCodes.Length; i++)
        {
            if (Input.GetKeyDown(numberKeyCodes[i]))
            {
                if (selectedHand != i && !Slots[selectedHand].itemStack.GetComponent<ItemStack>().EmptyItemStack)
                    Slots[selectedHand].itemStack.GetComponent<ItemStack>().changeStateToInventoryFromHand();

                Slots[selectedHand].GetComponent<Image>().sprite = RegularHotbar;
                selectedHand = i;
                Slots[selectedHand].GetComponent<Image>().sprite = SelectedHotbar;

                if (Slots[selectedHand].itemStack.GetComponent<ItemStack>().EmptyItemStack)
                {
                    Destroy(itemObjectInHand);
                    itemObjectInHand = null;
                } else
                {
                    Slots[selectedHand].itemStack.GetComponent<ItemStack>().changeStateToHand();
                }
                break;
            }
        }
    }
}
