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
using UnityEngine.Serialization;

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
	EntitySpawning,
	ObjectToggling,
	SFX,
	Music
}

public class EventTrigger : MonoBehaviour
{
	public static bool APRILFOOLS = (DateTime.Now.Day == 1 && DateTime.Now.Month == 4);
	public TriggerType triggerType; // always used
	public SceneField sceneToLoad, sceneToUnload; // used for SceneLoading
	[FormerlySerializedAs("newPlayerPos")] public Vector2 spawningOrPlayerPos; // used for SceneLoading, EntitySpawning, and SFX
	[FormerlySerializedAs("toggleOnExit")] public bool disableOrToggleOnExit = true; // used for ObjectToggling, SFX, and EntitySpawning
	public bool fadeBlack; // used for SceneLoading
	public GameObject objectToToggleOrSpawn; // used for EntitySpawning and ObjectToggling
	public static SpriteRenderer blackscreen; // ONLY ADD TO DefaultTrigger
	public SpriteRenderer blackScreen; // ONLY ADD TO DefaultTrigger
	public EventReference eventReference; // used for SFX and Music

	public void Start()
	{
		if (blackScreen != null)
			blackscreen = blackScreen;
	}
	

	public void Load(string scenetoload = "")
	{
		if (scenetoload == "") //if Load is called without anything, set scenetoload to the variable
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
		if (sceneloaded == false)
		{
			SceneManager.LoadSceneAsync(scenetoload, LoadSceneMode.Additive);
		}
		if (spawningOrPlayerPos != new Vector2(0, 0))
		{
			PlayerScript.instance.gameObject.transform.position = spawningOrPlayerPos;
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
		if (fadeBlack)
		{
			FadeToBlack(true);
		}
		if (triggerType == TriggerType.ObjectToggling)
		{
			objectToToggleOrSpawn.SetActive(false);
		}
		if (triggerType == TriggerType.SceneLoading) 
		{
			if (sceneToUnload.SceneName != "No Scene")
				Unload();
			if (sceneToLoad.SceneName != "No Scene")
				Load();
		}

		if (triggerType == TriggerType.EntitySpawning)
		{		
			if (spawningOrPlayerPos != new Vector2(0, 0))
			{
				Vector3 pos = new Vector3(spawningOrPlayerPos.x, spawningOrPlayerPos.y, objectToToggleOrSpawn.transform.position.z);
				GameObject.Instantiate(objectToToggleOrSpawn, pos, objectToToggleOrSpawn.transform.rotation);
			}
			else
			{	
				GameObject.Instantiate(objectToToggleOrSpawn);// we can set up random location later
			}
			gameObject.SetActive(disableOrToggleOnExit);
		}

		if (triggerType == TriggerType.SFX)
		{
			Vector3 vector3thing = spawningOrPlayerPos;
			AudioManager.instance.PlayOneShot(eventReference, (vector3thing == new Vector3(0, 0, 0)) ? default : vector3thing);
			gameObject.SetActive(disableOrToggleOnExit);
		}
		
		if (fadeBlack)
		{
			FadeToBlack(false);
		}
	}

	public void TriggerExit(Collider2D collision) 
	{
		if (triggerType == TriggerType.ObjectToggling && disableOrToggleOnExit)
		{
			objectToToggleOrSpawn.SetActive(true);
		}

		if (triggerType == TriggerType.Music)
		{
			BiomeSystem.instance.inMusicTrigger = false;
		}
	}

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
		
		if (triggerType == TriggerType.Music)
		{
			BiomeSystem.instance.inMusicTrigger = true;
			AudioManager.instance.PlayMainTheme(eventReference);
		}
	}

	public void FadeToBlack(bool toggle) 
	{
		/*
		Color start = new Color(0,0,0,0);
		Color end = new Color(0,0,0,0);
		if (toggle)
		{
			start = new Color(0,0,0,0);
			end = new Color(0,0,0,1);
		}
		else
		{
			start = new Color(0,0,0,1);
			end = new Color(0,0,0,0);
		}
		for (float t = 0f; t < 2; t += Time.deltaTime) 
		{
			float normalizedTime = t;
			blackscreen.color = Color.Lerp(start, end, normalizedTime);
		}
		blackscreen.color = end;
		*/
		blackscreen.gameObject.SetActive(toggle);
	}
}
