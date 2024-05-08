using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Settings : MonoBehaviour
{
	public static Settings instance;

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