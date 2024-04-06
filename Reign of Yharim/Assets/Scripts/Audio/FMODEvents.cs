using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using FMODUnity;

public class FMODEvents : MonoBehaviour
{ 
	[Header("Player SFX")]
	public EventReference DemonshadeEnrage;
	public EventReference DefenseHit;
	public EventReference fireinthehole;
	public EventReference PlayerHit1;
	public EventReference PlayerHit2;
	public EventReference PlayerHit3;
	public EventReference WaterAmbience;
	public EventReference LavaAmbience;

	[Header("Enemy SFX")]

	[Header("Menu SFX")]
	public EventReference _055Roar;
	public EventReference TitleClick;
	public EventReference TitleHover;

	[Header("Other SFX")]
	public EventReference WaterEnter;
	public EventReference WaterExit;

	[Header ("Boss Music")]
	public EventReference WulfrumMother;

	[Header("Biome Music")]
	public EventReference Day1;
	public EventReference Day2;
	public EventReference Day3;
	public EventReference Day4;
	public EventReference Night;
	public EventReference Tundra;
	public EventReference TundraUnderground;

	[Header("Event Music")]

	[Header("Other Music")]
	public EventReference Title;
	public EventReference Credits;
	public EventReference FullDay;
	public static FMODEvents instance;

	private void Awake()
	{
		if (instance != null)
		{
			Debug.LogError($"Found more than one {this.name} script loaded");
		}
		instance = this;
	}
}
