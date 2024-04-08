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
		SceneManager.LoadScene("_Systems");
		SceneManager.LoadSceneAsync(GameSettings.instance.playerSpawn.saveScene, LoadSceneMode.Additive);
		PlayerScript.instance.gameObject.transform.position = GameSettings.instance.playerSpawn.savePosition;
	}
    
}
