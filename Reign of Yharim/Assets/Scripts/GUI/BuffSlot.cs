using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuffSlot : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI text;
    [SerializeField] public Image image;
    [SerializeField] public Buff buff;

    private void Update()
    {
        text.text = buff.durationInSeconds.ToString();
    }
}
