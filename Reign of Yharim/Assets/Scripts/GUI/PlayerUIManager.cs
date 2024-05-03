using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField] private GameObject inventoryObject;
    [SerializeField] private GameObject Hotbar;
    [SerializeField] private Sprite SelectedHotbar;
    [SerializeField] private Sprite RegularHotbar;
    public static bool inventoryOpened = false;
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
                Slots[selectedHand].GetComponent<Image>().sprite = RegularHotbar;
                selectedHand = i;
                Slots[selectedHand].GetComponent<Image>().sprite = SelectedHotbar;

                if (Slots[selectedHand].GetComponent<ItemSlot>().itemStack.Equals(ItemManager.emptyItemStack))
                {
                    Destroy(itemObjectInHand);
                    itemObjectInHand = null;
                } else
                {
                    Slots[selectedHand].GetComponent<ItemSlot>().itemStack.GetComponent<ItemStack>().changeStateToHand();
                }
                break;
            }
        }
    }

    private void FixedUpdate()
    {
        if (itemObjectInHand != null) 
        {
            itemObjectInHand.GetComponent<ItemStack>().ItemObject.OnUpdate();
        }
    }
}
