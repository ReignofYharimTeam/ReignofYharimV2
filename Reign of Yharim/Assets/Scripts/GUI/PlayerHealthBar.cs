using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBar : MonoBehaviour
{
    public Image barTexture;
    [SerializeField] [Range(0, 100)] private int barStep = 69;

    private void Update()
    {
        float healthPercent = Mathf.Clamp01(PlayerScript.instance.health / (float)PlayerScript.instance.maxHealth);
        float healthFill = (int)(healthPercent * barStep) / (float)barStep;
        barTexture.fillAmount = healthFill;
    }

}
