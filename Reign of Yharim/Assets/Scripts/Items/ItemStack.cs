using System.Collections;
using System.Collections.Generic;
using UnityEngine;

class ItemStack : MonoBehaviour
{
    public SpriteRenderer Renderer => GetComponent<SpriteRenderer>();
    public GameObject ItemObjectPrefab;
    public ItemObject ItemObject { get; private set; }
    public int itemStackValue = 1;

    public enum ItemStackState
    {
        Inventory,
        Ground,
        Hand
    }

    private void Start()
    {
        ItemObject = GetComponent<ItemObject>();
    }

    private void FixedUpdate()
    {

    }
}