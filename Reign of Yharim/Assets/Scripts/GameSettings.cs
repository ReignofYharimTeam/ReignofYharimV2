using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class GameSettings : MonoBehaviour
{
	public static GameSettings instance;
	
	[Header("Game")]
	public Vector2 savePosition;
	public string saveScene = "Forest_Spawn Plains";

	[Header("Audio")]
	[Range(0, 1)]
	public float musicVolume = 1;
	[Range(0, 1)]
	public float SFXVolume = 1;
	[Range(0, 1)]
	public float ambienceVolume = 1;

	void Awake()
	{
		if (instance != null)
		{
			Debug.LogError($"Found more than one {this.name} script loaded");
		}
		instance = this;
	}
}