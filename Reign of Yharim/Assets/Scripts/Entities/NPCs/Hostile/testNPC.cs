using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class testNPC : NPC
{
    float wtf = 0;
    
    public override void AIStart()
    {
        Gravity(false);

        doAfterSeconds(10, () => {
            Debug.Log("waited for 10 seconds");
        });

    }

    public override void AI(float DeltaTime)
    {
        float distance = Vector2.Distance(transform.position, getPlayerPosition());
        rotation += distance / 4 + (wtf / 50);

        moveToPosition(getPlayerPosition(), distance / 4 + (wtf / 50));

        

        if (distance < 3) 
            wtf = 0;
        else
            wtf++;
    }
}
