using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class testNPC : NPC
{
    public override void AIStart()
    {
        Gravity(false);
        isAerialEnemy(true);
    }

    public override void AI(float DeltaTime)
    {
        moveToPosition(getPlayerPosition(), 3f);
    }
}
