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

public class BiomeTrigger : EventTrigger
{
	public override void TriggerStay()
	{
		int index = gameObject.scene.name.IndexOf("_");
		if (index >= 0)
		{
			BiomeSystem.instance.currentBiome = gameObject.scene.name.Substring(0, index);  // cuts everything past the first _ from the scene name to become the biome name, same as the old system
		}
		BiomeSystem.instance.biomeTriggerScene = gameObject.scene;
	}
}