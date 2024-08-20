using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.U2D;

public abstract class Wave : UnityEngine.Object
{
    public abstract float Function(float x);
    public abstract bool CanDelete();
    public abstract float GetLeftTangent(float x1, float x2);
    public abstract float GetRightTangent(float x1, float x2); 
}
public class WaterController : MonoBehaviour
{

    private int CornersCount = 2;
    [SerializeField]
    private SpriteShapeController spriteShapeController;

    [SerializeField]
    [Range(1, 500)]
    private int PointCount;
    [SerializeField] private BoxCollider2D box;
    private List<Wave> Waves = new();
    [SerializeField] private GameObject particleSystem;
    void OnValidate()
    {
        SetWaves();
    }
    void Start()
    {
        AddWave(new SurfaceWaves());
    }
    private void SetWaves() { 
        Spline waterSpline = spriteShapeController.spline;
        waterSpline.Clear();
        waterSpline.InsertPointAt(0, -box.size/2);
        waterSpline.InsertPointAt(1, new Vector2(-box.size.x, box.size.y)/2);
        waterSpline.InsertPointAt(2, box.size/2);
        waterSpline.InsertPointAt(3, new Vector2(box.size.x, -box.size.y)/2);

        waterSpline.SetTangentMode(0, ShapeTangentMode.Linear);
        waterSpline.SetTangentMode(1, ShapeTangentMode.Linear);
        waterSpline.SetTangentMode(2, ShapeTangentMode.Linear);
        waterSpline.SetTangentMode(3, ShapeTangentMode.Linear);

        waterSpline.SetHeight(0, 0);
        waterSpline.SetHeight(1, 0);
        waterSpline.SetHeight(2, 0);
        waterSpline.SetHeight(3, 0);

        Vector3 waterTopLeftCorner = waterSpline.GetPosition(1);
        Vector3 waterTopRightCorner = waterSpline.GetPosition(2);
        float waterWidth = waterTopRightCorner.x - waterTopLeftCorner.x;

        float spacingPerWave = waterWidth / (PointCount+1);

        for (int i = PointCount; i > 0 ; i--) {
            int index = CornersCount;

            float xPosition = waterTopLeftCorner.x + (spacingPerWave*i);
            Vector3 wavePoint = new Vector3(xPosition, waterTopLeftCorner.y, waterTopLeftCorner.z);
            waterSpline.InsertPointAt(index, wavePoint);
            waterSpline.SetHeight(index, 0);
            waterSpline.SetCorner(index, false);
            waterSpline.SetTangentMode(index, ShapeTangentMode.Continuous);

        }
    }
    void Update()
    {
        Spline waterSpline = spriteShapeController.spline;
        int waterPointsCount = waterSpline.GetPointCount();
        float defY = waterSpline.GetPosition(1).y;
        for (int i = CornersCount; i < waterPointsCount - CornersCount; i++) 
        {   
            Vector2 prevPos = waterSpline.GetPosition(i-1);
            Vector2 pos = new Vector2(waterSpline.GetPosition(i).x, defY);
            Vector2 nextPos = waterSpline.GetPosition(i+1);
            Vector2 leftTangent = new Vector2((prevPos.x - pos.x)/3, 0);
            Vector2 rightTangent = new Vector2((nextPos.x - pos.x)/3, 0);
            for (int k = Waves.Count-1; k>=0; k--)
            {
                if(Waves[k].CanDelete())
                {
                    Waves.RemoveAt(k);
                    continue;
                }
                pos.y += Waves[k].Function(pos.x);
                leftTangent.y += Waves[k].GetLeftTangent(prevPos.x, pos.x);
                rightTangent.y += Waves[k].GetRightTangent(pos.x, nextPos.x);
                
            }
            waterSpline.SetPosition(i, pos);
            waterSpline.SetRightTangent(i, rightTangent);
            waterSpline.SetLeftTangent(i, leftTangent);
            
        }
        
    }

    public void OnTriggerEnter2D(Collider2D col)
    {
        AddWave(new DefaultWave()
        {
            center = col.bounds.center.x - transform.position.x + 0.1f,
            height = 1,
            width = 1,
            duration = 1,
            speed = 1,
            wavinessRight = 1
        });
        AddWave(new DefaultWave()
        {
            center = col.bounds.center.x - transform.position.x - 0.1f,
            height = 1,
            width = 1,
            duration = 1,
            speed = -1,
            wavinessLeft = 1
        });

        Instantiate(particleSystem, new Vector2(col.bounds.center.x, transform.position.y + box.size.y/2 + 0.9f/2 + 0.05f), new Quaternion{eulerAngles = new Vector3(-90, 0, 0)}, transform);
    }
    private void AddWave(Wave wave)
    {
        Waves.Add(wave);
        
    }
}

