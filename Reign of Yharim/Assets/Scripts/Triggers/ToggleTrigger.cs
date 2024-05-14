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

public class ToggleTrigger : EventTrigger
{
	public bool toggleOnExit = true, invertToggle;
	public GameObject objectToToggle;

	public override void TriggerEnter()
	{
		objectToToggle.SetActive(!invertToggle);
	}

	public override void TriggerExit()
	{
		if (toggleOnExit)
		{
			objectToToggle.SetActive(!invertToggle);
		}
	}
}