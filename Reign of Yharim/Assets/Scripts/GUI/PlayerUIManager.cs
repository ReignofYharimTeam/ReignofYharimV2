using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField] private GameObject inventoryObject;
    private bool inventoryOpened;
    private void Start()
    {
        inventoryObject.SetActive(false);
    }
    private void Update()
    {
        if (inventoryOpened == false && Input.GetButtonDown("Submit"))
        {
            inventoryOpened = true;
        }
        else if (inventoryOpened == true && Input.GetButtonDown("Submit"))
        { 
            inventoryOpened = false;
        }
        
        Debug.Log(inventoryOpened);
        inventoryObject.SetActive(inventoryOpened);
    }
}
