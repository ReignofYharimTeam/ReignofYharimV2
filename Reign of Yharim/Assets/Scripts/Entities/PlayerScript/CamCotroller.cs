using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamCotroller : MonoBehaviour
{
    public Transform Player;
    public Transform Camera;
    public bool camFollowX = true;
    public bool camFollowY = true;
    public float camYOffset = 4;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (camFollowX)
			Camera.position = new Vector3(Player.position.x, Camera.position.y, -10);
		if (camFollowY)
			Camera.position = new Vector3(Camera.position.x, Player.position.y + camYOffset, -10);
    }
}
