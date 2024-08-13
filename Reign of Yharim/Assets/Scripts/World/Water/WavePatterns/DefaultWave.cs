using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefaultWave : Wave
{
    private float center;
    private float startTime;
    private float height;
    private float width;
    private float duration;
    private float speed;
    private int wavinessLeft;
    private int wavinessRight;
    public override int PointCount{get => 3 + wavinessLeft + wavinessRight;}

    public DefaultWave(float _center, float _width, float _height, float _duration, float _speed, int _wavinessLeft, int _wavinessRight)
    {
        center = _center;
        height = _height;
        width = _width;
        duration = _duration;
        speed = _speed;
        wavinessLeft = _wavinessLeft;
        wavinessRight = _wavinessRight;
        startTime = Time.time;
    }

    public override Vector2[] GetPoints(float time)
    {
        Vector2[] points = new Vector2[PointCount];
        float liveTime = time - startTime;
        float curHeight = height * Interp10(liveTime/duration);


        points[0] = new Vector2(center - (wavinessLeft + 1) * width + speed*(time - startTime), 0);
        
        for(int i = 1; i<=wavinessLeft; i++)
        {
            points[i] = new Vector2(center - width * i + speed*liveTime, curHeight * Mathf.Pow(-0.5f, i));
        }

        points[wavinessLeft + 1] = new Vector2(center + speed * liveTime, curHeight);

        for(int i = 1; i<=wavinessRight; i++)
        {
            points[i + wavinessLeft + 1] = new Vector2(center + width * i + speed*liveTime, curHeight * Mathf.Pow(-0.5f, i));
        }
        points[^1] = new Vector2(center + (wavinessRight + 1) * width + speed*(time - startTime), 0);

        return points;
    }
    public override bool CanDelete(float time) => Interp10((time - startTime)/duration) == 0;
    private float Interp10(float x) => 1 - SmootheStep(x);
    private float SmootheStep(float x)
    {
        if(x>0 && x<1) return 3*x*x-2*x*x*x;
        if(x>=1) return 1;
        return 0;
    }
}