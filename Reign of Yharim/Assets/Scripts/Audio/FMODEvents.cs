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
	public EventReference SwordSwing1;
	public EventReference SwordSwing2;
	public EventReference SlimeHit1;
	public EventReference SlimeHit2;
	public EventReference SlimeHit3;
	public EventReference SwordCounter1;
	public EventReference SwordCounter2;
	public EventReference SwordParry;

	[Header("Menu SFX")]
	public EventReference _055Roar;
	public EventReference TitleClick;
	public EventReference TitleHover;

	[Header("Other SFX")]
	public EventReference WaterEnter;
	public EventReference WaterExit;

	[Header ("Boss Music")]

	[Header("Biome Music")]
	public EventReference Day1;
	public EventReference Day2;
	public EventReference Day3;
	public EventReference Day4;
	public EventReference Night;
	public EventReference Tundra;
	public EventReference TundraUnderground;

	[Header("Other Music")]
	public EventReference Death;
	public EventReference Title;
	public EventReference Credits;
	public EventReference FullDay;

	[Header("Liquid Ambience")]
	public EventReference WaterAmbience;
	public EventReference LavaAmbience;
	public static FMODEvents instance;

	private void Awake()
	{
		instance = this;
	}
}
