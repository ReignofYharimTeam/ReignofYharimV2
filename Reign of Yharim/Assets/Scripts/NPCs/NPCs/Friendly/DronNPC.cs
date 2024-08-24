using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DronNPC : NPC
{
    [SerializeField] private TestProjectile proj;
    private bool ActionFlag = false;

    public override void AIStart()
    {
        ActionFlag = false;
    }

    public override void AI(float DeltaTime)
    {
        if (!ActionFlag)
        {
            ActionFlag = true;
            doAfterSeconds(1f, () =>
            {
                Projectile.SpawnFriendlyProjectile(proj, position, ((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) - (Vector2)transform.position).normalized, 5f, this);
                ActionFlag = false;
            });
        }
    }
}
