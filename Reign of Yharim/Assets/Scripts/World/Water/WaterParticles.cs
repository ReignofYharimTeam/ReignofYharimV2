using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterParticles : MonoBehaviour
{
    public ParticleSystem particleSystem;
    public WaterController waterController;
    void Start()
    {
        particleSystem = gameObject.GetComponent<ParticleSystem>();
        waterController = gameObject.GetComponentInParent<WaterController>();
    }
    void Update()
    {
        if(!particleSystem.isPlaying) Destroy(gameObject);
    }
}
