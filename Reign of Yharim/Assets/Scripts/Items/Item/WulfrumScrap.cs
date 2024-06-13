using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WulfrumScrap : ItemObject
{
    public override string ID => "WulfrumScrap";
    public override int maxStack => 100;
    
    public override void onCreation(ItemStack stack) 
    {
        itemAffectedByWorldGravity = true;
        itemName = "Wulfrum Scrap";
        itemDesc = "the creation of john";
        canDespawn = false;
    }

    public override void onUse(ItemStack stack, MouseButton button)
    {
        if (button == MouseButton.Left)
        {
            Debug.Log("ayy left click lmaooooo");
        } else
        {
            Debug.Log("ayy right click lmaooooo");
        }
    }
}
