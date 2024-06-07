using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Parallax : MonoBehaviour
{
    //private float length; 
    private Vector2 startPos;
    [SerializeField] private Vector2 parallax;
    [SerializeField] private GameObject firstObject;

    private void Start()
    {
        startPos = firstObject.transform.position;
        //length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    private void FixedUpdate()
    {
        //float temp = (Camera.main.transform.position.x * (1 - parallax.x));
        Vector2 distance = new Vector2 (Camera.main.transform.position.x * parallax.x, Camera.main.transform.position.y * parallax.y);

        transform.position = new Vector2(startPos.x + distance.x, startPos.y + distance.y);

        //if (temp > startPos.x + length) startPos.x += length;
        //else if (temp < startPos.x - length) startPos.x -= length;
    }
}
