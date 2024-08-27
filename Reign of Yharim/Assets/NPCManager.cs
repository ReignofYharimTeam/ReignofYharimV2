using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCManager : MonoBehaviour
{
    public static int GroundLayer { get; private set; }
    public static int IFrames = 5;

    void Start()
    {
        GroundLayer = 1 << LayerMask.NameToLayer("Ground");
    }
}
