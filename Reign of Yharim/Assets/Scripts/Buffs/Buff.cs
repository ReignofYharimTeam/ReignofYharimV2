using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class GenericBuffFields
{
    public float speedMultiplierPercentage;
    public float maxHealthMultiplierPercentage;
    public float accelerationMultiplierPercentage;
    public float damageMultiplierPercentage;
    public float jumpTimeMultiplierPercentage;
    public float damageReductionMultiplierPercentage;
}

public class Buff : MonoBehaviour
{
    public string BuffID;
    public SpriteRenderer BuffImg;

    [SerializeField] public string BuffName;
    [TextAreaAttribute] public string BuffDescription;
    [SerializeField] public int durationInSeconds = 30;

    [SerializeField] public GenericBuffFields genericBuffFields;

    public virtual void buffActionOnFixedUpdate() { /*...*/ }
    public virtual void buffOnStart() { /*...*/ }
}
