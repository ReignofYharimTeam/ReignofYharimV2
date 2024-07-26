using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class genericBuffFields
{
    float speedMultiplierPercentage;
    float maxHealthMultiplierPercentage;
    float accelerationMultiplierPercentage;
    float damageMultiplierPercentage;
    float jumpTimeMultiplierPercentage;
}

public abstract class BuffClass : MonoBehaviour
{
    public abstract string BuffID { get; }

    [SerializeField] public string BuffName;
    [TextAreaAttribute] public string BuffDescription;
    [SerializeField] public int durationInSeconds = 30;

    public bool generic = true;
    [SerializeField] genericBuffFields field;

    public virtual void buffActionOnUpdate() { /*...*/ }
}
