using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindBlade : MeleeItem
{
    public override string ID => "WindBlade";
    public override int maxStack => 1;


    private void Awake()
    {
        itemAnim = GetComponent<Animator>();
    }
}
