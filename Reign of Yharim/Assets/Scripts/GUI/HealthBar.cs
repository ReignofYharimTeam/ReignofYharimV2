using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image barTexture;
    public PlayerScript playerScript;
    [SerializeField] [Range(0, 100)] private int barStep = 69;

    private void Update()
    {
        float healthPercent = Mathf.Clamp01(playerScript.Health.health / (float)playerScript.Health.maxHealth);
        float healthFill = (int)(healthPercent * barStep) / (float)barStep;
        barTexture.fillAmount = healthFill;
    }

}
