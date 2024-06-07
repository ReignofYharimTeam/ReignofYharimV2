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
    public ItemObject ItemObject { get; private set; }
    public uint itemStackValue;
    public ItemStackState state { get; private set; }
    public bool dropDebounce = false;

    public enum ItemStackState
    {
        Inventory,
        Ground,
        Hand
    }

    public static GameObject createItemStack(GameObject itemPrefab, uint signedValue, Vector2 pos, Vector2 vel)
    {
        GameObject newStack = Instantiate(ItemSystem.Instance.emptyItemStack);
        ItemStack itemStack = newStack.GetComponent<ItemStack>();

        itemStack.EmptyItemStack = false;

        itemStack.ItemObjectPrefab = itemPrefab;
        itemStack.itemStackValue = signedValue;
        itemStack.ItemObject = itemStack.ItemObjectPrefab.GetComponent<ItemObject>();
        itemStack.ItemObject.onCreation(itemStack);

        itemStack.Renderer.transform.localScale = itemStack.ItemObject.ItemRenderer.transform.lossyScale;
        itemStack.Renderer.transform.position = itemStack.ItemObject.ItemRenderer.transform.position;
        itemStack.Renderer.transform.rotation = itemStack.ItemObject.ItemRenderer.transform.rotation;

        itemStack.Renderer.sprite = itemStack.ItemObject.ItemRenderer.sprite;
        itemStack.Renderer.color = itemStack.ItemObject.ItemRenderer.color;
        itemStack.Renderer.flipX = itemStack.ItemObject.ItemRenderer.flipX;
        itemStack.Renderer.flipY = itemStack.ItemObject.ItemRenderer.flipY;

        newStack.name = itemStack.ItemObject.itemName;

        itemStack.changeStateToGround(pos, vel);

        if (itemStack.ItemObject == null)
        {
            Debug.LogErrorFormat("ItemObject does not exist in given ItemPrefab: {}", itemPrefab);
        }

        return newStack;
    }

    private void FixedUpdate()
    {
        if (!EmptyItemStack)
        {
            ItemObject.OnUpdate(this);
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
        if (ItemObject.itemAffectedByWorldGravity)
            RB.velocity = EntityHelper.gravityCalculator(RB.velocity, 5f, Time.deltaTime, 25f);
        else
            RB.velocity = new Vector2(RB.velocity.x, Mathf.MoveTowards(RB.velocity.y, 0, 0.25f));
        RB.velocity = new Vector2(Mathf.MoveTowards(RB.velocity.x, 0, 0.25f), RB.velocity.y);
        
        if (Physics2D.OverlapBox(Collider.transform.position, Collider.size, 0, LayerMask.GetMask("Player")) && !dropDebounce)
        {
            changeStateToInventory();
        }

        ItemObject.UpdateOnGround(this);
    }

    private void UpdateInHand()
    {
        ItemObject.UpdateInHand(this);
    }

    private void UpdateInInventory()
    {
        ItemObject.UpdateInInventory(this);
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
        ItemObject.onStateChanged(this, State.OnGround);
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
        ItemObject.onStateChanged(this, State.InHand);
        return ItemObject;
    }

    public void changeStateToInventoryFromHand()
    {
        state = ItemStackState.Inventory;
        ItemObject.onStateChanged(this, State.InInventory);
    }

    public bool changeStateToInventory(int inventoryPos = -1)
    {
        if (inventoryPos == -1)
        {
            foreach (var slot in PlayerUIManager.Slots)
            {
                ItemStack stack = slot.itemStack.GetComponent<ItemStack>();

                if (stack.EmptyItemStack) continue;

                if (stack.ItemObject.ID == ItemObject.ID && stack.itemStackValue < ItemObject.maxStack)
                {
                    do
                    {
                        stack.itemStackValue++;
                        itemStackValue--;
                    }
                    while (stack.itemStackValue < ItemObject.maxStack && itemStackValue > 0);

                    stack.ItemObject.onStateChanged(this, State.InInventory);

                    if (itemStackValue == 0)
                    {
                        Destroy(this.gameObject);
                        return true;
                    }
                }
            }

            foreach (var slot in PlayerUIManager.Slots)
            {
                ItemSlot itemSlot = slot.GetComponent<ItemSlot>();
                if (itemSlot.itemStack.GetComponent<ItemStack>().EmptyItemStack)
                {
                    state = ItemStackState.Inventory;
                    slot.GetComponent<ItemSlot>().itemStack = this.gameObject;
                    Collider.enabled = false;
                    Renderer.enabled = false;
                    this.gameObject.transform.SetParent(ItemSystem.Instance.InventoryObject.transform);
                    ItemObject.onStateChanged(this, State.InInventory);

                    if (slot.InventorySlotNum == PlayerUIManager.selectedHand) changeStateToHand();
                    return true;
                }
            }
            return false;
        } else if (inventoryPos > PlayerUIManager.Slots.Count-1) return false;
        else
        {
            ItemSlot slot = PlayerUIManager.Slots[inventoryPos].GetComponent<ItemSlot>();
            ItemStack stack = slot.GetComponent<ItemStack>();
            if (stack.EmptyItemStack)
            {
                Collider.enabled = false;
                Renderer.enabled = false;
                state = ItemStackState.Inventory;
                slot.itemStack = this.gameObject;
                this.gameObject.transform.SetParent(ItemSystem.Instance.InventoryObject.transform);
                ItemObject.onStateChanged(this, State.InInventory);

                if (slot.InventorySlotNum == PlayerUIManager.selectedHand) changeStateToHand();
                return true;
            } else if (stack.ItemObject.ID == this.ItemObject.ID && stack.itemStackValue < ItemObject.maxStack)
            {
                stack.itemStackValue++;
                stack.ItemObject.onStateChanged(this, State.InInventory);
                Destroy(this.gameObject);
                return true;
            }

            return false;
        }
    }
}