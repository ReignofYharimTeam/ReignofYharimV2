using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using FMODUnity;
using FMOD.Studio;

#if UNITY_EDITOR
using UnityEditor;
#endif

[System.Serializable]
public class SceneField
{
	[SerializeField]
	private UnityEngine.Object m_SceneAsset;

	[SerializeField]
	private string m_SceneName = "";
	public string SceneName
	{
		get { return m_SceneName; }
	}

	// makes it work with the existing Unity methods (LoadLevel/LoadScene)
	public static implicit operator string( SceneField sceneField )
	{
		return sceneField.SceneName;
	}
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(SceneField))]
public class SceneFieldPropertyDrawer : PropertyDrawer 
{
	public override void OnGUI(Rect _position, SerializedProperty _property, GUIContent _label)
	{
		EditorGUI.BeginProperty(_position, GUIContent.none, _property);
		SerializedProperty sceneAsset = _property.FindPropertyRelative("m_SceneAsset");
		SerializedProperty sceneName = _property.FindPropertyRelative("m_SceneName");
		_position = EditorGUI.PrefixLabel(_position, GUIUtility.GetControlID(FocusType.Passive), _label);
		if (sceneAsset != null)
		{
			sceneAsset.objectReferenceValue = EditorGUI.ObjectField(_position, sceneAsset.objectReferenceValue, typeof(SceneAsset), false); 

			if( sceneAsset.objectReferenceValue != null )
			{
				sceneName.stringValue = (sceneAsset.objectReferenceValue as SceneAsset).name;
			}
		}
		EditorGUI.EndProperty( );
	}
}
#endif

[System.Serializable] public enum TriggerType
{
	SceneLoading,
	CutsceneStarting,
	BiomeDetection,
	EventStarter,
	BossFight
}

public class EventTrigger : MonoBehaviour
{
	public static bool APRILFOOLS = (DateTime.Now.Day == 1 && DateTime.Now.Month == 4);
	public TriggerType triggerType;
	public SceneField sceneToLoad, sceneToUnload;
	public Vector2 newPlayerPos;
	public bool toggleOnExit = true, fadeBlack;
	

	public void Load(string scenetoload = "")
	{
		if (scenetoload == "") //if load is called without anything, set scenetoload to the variable
		{
			scenetoload = sceneToLoad.SceneName;
		}
		Debug.Log($"Loading {scenetoload}");
		bool sceneloaded = false;
		for (int j = 0; j < SceneManager.sceneCount; j++) //sceneloaded will be true if the scene requested to load is already loaded
		{
			Scene loadedScene = SceneManager.GetSceneAt(j);
			if (loadedScene.name == scenetoload)
			{
				sceneloaded = true;
				break;
			}
		}
		if (fadeBlack)
		{
			FadeBlack(true);
		}
		if (sceneloaded == false)
		{
			SceneManager.LoadSceneAsync(scenetoload, LoadSceneMode.Additive);
		}
		if (newPlayerPos != new Vector2(0, 0))
		{
			PlayerScript.instance.gameObject.transform.position = newPlayerPos;
		}
		if (fadeBlack)
		{
			FadeBlack(false);
		}
	}
	
	public void Unload(string scenetounload = "")
	{
		if (scenetounload == "")
		{
			scenetounload = sceneToUnload.SceneName;
		}
		Debug.Log($"Unloading {scenetounload}");
		for (int j = 0; j < SceneManager.sceneCount; j++)
		{
			Scene loadedScene = SceneManager.GetSceneAt(j);
			if (loadedScene.name == scenetounload)
			{
				SceneManager.UnloadSceneAsync(scenetounload);
				break;
			}
		}
	}

	public void TriggerEnter(Collider2D collision) 
	{
		if (triggerType == TriggerType.SceneLoading || triggerType == TriggerType.EventStarter) 
		{
				Unload();
				Load();
		}
	}

	public void TriggerExit(Collider2D collision) {}

	public void TriggerStay(Collider2D collision) 
	{
		if (triggerType == TriggerType.BiomeDetection)	
		{
			int index = gameObject.scene.name.IndexOf("_");
			if (index >= 0)
			{
				BiomeSystem.instance.currentBiome = gameObject.scene.name.Substring(0, index);  // cuts everything past the first _ from the scene name to become the biome name, same as the old system
			}
		}
	}

	public static SpriteRenderer blackScreen;
	public void FadeBlack(bool toggle)
	{
		if (blackScreen == null)
		{
			blackScreen = GameObject.Find("Black Screen").GetComponent<SpriteRenderer>();
		}
		if (toggle)
		{
			while (blackScreen.color.a < 1f)
			{
				blackScreen.color += new Color(0, 0, 0, 1f);
			}
		}
		else
		{
			while (blackScreen.color.a > 0f)
			{
				blackScreen.color -= new Color(0, 0, 0, 1f);
			}
		}
	}
}
