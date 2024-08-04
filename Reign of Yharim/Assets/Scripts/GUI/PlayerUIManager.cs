using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


[System.Serializable]
public class InventoryTab
{
    public InventorySwitcher Tab;
    public ItemType type;
}

public class PlayerUIManager : MonoBehaviour
{
    [SerializeField] private GameObject Hotbar;
    [SerializeField] private GameObject Inventory;
    [SerializeField] private Sprite SelectedHotbar;
    [SerializeField] private Sprite RegularHotbar;
    [SerializeField] public GameObject inventoryObject;
    [SerializeField] public Image itemCursor;
    [SerializeField] public GameObject ItemInfoScreen;
    [SerializeField] public TextMeshProUGUI ItemInfoDescription;
    [SerializeField] public TextMeshProUGUI ItemInfoTitle;
    [SerializeField] public ItemStack inPlayerCursorItemObject;
    [SerializeField] public DialogueSystem dialogue;
    [SerializeField] public GameObject parryOverlay;
    public InventoryTab[] inventoryTabs;
    public InventoryTab currentInventoryTab;
    public int lastClickedInventorySlot = -1;
    public static bool inventoryOpened = false;

    public static PlayerUIManager Instance;

    public static bool canSwitchItem = true;
    public static int selectedHand { get; private set; } = 0;
    public static List<ItemSlot> inventorySlots = new List<ItemSlot>();
    public static List<HotBarSlot> hotbarSlots = new List<HotBarSlot>();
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
        inventorySlots.Clear();
        hotbarSlots.Clear();
        inventoryObject.SetActive(false);
        ItemInfoScreen.SetActive(false);

        currentInventoryTab = inventoryTabs[0];

        foreach (Transform child in Hotbar.transform)
        {
            HotBarSlot slot = child.GetComponent<HotBarSlot>();
            slot.SlotNum = hotbarSlots.Count;
            hotbarSlots.Add(slot);
        }

        foreach (Transform child in Inventory.transform)
        {
            ItemSlot slot = child.GetComponent<ItemSlot>();
            slot.InventorySlotNum = inventorySlots.Count;
            inventorySlots.Add(slot);
        }

        hotbarSlots[selectedHand].gameObject.GetComponent<Image>().sprite = SelectedHotbar;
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
                    if (!inPlayerCursorItemObject.changeStateToInventory())
                    {
                        inPlayerCursorItemObject.dropDebounce = true;
                        inPlayerCursorItemObject.itemObject.onDropped(inPlayerCursorItemObject);
                        inPlayerCursorItemObject.changeStateToGround(PlayerScript.instance.transform.position, PlayerScript.instance.flipped ?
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
            if (Input.GetMouseButtonDown(1) && !inPlayerCursorItemObject.EmptyItemStack)
            {
                inPlayerCursorItemObject.dropDebounce = true;
                inPlayerCursorItemObject.itemObject.onDropped(inPlayerCursorItemObject);
                inPlayerCursorItemObject.changeStateToGround(PlayerScript.instance.transform.position, PlayerScript.instance.flipped ?
                    new Vector2(-ItemSystem.Instance.xSpeedForDroppingItem, ItemSystem.Instance.ySpeedForDroppingItem) :
                    new Vector2(ItemSystem.Instance.xSpeedForDroppingItem, ItemSystem.Instance.ySpeedForDroppingItem));
                
                inPlayerCursorItemObject = ItemSystem.Instance.emptyItemStack.GetComponent<ItemStack>();
                ItemInfoScreen.SetActive(false);
            }

            if (!inPlayerCursorItemObject.EmptyItemStack)
            {
                itemCursor.color = Color.white;
                itemCursor.sprite = inPlayerCursorItemObject.itemObject.ItemRenderer.sprite;
                itemCursor.rectTransform.position = (Vector2)Input.mousePosition;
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
                itemObjectInHand.GetComponent<ItemObject>().onMouseDown(hotbarSlots[selectedHand].item, MouseButton.Left);
                itemObjectInHand.GetComponent<ItemObject>().onUse(hotbarSlots[selectedHand].item, MouseButton.Left);
            }
            if (Input.GetMouseButtonDown(1) && itemObjectInHand != null)
            {
                itemObjectInHand.GetComponent<ItemObject>().onMouseDown(hotbarSlots[selectedHand].item, MouseButton.Right);
                itemObjectInHand.GetComponent<ItemObject>().onUse(hotbarSlots[selectedHand].item, MouseButton.Right);
            }
            if (Input.GetMouseButtonUp(0) && itemObjectInHand != null)
            {
                itemObjectInHand.GetComponent<ItemObject>().onMouseUp(hotbarSlots[selectedHand].item, MouseButton.Left);
            }
            if (Input.GetMouseButtonUp(1) && itemObjectInHand != null)
            {
                itemObjectInHand.GetComponent<ItemObject>().onMouseUp(hotbarSlots[selectedHand].item, MouseButton.Right);
            }

        }

        if (canSwitchItem)
            for (int i = 0; i < numberKeyCodes.Length; i++)
            {
                if (Input.GetKeyDown(numberKeyCodes[i]))
                {
                    if (selectedHand != i && !hotbarSlots[selectedHand].item.EmptyItemStack)
                        hotbarSlots[selectedHand].item.changeStateToInventoryFromHand();

                    hotbarSlots[selectedHand].gameObject.GetComponent<Image>().sprite = RegularHotbar;
                    selectedHand = i;
                    hotbarSlots[selectedHand].gameObject.GetComponent<Image>().sprite = SelectedHotbar;

                    setHand();
                    break;
                }
            }
    }

    public void setHand()
    {
        if (hotbarSlots[selectedHand].item.EmptyItemStack)
        {
            Destroy(itemObjectInHand);
            itemObjectInHand = null;
        }
        else
        {
            hotbarSlots[selectedHand].item.changeStateToHand();
        }
    }
}
