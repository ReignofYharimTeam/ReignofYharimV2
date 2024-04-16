using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class DeathScreen : MonoBehaviour
{
    void Start()
    {	
		GameObject settingsobj = GameObject.Find("[Game Settings]");
		if (settingsobj == null)
		{
			settingsobj = new GameObject { name = "[Game Settings]" };
			settingsobj.AddComponent<GameSettings>();
			DontDestroyOnLoad(settingsobj);
		}
        AudioManager.instance.PlayMainTheme(FMODEvents.instance.Death);
    }

	public void Respawn()
	{
		string thiser = gameObject.scene.name;
		defl.Unload(thiser);
		Debug.Log(thiser);
		EventTrigger defl = GameObject.Find("Default Trigger").GetComponent<EventTrigger>();
		defl.Load("_Systems");
		Debug.Log("Systems loaded");
		defl.Load(GameSettings.instance.saveScene);
		Debug.Log($"The {GameSettings.instance.saveScene} loaded");
		PlayerScript.instance.gameObject.transform.position = GameSettings.instance.savePosition;
		Debug.Log("Pos set");
	}
}
