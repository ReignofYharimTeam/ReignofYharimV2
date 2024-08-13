using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum CameraType
{
    FollowPlayer,
    JaggedMovement,
    FreeCam,
}

public class CameraControls : MonoBehaviour
{
    public CameraType Type = CameraType.FollowPlayer;
    public Vector2 CamOffSet = Vector2.zero;
    public Vector2 JaggedOffset = Vector2.zero;
    public bool hitstopped = false;
    private bool hitstopJag = false;
    private bool waitJagged = false;

    public float MaxJaggedMovement = 1;

    public static CameraControls instance;

    private void Start()
    {
        instance = this;
    }

    // Update is called once per frame
    private void Update()
    {
        switch (Type)
        {
            case CameraType.FollowPlayer:
                Camera.main.transform.position = new Vector3(PlayerScript.instance.position.x + CamOffSet.x, PlayerScript.instance.position.y + CamOffSet.y, -10);
                break;
            case CameraType.JaggedMovement:
                Camera.main.transform.position = new Vector3(PlayerScript.instance.position.x + CamOffSet.x + JaggedOffset.x, PlayerScript.instance.position.y + CamOffSet.y + JaggedOffset.y, -10);

                StartCoroutine(JaggedMovement());
                break;
        }
    }

    public void Hitstop(float duration, bool flash, bool hitLag, bool screenShake)
    {
        if (!hitstopped)
        {
            hitstopped = true;
            StartCoroutine(hitstop(duration, flash, hitLag, screenShake));
        }
    }

    private IEnumerator hitstop(float duration, bool flash, bool hitLag, bool screenShake)
    {
        Time.timeScale = 0;
        if (flash) PlayerUIManager.Instance.parryOverlay.SetActive(true);
        
        if (screenShake) CameraControls.instance.Type = CameraType.JaggedMovement;
        
        if (hitLag)
        {
            float fromStartOfHitstop = Time.realtimeSinceStartup;
            
            while (fromStartOfHitstop + duration >= Time.realtimeSinceStartup)
            {
                if (hitLag)
                {
                    hitstopJag = !hitstopJag;
                    if (hitstopJag)
                    {
                        Time.timeScale = 1f;
                        yield return new WaitForSecondsRealtime(0.02f);
                    }
                    else
                    {
                        Time.timeScale = 0;
                        yield return new WaitForSecondsRealtime(0.02f);
                    }
                }
            }
        }
        else yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = 1f;
        if (flash) PlayerUIManager.Instance.parryOverlay.SetActive(false);
        CameraControls.instance.Type = CameraType.FollowPlayer;
        hitstopJag = false;
        hitstopped = false;
    }

    private IEnumerator JaggedMovement()
    {
        if (!waitJagged)
        {
            waitJagged = true;
            yield return new WaitForSecondsRealtime(0.02f);

            JaggedOffset = new Vector2(UnityEngine.Random.Range(-MaxJaggedMovement, MaxJaggedMovement), UnityEngine.Random.Range(-MaxJaggedMovement, MaxJaggedMovement));
            waitJagged = false;
        }
    }
}
