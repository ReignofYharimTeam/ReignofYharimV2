using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class EntityHelper
{
    public static Vector2 gravityCalculator(Vector2 currentVelocity, float gravityCoefficient, float time, float terminalVelocity)
    {
        if (currentVelocity.y > -terminalVelocity)
            return new Vector2(currentVelocity.x, currentVelocity.y - gravityCoefficient * (time / 2));
        else return new Vector2(currentVelocity.x, -terminalVelocity);
    }
}
