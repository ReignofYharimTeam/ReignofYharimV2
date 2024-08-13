using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SurfaceWaves : Wave
{
    private float size;
    private float height;
    private float frequency;
    private float waveSize;
    private float center;
    public override int PointCount => Mathf.CeilToInt(size/waveSize) + 2;

    public SurfaceWaves(float _size, float _height, float _frequency, float _waveSize, float _center)
    {
        size = _size;
        height = _height;
        frequency = _frequency;
        waveSize = _waveSize;
        center = _center;
    }
    public override Vector2[] GetPoints(float time)
    {
        Vector2[] points = new Vector2[PointCount];
        float cos = height * Mathf.Cos(frequency * time);
        int k = (int)(size/(2*waveSize));
        int j = Mathf.Approximately(k*waveSize, size) ? 0:1;
        for(float i = 0; i<=2*k; i++)
        {
            points[j] = new Vector2(waveSize * (i-k), cos * Mathf.Pow(-1, i-k));
            j++;
        }
        points[0] = new Vector2(-size/2, cos * Mathf.Cos(-size/2 * waveSize * Mathf.PI));
        points[^1] = new Vector2(size/2, cos * Mathf.Cos(size/2 * waveSize * Mathf.PI));

        return points;
    }
    public override bool CanDelete(float time) => false;

}
