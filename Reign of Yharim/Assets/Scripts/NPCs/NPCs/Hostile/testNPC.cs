using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class testNPC : NPC
{
    float wtf = 0;
    
    public override void AIStart()
    {
    }

    public override void AI(float DeltaTime)
    {
        float distance = Vector2.Distance(transform.position, PlayerScript.instance.position);
        rotation += distance / 4 + (wtf / 50);

        position = Vector2.MoveTowards(position, PlayerScript.instance.position, DeltaTime);

        

        if (distance < 3) 
            wtf = 0;
        else
            wtf++;
    }
}
