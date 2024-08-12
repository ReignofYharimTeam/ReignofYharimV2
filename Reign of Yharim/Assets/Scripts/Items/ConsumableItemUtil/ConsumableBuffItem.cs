using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConsumableBuffItem : ItemObject
{
    public override string ID => ItemID;
    public override int maxStack => ItemMaxStack;

    public string ItemID;
    public int ItemMaxStack;
    public bool deleteAfterUse = true;

    [SerializeField] public Buff[] buffs;

    public override void onUse(ItemStack stack, MouseButton button)
    {
        foreach (var buff in buffs)
        {
            BuffSystem.instance.addBuff(buff);
        }

        if (deleteAfterUse) stack.deleteItemStackOnNextFrame();
    }
}
