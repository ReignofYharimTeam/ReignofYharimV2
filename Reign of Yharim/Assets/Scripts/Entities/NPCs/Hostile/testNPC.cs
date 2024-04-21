using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class testNPC : NPC
{
    
    public override void AIStart()
    {
        Gravity(false);

        doAfterSeconds(10, () => {
            Debug.Log("waited for 10 seconds");
        });
        
    }

    public override void AI(float DeltaTime)
    {
        rotation += 1;
        moveToPosition(getPlayerPosition(), 5f);
    }
}
