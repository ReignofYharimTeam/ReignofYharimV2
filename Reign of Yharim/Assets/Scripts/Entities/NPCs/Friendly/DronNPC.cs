using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DronNPC : NPC
{
    [SerializeField] private FriendlyProjectile proj;
    private bool ActionFlag = false;

    public override void AIStart()
    {
        Gravity(false);
        ActionFlag = false;
    }
    public override void AI(float DeltaTime)
    {
        Vector2 playerPosition = getPlayerPosition();

        moveToPosition(new Vector2(playerPosition.x, playerPosition.y + 5), 5f, easingFunction.SmoothStep);

        if (!ActionFlag)
        {
            ActionFlag = true;
            doAfterSeconds(1f, () =>
            {
                Projectile.SpawnFriendlyProjectile(proj, position, ((Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) - PlayerScript.instance.position).normalized, 5f, this);
                ActionFlag = false;
            });
        }
    }
}
