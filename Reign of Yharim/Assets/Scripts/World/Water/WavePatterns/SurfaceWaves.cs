using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SurfaceWaves : Wave
{
    public float height = 0.3f;
    public float frequency = 1;
    public float waveSize = 2;

    public SurfaceWaves()//float _size, float _height, float _frequency, float _waveSize, float _center)
    {
        
    }
    public override float GetRightTangent(float P0, float P3)
    {
        return Derivative(P0) * (P3 - P0)/3;
    }
    public override float GetLeftTangent(float P0, float P3)
    {
        return Derivative(P3) * (P0 - P3)/3;
    }
    public override float Function(float x)
    {
        return Mathf.Cos(Time.time/frequency) * height * Mathf.Cos(x/waveSize);
    }
    private float Derivative(float x)
    {
        return Mathf.Cos(Time.time/frequency) * height/waveSize * -Mathf.Sin(x/waveSize);
    }
    public override bool CanDelete() => false;

}
