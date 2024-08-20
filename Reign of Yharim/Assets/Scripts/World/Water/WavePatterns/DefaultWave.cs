using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class DefaultWave : Wave
{
    public float center = 0;
    private float startTime;
    public float height = 0.5f;
    public float width = 0.5f;
    public float duration = 1;
    public float speed = 1;
    public int wavinessLeft = 0;
    public int wavinessRight = 0;

    public DefaultWave()
    {
        startTime = Time.time;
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
        float lifeTime = Time.time - startTime;
        x = (x - speed * lifeTime - center)/width;
        if(x < -(wavinessLeft + 1) * width) return 0;
        if(x > (wavinessRight + 1) * width) return 0;
        float y = Bell(x);
        
        for(int i = 1; i<=wavinessLeft; i++)
        {
            y += Mathf.Pow(-0.5f, i)*Bell(x + i);
        }

        for(int i = 1; i<=wavinessRight; i++)
        {
            y += Mathf.Pow(-0.5f, i)*Bell(x - i);
        }
        
        y *= height * Interp10(lifeTime/duration);

        return y;
    }
    
    public override bool CanDelete() => Interp10((Time.time - startTime)/duration) == 0;
    private float Derivative(float x)
    {
        float lifeTime = Time.time - startTime;
        x = (x - speed * lifeTime - center)/width; 
        if(x < -(wavinessLeft + 1) * width) return 0;
        if(x > (wavinessRight + 1) * width) return 0;
        float y = dBell(x);
        
        for(int i = 1; i<=wavinessLeft; i++)
        {
            y += Mathf.Pow(-0.5f, i)*dBell(x + i);
        }

        for(int i = 1; i<=wavinessRight; i++)
        {
            y += Mathf.Pow(-0.5f, i)*dBell(x - i);
        }
        
        y *= height/width * Interp10(lifeTime/duration);

        return y;
        
    }
    private float Bell(float x) => SmoothStep(x + 1) - SmoothStep(x);
    private float dBell(float x) => dSmoothStep(-x) - dSmoothStep(x);
    private float SmoothStep(float x)
    {
        if(x>0 && x<1) return 3*x*x-2*x*x*x;
        if(x>=1) return 1;
        return 0;
    }
    private float dSmoothStep(float x)
    {
        if(x>0 && x<1) return 6*(x-x*x);
        if(x>=1) return 0;
        return 0;
    }
    private float Interp10(float x) => 1 - SmoothStep(x);
}