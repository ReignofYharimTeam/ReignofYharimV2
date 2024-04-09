using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPCHealthBar : MonoBehaviour
{
    public Image barTexture;
    public NPC npcScript;
    [SerializeField] [Range(0, 100)] private int barStep = 69;

    private void Update()
    {
        float healthPercent = Mathf.Clamp01(npcScript.health / (float)npcScript.maxHealth);
        float healthFill = (int)(healthPercent * barStep) / (float)barStep;
        barTexture.fillAmount = healthFill;
    }

}
