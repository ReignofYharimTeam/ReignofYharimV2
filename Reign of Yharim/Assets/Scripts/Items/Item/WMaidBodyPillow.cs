using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WMaidBodyPillow : ItemObject
{
    public override string ID => "WMmaidBodyPillow";
    public override int maxStack => 100;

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
