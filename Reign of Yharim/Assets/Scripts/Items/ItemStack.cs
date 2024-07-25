using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ItemStack : MonoBehaviour
{
    [SerializeField] public bool EmptyItemStack;

    public GameObject ItemObjectPrefab;
    public SpriteRenderer Renderer;
    public BoxCollider2D Collider;
    public Rigidbody2D RB;
    public ItemObject itemObject;
    public uint itemStackValue;
    public ItemStackState state { get; private set; }
    public bool dropDebounce = false;
    public IDictionary<int, string> DATA;
    public enum ItemStackState
    {
        Inventory,
        Ground,
        Hand
    }

    public static ItemStack createItemStack<T>(T itemObject, uint stackValue, Vector2 pos, Vector2 vel) where T : ItemObject
    {
        GameObject newStack = Instantiate(ItemSystem.Instance.emptyItemStack.gameObject);
        ItemStack itemStack = newStack.GetComponent<ItemStack>();

        itemStack.EmptyItemStack = false;

        itemStack.ItemObjectPrefab = itemObject.gameObject;
        itemStack.itemStackValue = stackValue;
        itemStack.itemObject = itemObject;
        
        itemStack.itemObject.onCreation(itemStack);

        itemStack.DATA = new Dictionary<int, string>();

        itemStack.Renderer.transform.localScale = itemObject.ItemRenderer.transform.lossyScale;
        itemStack.Renderer.transform.position = itemObject.ItemRenderer.transform.position;
        itemStack.Renderer.transform.rotation = itemObject.ItemRenderer.transform.rotation;

        itemStack.Renderer.sprite = itemObject.ItemRenderer.sprite;
        itemStack.Renderer.color = itemObject.ItemRenderer.color;
        itemStack.Renderer.flipX = itemObject.ItemRenderer.flipX;
        itemStack.Renderer.flipY = itemObject.ItemRenderer.flipY;

        newStack.name = itemObject.itemName;

        itemStack.changeStateToGround(pos, vel);

        return itemStack;
    }

    private void FixedUpdate()
    {
        if (!EmptyItemStack)
        {
            itemObject.OnUpdate(this);
            switch (state)
            {
                case ItemStackState.Inventory:
                    UpdateInInventory();
                    break;
                case ItemStackState.Hand:
                    UpdateInHand();
                    break;
                case ItemStackState.Ground:
                    updateOnGround();
                    break;
            }
        }
    }

    private void updateOnGround()
    {
        if (itemObject.itemAffectedByWorldGravity)
            RB.velocity = EntityHelper.gravityCalculator(RB.velocity, 5f, Time.deltaTime, 25f);
        else
            RB.velocity = new Vector2(RB.velocity.x, Mathf.MoveTowards(RB.velocity.y, 0, 0.25f));
        RB.velocity = new Vector2(Mathf.MoveTowards(RB.velocity.x, 0, 0.25f), RB.velocity.y);
        
        if (Physics2D.OverlapBox(Collider.transform.position, Collider.size, 0, LayerMask.GetMask("Player")) && !dropDebounce)
        {
            changeStateToInventory();
        }

        itemObject.UpdateOnGround(this);
    }

    private void UpdateInHand()
    {
        itemObject.UpdateInHand(this);
    }

    private void UpdateInInventory()
    {
        itemObject.UpdateInInventory(this);
    }

    public void changeStateToGround(Vector2 position, Vector2 vel)
    {
        StartCoroutine(waitForItemPickupDebounce());
        Collider.enabled = true;
        Renderer.enabled = true;
        state = ItemStackState.Ground;
        RB.velocity = vel;
        transform.localPosition = position;
        Debug.Log(BiomeSystem.instance.currentScene.SceneName);
        if (BiomeSystem.instance.currentScene != null)
        {
            this.transform.parent = null;
            SceneManager.MoveGameObjectToScene(this.gameObject, SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName));
        } else
        {
            Debug.LogWarning("No scene found in biomeTriggerScene, setting item parent to system scene");
            this.transform.parent = null;
            this.gameObject.transform.SetParent(ItemSystem.Instance.WorldItems.transform, true);
        }
        itemObject.onStateChanged(this, State.OnGround);
    }

    private IEnumerator waitForItemPickupDebounce()
    {
        yield return new WaitForSeconds(ItemSystem.Instance.pickupDebounceTime);
        dropDebounce = false;
    }

    public ItemObject changeStateToHand()
    {
        PlayerUIManager.setHand(Instantiate(ItemObjectPrefab));
        state = ItemStackState.Hand;
        itemObject.onStateChanged(this, State.InHand);
        return itemObject;
    }

    public void changeStateToInventoryFromHand()
    {
        state = ItemStackState.Inventory;
        itemObject.onStateChanged(this, State.InInventory);
    }

    public bool changeStateToInventory(int inventoryPos = -1)
    {
        if (inventoryPos == -1)
        {
            foreach (var slot in PlayerUIManager.hotbarSlots)
            {
                ItemStack stack = slot.item;

                if (stack.EmptyItemStack) continue;

                if (stack.itemObject.ID == itemObject.ID && stack.itemStackValue < itemObject.maxStack)
                {
                    do
                    {
                        stack.itemStackValue++;
                        itemStackValue--;
                    }
                    while (stack.itemStackValue < itemObject.maxStack && itemStackValue > 0);

                    stack.itemObject.onStateChanged(this, State.InInventory);

                    if (itemStackValue == 0)
                    {
                        this.itemObject.onAbsorbIntoAnotherStack(this, stack);
                        Destroy(this.gameObject);
                        return true;
                    }
                }
            }

            foreach (var slot in PlayerUIManager.hotbarSlots)
            {
                
                if (slot.item.EmptyItemStack)
                {
                    state = ItemStackState.Inventory;
                    slot.item = this;
                    Collider.enabled = false;
                    Renderer.enabled = false;
                    this.gameObject.transform.SetParent(ItemSystem.Instance.InventoryObject.transform);
                    itemObject.onStateChanged(this, State.InInventory);

                    if (slot.SlotNum == PlayerUIManager.selectedHand) changeStateToHand();
                    return true;
                }
            }

            // Place's stuff in inventory depending on what type of item it is
            int tabNumber = 0;
            for (int i = 0; i < PlayerUIManager.Instance.inventoryTabs.Length; i++)
            {
                if (itemObject.type.Equals(PlayerUIManager.Instance.inventoryTabs[i].type))
                {
                    tabNumber = i;
                    break;
                }
            }

            foreach (var slot in PlayerUIManager.Instance.inventoryTabs[tabNumber].Tab.itemList)
            {
                if (slot.EmptyItemStack) continue;

                if (slot.itemObject.ID == itemObject.ID && slot.itemStackValue < itemObject.maxStack)
                {
                    do
                    {
                        slot.itemStackValue++;
                        itemStackValue--;
                    }
                    while (slot.itemStackValue < itemObject.maxStack && itemStackValue > 0);

                    slot.itemObject.onStateChanged(this, State.InInventory);

                    if (itemStackValue == 0)
                    {
                        this.itemObject.onAbsorbIntoAnotherStack(this, slot);
                        Destroy(this.gameObject);
                        return true;
                    }
                }
            }

            for (int i = 0; i < PlayerUIManager.Instance.inventoryTabs[tabNumber].Tab.itemList.Length; i++)
            {
                if (PlayerUIManager.Instance.inventoryTabs[tabNumber].Tab.itemList[i].EmptyItemStack)
                {
                    state = ItemStackState.Inventory;
                    PlayerUIManager.Instance.inventoryTabs[tabNumber].Tab.itemList[i] = this;
                    Collider.enabled = false;
                    Renderer.enabled = false;
                    this.gameObject.transform.SetParent(ItemSystem.Instance.InventoryObject.transform);
                    itemObject.onStateChanged(this, State.InInventory);
                    return true;
                }
            }
        }
        return false;
        /*
        else if (inventoryPos > PlayerUIManager.inventorySlots.Count-1) return false;
        else
        {
            ItemSlot slot = PlayerUIManager.inventorySlots[inventoryPos].GetComponent<ItemSlot>();
            ItemStack stack = slot.GetComponent<ItemStack>();
            if (stack.EmptyItemStack)
            {
                Collider.enabled = false;
                Renderer.enabled = false;
                state = ItemStackState.Inventory;
                slot.itemStack = this.gameObject;
                this.gameObject.transform.SetParent(ItemSystem.Instance.InventoryObject.transform);
                itemObject.onStateChanged(this, State.InInventory);

                if (slot.InventorySlotNum == PlayerUIManager.selectedHand) changeStateToHand();
                return true;
            } else if (stack.itemObject.ID == this.itemObject.ID && stack.itemStackValue < itemObject.maxStack)
            {
                stack.itemStackValue++;
                stack.itemObject.onStateChanged(this, State.InInventory);
                this.itemObject.onAbsorbIntoAnotherStack(this, stack);
                Destroy(this.gameObject);
                return true;
            }

            return false;
        }
        */
    }
}