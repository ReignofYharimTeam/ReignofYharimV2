using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField] private GameObject Hotbar;
    [SerializeField] private Sprite SelectedHotbar;
    [SerializeField] private Sprite RegularHotbar;
    [SerializeField] public GameObject inventoryObject;
    [SerializeField] public Image itemCursor;
    [SerializeField] public GameObject ItemInfoScreen;
    [SerializeField] public TextMeshProUGUI ItemInfoDescription;
    [SerializeField] public TextMeshProUGUI ItemInfoTitle;
    [SerializeField] public ItemStack inPlayerCursorItemObject;
    [SerializeField] public DialogueSystem dialogue;
    public int lastClickedInventorySlot = -1;
    public static bool inventoryOpened = false;

    public static PlayerUIManager Instance;

    public static bool canSwitchItem = true;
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
        ItemInfoScreen.SetActive(false);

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
        Instance = this;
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

        ItemObject itemobj = itemObjectInHand.GetComponent<ItemObject>();

        if (!itemobj.canBeHeld) itemobj.ItemRenderer.color = Color.clear;
        return true;
    }

    private void Update()
    {
        if (Input.GetButtonDown("OpenInventory") && canSwitchItem && !dialogue.majorActive)
        {
            inventoryOpened = !inventoryOpened;
            inventoryObject.SetActive(inventoryOpened);
            if (!inventoryOpened)
            {
                if (!inPlayerCursorItemObject.EmptyItemStack)
                {
                    if (!inPlayerCursorItemObject.GetComponent<ItemStack>().changeStateToInventory())
                    {
                        inPlayerCursorItemObject.GetComponent<ItemStack>().dropDebounce = true;
                        inPlayerCursorItemObject.GetComponent<ItemStack>().itemObject.onDropped(inPlayerCursorItemObject.GetComponent<ItemStack>());
                        inPlayerCursorItemObject.GetComponent<ItemStack>().changeStateToGround(PlayerScript.instance.transform.position, PlayerScript.instance.flipped ?
                            new Vector2(-ItemSystem.Instance.xSpeedForDroppingItem, ItemSystem.Instance.ySpeedForDroppingItem) :
                            new Vector2(ItemSystem.Instance.xSpeedForDroppingItem, ItemSystem.Instance.ySpeedForDroppingItem));                        
                    }
                    ItemInfoScreen.SetActive(false);
                }
                inPlayerCursorItemObject = ItemSystem.Instance.emptyItemStack.GetComponent<ItemStack>();
                itemCursor.color = Color.clear;
                itemCursor.sprite = null;
            }
        }

        if (inventoryOpened)
        {
            if (Input.GetMouseButtonDown(1) && !inPlayerCursorItemObject.GetComponent<ItemStack>().EmptyItemStack)
            {
                inPlayerCursorItemObject.GetComponent<ItemStack>().dropDebounce = true;
                inPlayerCursorItemObject.GetComponent<ItemStack>().itemObject.onDropped(inPlayerCursorItemObject.GetComponent<ItemStack>());
                inPlayerCursorItemObject.GetComponent<ItemStack>().changeStateToGround(PlayerScript.instance.transform.position, PlayerScript.instance.flipped ?
                    new Vector2(-ItemSystem.Instance.xSpeedForDroppingItem, ItemSystem.Instance.ySpeedForDroppingItem) :
                    new Vector2(ItemSystem.Instance.xSpeedForDroppingItem, ItemSystem.Instance.ySpeedForDroppingItem));
                
                inPlayerCursorItemObject = ItemSystem.Instance.emptyItemStack.GetComponent<ItemStack>();
                ItemInfoScreen.SetActive(false);
            }

            if (!inPlayerCursorItemObject.EmptyItemStack)
            {
                itemCursor.color = Color.white;
                itemCursor.sprite = inPlayerCursorItemObject.GetComponent<ItemStack>().itemObject.ItemRenderer.sprite;
                itemCursor.rectTransform.position = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition);
            }
            else
            {
                itemCursor.color = Color.clear;
                itemCursor.sprite = null;
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0) && itemObjectInHand != null)
            {
                itemObjectInHand.GetComponent<ItemObject>().onMouseDown(Slots[selectedHand].itemStack.GetComponent<ItemStack>(), MouseButton.Left);
                itemObjectInHand.GetComponent<ItemObject>().onUse(Slots[selectedHand].itemStack.GetComponent<ItemStack>(), MouseButton.Left);
            }
            if (Input.GetMouseButtonDown(1) && itemObjectInHand != null)
            {
                itemObjectInHand.GetComponent<ItemObject>().onMouseDown(Slots[selectedHand].itemStack.GetComponent<ItemStack>(), MouseButton.Right);
                itemObjectInHand.GetComponent<ItemObject>().onUse(Slots[selectedHand].itemStack.GetComponent<ItemStack>(), MouseButton.Right);
            }
            if (Input.GetMouseButtonUp(0) && itemObjectInHand != null)
            {
                itemObjectInHand.GetComponent<ItemObject>().onMouseUp(Slots[selectedHand].itemStack.GetComponent<ItemStack>(), MouseButton.Left);
            }
            if (Input.GetMouseButtonUp(1) && itemObjectInHand != null)
            {
                itemObjectInHand.GetComponent<ItemObject>().onMouseUp(Slots[selectedHand].itemStack.GetComponent<ItemStack>(), MouseButton.Right);
            }

        }

        if (canSwitchItem)
            for (int i = 0; i < numberKeyCodes.Length; i++)
            {
                if (Input.GetKeyDown(numberKeyCodes[i]))
                {
                    if (selectedHand != i && !Slots[selectedHand].itemStack.GetComponent<ItemStack>().EmptyItemStack)
                        Slots[selectedHand].itemStack.GetComponent<ItemStack>().changeStateToInventoryFromHand();

                    Slots[selectedHand].GetComponent<Image>().sprite = RegularHotbar;
                    selectedHand = i;
                    Slots[selectedHand].GetComponent<Image>().sprite = SelectedHotbar;

                    setHand();
                    break;
                }
            }
    }

    public void setHand()
    {
        if (Slots[selectedHand].itemStack.GetComponent<ItemStack>().EmptyItemStack)
        {
            Destroy(itemObjectInHand);
            itemObjectInHand = null;
        }
        else
        {
            Slots[selectedHand].itemStack.GetComponent<ItemStack>().changeStateToHand();
        }
    }
}
