using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class ParallaxToggler : MonoBehaviour
{
	public SpriteShapeRenderer rend;
	public float leftbound, rightbound;
	void Start()
	{
		rend = GetComponent<SpriteShapeRenderer>();
	}

	void FixedUpdate()
	{
		if (PlayerScript.instance.transform.position.x > leftbound && PlayerScript.instance.transform.position.x < rightbound)
		{
			rend.enabled = true;
		}
		else
			rend.enabled = false;
	}
}