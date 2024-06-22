using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrysonBodyPillow : ItemObject
{
    public override string ID => "testItem";
    public override int maxStack => 100;
    [SerializeField] public GameObject testProj;
    
    public override void onUse(ItemStack stack, MouseButton button)
    {
        if (button == MouseButton.Left)
        {
            
            Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
    }
}
