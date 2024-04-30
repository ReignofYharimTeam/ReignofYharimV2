using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField] private GameObject inventoryObject;
    [SerializeField] private GameObject Hotbar;
    [SerializeField] private Sprite SelectedHotbar;
    [SerializeField] private Sprite RegularHotbar;
    private bool inventoryOpened;
    private int selectedHand = 0;
    public static List<GameObject> Slots = new List<GameObject>();
    private KeyCode[] numberKeyCodes = {
        KeyCode.Alpha1,
        KeyCode.Alpha2,
        KeyCode.Alpha3,
        KeyCode.Alpha4,
        KeyCode.Alpha5,
    };

    public static GameObject Hand { get; private set; } = ItemManager.emptyItemStack;

    private void Start()
    {
        Slots.Clear();
        inventoryObject.SetActive(false);

        foreach (Transform child in Hotbar.transform)
        {
            Slots.Add(child.gameObject);
            child.gameObject.AddComponent<Button>().onClick.AddListener(inventorySlotClicked);
        }
        foreach (Transform child in inventoryObject.transform)
        {
            Slots.Add(child.gameObject);
            child.gameObject.AddComponent<Button>().onClick.AddListener(inventorySlotClicked);
        }

        Slots[selectedHand].GetComponent<Image>().sprite = SelectedHotbar;
    }

    private void inventorySlotClicked()
    {
        Debug.Log("yup");
    }

    public static bool setHand(GameObject itemObject) 
    {
        if (itemObject.GetComponent<ItemStack>() != null)
        {
            Hand = itemObject;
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
                break;
            }
        }
    }
}
