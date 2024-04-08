using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[System.Serializable] public class SpawnPoint
{
	public Vector2 savePosition;
	public string saveScene = "Forest_SpawnPlains";
}

public class GameSettings : MonoBehaviour
{
	
	public static GameSettings instance;
	
	[Header("Game")]
	public SpawnPoint playerSpawn;

	[Header("Audio")]
	[Range(0, 1)]
	public float musicVolume = 1;
	[Range(0, 1)]
	public float SFXVolume = 1;

	private void Awake()
	{
		if (instance != null)
		{
			Debug.LogError($"Found more than one {this.name} script loaded");
		}
		instance = this;
	}
}