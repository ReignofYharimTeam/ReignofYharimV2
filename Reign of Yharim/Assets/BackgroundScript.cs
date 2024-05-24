using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BackgroundScript : MonoBehaviour
{
    private Material material;
    public GameObject player;
    public Vector2 parallax;
    public Vector2[] points;
    void Start()
    {
        material = GetComponent<SpriteRenderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        //material.SetVector("_Parallax", parallax);
        material.SetVector("_Parallax", new Vector2 (Camera.main.transform.position.x * parallax.x, Camera.main.transform.position.y * parallax.y));
        int i = 1;
        Vector2 prevPoint = Vector2.zero;
        foreach(Vector2 point in points)
        {
            Debug.DrawRay(point, Vector2.up, Color.red);
            if(point.x>transform.position.x - 13.5f)
            {
                material.SetVector("_Point"+i, new Vector2(point.x+Camera.main.transform.position.x * parallax.x, point.y+Camera.main.transform.position.y * parallax.y));
                prevPoint = point;
                print("_Point"+i);
                print(point.x);
                i++;
                if(i == 4) break;
            }
        }

        if(i == 1) 
        {
            material.SetVector("_Point1", new Vector2(points[^2].x+Camera.main.transform.position.x * parallax.x, points[^1].y+Camera.main.transform.position.y * parallax.y));
            material.SetVector("_Point2", new Vector2(points[^1].x+Camera.main.transform.position.x * parallax.x, points[^2].y+Camera.main.transform.position.y * parallax.y));
            material.SetVector("_Point3", new Vector2(points[^1].x+Camera.main.transform.position.x * parallax.x, points[^2].y+Camera.main.transform.position.y * parallax.y));
        }
        else if(i == 2)
        {
            material.SetVector("_Point2", new Vector2(points[^2].x+Camera.main.transform.position.x * parallax.x, points[^2].y+Camera.main.transform.position.y * parallax.y));
            material.SetVector("_Point3", new Vector2(points[^2].x+Camera.main.transform.position.x * parallax.x, points[^2].y+Camera.main.transform.position.y * parallax.y));
        }
        else if(i == 3)
        {
            material.SetVector("_Point3", Vector2.zero);
        }
        
    }
}
