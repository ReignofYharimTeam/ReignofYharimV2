using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldTime : MonoBehaviour
{
	public static WorldTime instance;
	public int count = 270;
	public bool day = true, wasDay = false, showSun = true;
	public Color dayBg, nightBg;
	public Camera cam;

	IEnumerator Start()
	{
		if (instance != null)
		{
			Debug.LogError($"Found more than one {this.name} script loaded");
		}
		instance = this;
		while (true)
		{
			day = (count >= 4.5*60 && count < 19.5*60);
			if (count >= 24*60)
			{
				count = 0;
			}

			yield return new WaitForSeconds(1);
			count++;
		}
	}
}
