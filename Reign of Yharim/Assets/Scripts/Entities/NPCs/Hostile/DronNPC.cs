using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DronNPC : NPC
{
    public GameObject dronMustDestroy;
    public override void AIStart()
    {
        Gravity(false);
        isAerialEnemy(true);
    }
    public override void AI(float DeltaTime)
    {
        moveToPosition(dronMustDestroy.transform.position, Random.Range(0.1f, 5.5f), easingFunction.SmoothStep); //dron has intentionally shaky movement
    }
}
