using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingThing : MonoBehaviour
{
	IEnumerator Start()
	{
		GameObject settingsobj = GameObject.Find("[Game Settings]");
		if (settingsobj == null)
		{
			settingsobj = new GameObject { name = "[Game Settings]" };
			settingsobj.AddComponent<GameSettings>();
			DontDestroyOnLoad(settingsobj);
		}
		EventTrigger defl = GameObject.Find("Default Trigger").GetComponent<EventTrigger>();
		defl.Load("_Systems");
		Debug.Log("Systems loaded");
		defl.Load(GameSettings.instance.saveScene, true);
		Debug.Log($"The {GameSettings.instance.saveScene} loaded");
		yield return new WaitForSeconds(1f);
		if (GameSettings.instance.savePosition != new Vector2())
		{
			PlayerScript.instance.gameObject.transform.position = GameSettings.instance.savePosition;
		}
		Debug.Log("Pos set");
		SceneManager.UnloadSceneAsync("Loading");
	}
}
