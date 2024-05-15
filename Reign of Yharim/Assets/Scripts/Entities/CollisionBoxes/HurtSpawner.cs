using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HurtSpawner : MonoBehaviour
{
    public NPCHurtbox spawnedHurtBox;

    private void Start()
    {
        //spawnedHurtBox.gameObject.SetActive(false);
    }
    public void EnableHurtBox(float spawnedXKB, float spawnedYKB, float spawnedYKBJumpUp)
    {
        spawnedHurtBox.gameObject.SetActive(true);
        //spawnedHurtBox.XKB = spawnedXKB;
        //spawnedHurtBox.YKB = spawnedYKB;
        //spawnedHurtBox.YKBJumpUp = spawnedYKBJumpUp;

        spawnedHurtBox.transform.position = transform.position;
    }
    public void DisableHurtBox()
    {
        spawnedHurtBox.gameObject.SetActive(false);
    }
}
