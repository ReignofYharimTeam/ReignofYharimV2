using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IEntity
{
    SpriteRenderer SpriteRenderer { get; }
    void AI(float DeltaTime);
}
