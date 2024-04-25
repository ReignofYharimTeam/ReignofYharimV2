using System.Collections;
using System.Collections.Generic;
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
    private List<GameObject> Slots = new List<GameObject>();
    private KeyCode[] numberKeyCodes = {
        KeyCode.Alpha1,
        KeyCode.Alpha2,
        KeyCode.Alpha3,
        KeyCode.Alpha4,
        KeyCode.Alpha5,
    };

    private void Start()
    {
        inventoryObject.SetActive(false);

        foreach (Transform child in Hotbar.transform)
        {
            Slots.Add(child.gameObject);
        }
        foreach (Transform child in inventoryObject.transform)
        {
            Slots.Add(child.gameObject);
        }

        Debug.Log(Slots[0]);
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
