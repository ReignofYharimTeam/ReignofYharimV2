using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using System.Linq;



public abstract class Wave
{
    public abstract int PointCount{get;}
    public abstract Vector2[] GetPoints(float time);
    public abstract bool CanDelete(float time);
}
public class WaterController : MonoBehaviour
{
    [SerializeField]
    private SpriteShapeController spriteShapeController;
    public BoxCollider2D box;
    private List<Wave> Waves = new();
    public GameObject particleSystem;
    public float center;
    public float widht;
    public float height;
    public float duration;
    public float speed;
    public int wavinessLeft;
    public int wavinessRight;
    public bool add = false;
    public bool resetWater = false;
    
    void Start()
    {
        ResetWaves();
        AddWave(new SurfaceWaves(box.size.x - 2, 0.1f, 1, 10, 0));
    }

    void Update()
    {
        if(resetWater){ResetWaves(); resetWater = false;}
        if(add){AddWave(new DefaultWave(center, widht, height, duration, speed, wavinessLeft, wavinessRight)); add = false;}
    }
    private void FixedUpdate()
    {
        try{SetWaves(Waves.Sum(wave => wave.PointCount));}
        catch(Exception){ ResetWaves(); SetWaves(Waves.Sum(wave => wave.PointCount));}
        Spline waterSpline = spriteShapeController.spline;
        int waterPointsCount = waterSpline.GetPointCount();
        float time = Time.time;
        int j = waterPointsCount - 3;
        for(int i = Waves.Count-1; i >= 0; i--)
        {
            Vector2[] points = Waves[i].GetPoints(time);

            for(int k = points.Length-1; k >= 0; k--)
            {
                    waterSpline.SetPosition(j, new Vector2(0, 0.5f * box.size.y) + points[k]);

                    if(k == 0) waterSpline.SetLeftTangent(j, Vector2.zero);
                    else waterSpline.SetLeftTangent(j, (points[k].x - points[k-1].x)/3 * Vector2.left);

                    if(k == points.Length-1) waterSpline.SetRightTangent(j, Vector2.zero);
                    else waterSpline.SetRightTangent(j, (points[k+1].x - points[k].x)/3 * Vector2.right);
                
                j--;
            }
            
            if(Waves[i].CanDelete(time)) {Waves.RemoveAt(i);}
        }
    }
    public void ResetWaves() 
    { 
        Spline waterSpline = spriteShapeController.spline;
        int waterPointsCount = waterSpline.GetPointCount();
        waterSpline.Clear();
        
        waterSpline.InsertPointAt(0, new Vector2(-0.5f, -0.5f) * box.size);
        waterSpline.InsertPointAt(1, new Vector2(-0.5f, 0.5f) * box.size);
        waterSpline.InsertPointAt(2, new Vector2(0.5f, 0.5f) * box.size);
        waterSpline.InsertPointAt(3, new Vector2(0.5f, -0.5f) * box.size);
        for(int i = 0; i < 4; i++)
        {
            waterSpline.SetTangentMode(i, ShapeTangentMode.Linear);
            waterSpline.SetHeight(i, 0);
        }
    }
    public void SetWaves(int count)
    {
        Spline waterSpline = spriteShapeController.spline;
        int waterPointsCount = waterSpline.GetPointCount();
        float defY = 0.5f * box.size.y;
        if(waterPointsCount - 4 == count) return;
        if(waterPointsCount - 4 < count)
        {
            for(int i = 0; i<count - (waterPointsCount - 4); i++) 
            {
                waterSpline.InsertPointAt(2, new Vector2(i*0.15f, defY));
                waterSpline.SetTangentMode(2, ShapeTangentMode.Continuous);
                waterSpline.SetHeight(2, 0);
            }
        }
        else
        {
            for(int i = 0; i<waterPointsCount - 4 - count; i++) waterSpline.RemovePointAt(2);
        }
    }

    public void OnTriggerEnter2D(Collider2D col)
    {
        AddWave(new DefaultWave(col.bounds.center.x - transform.position.x, 1, 1, 1, 2, 0, 1));
        AddWave(new DefaultWave(col.bounds.center.x - transform.position.x, 1, 1, 1, -2, 1, 0));
        Instantiate(particleSystem, new Vector2(col.bounds.center.x, transform.position.y + box.size.y/2 + 0.9f/2 + 0.05f), new Quaternion{eulerAngles = new Vector3(-90, 0, 0)}, transform);
    }
    
    public void AddWave(Wave wave)
    {
        Waves.Add(wave);        
    }

}

