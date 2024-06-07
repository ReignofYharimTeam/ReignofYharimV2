using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Serialization;
using TMPro;
using FMODUnity;
using FMOD.Studio;

public class SpawningTrigger : EventTrigger
{
	public bool disableOnSpawn = true;
	public GameObject objectToSpawn;
	public Vector3 location;
	public override void TriggerEnter()
	{	
		if (location != new Vector3(0, 0, 0))
		{
			GameObject.Instantiate(objectToSpawn, location, Quaternion.Euler(0, 0, 0));
		}
		else
		{	
			GameObject.Instantiate(objectToSpawn); // set up random location later
		}
		gameObject.SetActive(!disableOnSpawn);
	}
}