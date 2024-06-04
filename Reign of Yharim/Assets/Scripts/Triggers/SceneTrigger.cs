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

public class SceneTrigger : EventTrigger
{
	public SceneField sceneToLoad, sceneToUnload;
	public bool fadeToBlack = true;
	public SpriteRenderer blackScreen;
	public static SpriteRenderer blackscreen;
	void Awake()
	{
		if (blackScreen != null)
			blackscreen = blackScreen;
	}
	public Vector2 newPlayerPos;

	public override void TriggerEnter()
	{
		int scalething = 1;
		for (float thing = 0; fadeToBlack && blackscreen.color.a < 1; thing += Time.deltaTime)
			blackscreen.color += new Color(0, 0, 0, thing);
		if (sceneToUnload.SceneName != "No Scene")
			Unload(sceneToUnload.SceneName);
		if (sceneToLoad.SceneName != "No Scene")
			Load(sceneToLoad.SceneName);
		if (newPlayerPos != new Vector2(0, 0))
		{
			PlayerScript.instance.gameObject.transform.position = newPlayerPos;
		}
		BiomeSystem.instance.currentScene = sceneToLoad;
		for (float thing = 1; fadeToBlack && blackscreen.color.a > 0; thing -= Time.deltaTime)
			blackscreen.color += new Color(0, 0, 0, thing);
	}	
}