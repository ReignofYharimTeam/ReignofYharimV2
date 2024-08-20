using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

public class ItemSystem : MonoBehaviour
{
    public static ItemSystem Instance;

    [SerializeField] public ItemStack emptyItemStack;
    [SerializeField] public GameObject hand;
    [SerializeField] public GameObject InventoryObject;
    [SerializeField] public GameObject WorldItems;

    [SerializeField] public AnimatorController LongSwordAnimator;
    [SerializeField] public AnimatorController GreatSwordAnimator;
    [SerializeField] public AnimatorController SpearAnimator;

    [SerializeField] public SteelSaber Saber;
    [SerializeField] public RustyGreatsword rustyGreatsword;
    [SerializeField] public QuartzSpear quartzSpear;

    public float pickupDebounceTime;
    public float ySpeedForDroppingItem;
    public float xSpeedForDroppingItem;

    void Start()
    {
        Instance = this;

        ItemStack.createItemStack(Saber, 1, new Vector2(-50, 30), Vector2.zero);
        ItemStack.createItemStack(rustyGreatsword, 1, new Vector2(-45, 30), Vector2.zero);
        ItemStack.createItemStack(quartzSpear, 1, new Vector2(-40, 30), Vector2.zero);
    }
}
