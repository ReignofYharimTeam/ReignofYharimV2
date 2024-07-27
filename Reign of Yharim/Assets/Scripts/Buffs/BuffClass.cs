using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GenericBuffFields
{
    public float speedMultiplierPercentage;
    public float maxHealthMultiplierPercentage;
    public float accelerationMultiplierPercentage;
    public float damageMultiplierPercentage;
    public float jumpTimeMultiplierPercentage;
}

public abstract class BuffClass : MonoBehaviour
{
    public abstract string BuffID { get; }

    [SerializeField] public string BuffName;
    [TextAreaAttribute] public string BuffDescription;
    [SerializeField] public int durationInSeconds = 30;

    [SerializeField] public GenericBuffFields field;

    public virtual void buffActionOnUpdate() { /*...*/ }
}
