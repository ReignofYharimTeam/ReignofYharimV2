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

public class EventTrigger : MonoBehaviour
{
	public static bool devDebugMode = true; // must be changed in the editor

	public virtual void TriggerEnter() {}

	public virtual void TriggerExit() {}

	public virtual void TriggerStay() {}

	public void Load(string scenetoload)
	{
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
	}
	
	public void Unload(string scenetounload)
	{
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

	public void ToggleScene(string scenetodisable, bool toggle)
	{
		Scene scenetotoggle = SceneManager.GetActiveScene(); // temp
		for (int j = 0; j < SceneManager.sceneCount; j++)
		{
			Scene loadedScene = SceneManager.GetSceneAt(j);
			if (loadedScene.name == scenetodisable)
			{
				scenetotoggle = loadedScene;
				break;
			}
		}
		foreach (GameObject evil in scenetotoggle.GetRootGameObjects())
		{
			if (toggle)
			{
				if (evil.tag != "Was Disabled")
				{
					evil.SetActive(true);
					evil.tag = "Untagged";
				}
				else
				{
					evil.tag = "Untagged";
				}
			}
			
			else
			{
				if (!evil.activeSelf)
				{
					evil.tag = "Was Disabled";
				}
				else
				{
					evil.tag = "Disabled Scene";
					evil.SetActive(false);
				}
			}
		}
	}

	public bool SceneIsActive(string scenetocheck)
	{
		for (int j = 0; j < SceneManager.sceneCount; j++)
		{
			Scene loadedScene = SceneManager.GetSceneAt(j);
			if (loadedScene.name == scenetocheck)
			{
				return true;
			}
		}
		return false;
	}

	public bool SceneIsDisabled(Scene scene)
	{
		foreach (GameObject evil in scene.GetRootGameObjects())
		{
			if ((!evil.activeSelf) && (evil.tag == "Disabled Scene" || evil.tag == "Was Disabled"))
			{
				return true;
			}
		}
		return false;
	}

	public void PurgeDisabled()
	{
		for (int j = 0; j < SceneManager.sceneCount; j++)
		{
			Scene loadedScene = SceneManager.GetSceneAt(j);
			if (SceneIsDisabled(loadedScene))
			{
				Unload(loadedScene.name);
			}
		}
	}
}