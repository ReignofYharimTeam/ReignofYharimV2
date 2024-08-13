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
        particleSystem.trigger.AddCollider(waterController.transform);
    }
    void Update()
    {
        if(!particleSystem.isPlaying) Destroy(gameObject);
    }
    void OnParticleTrigger()
    {
        List<ParticleSystem.Particle> collisionEvents = new(15);
        print(ParticlePhysicsExtensions.GetTriggerParticles(particleSystem, ParticleSystemTriggerEventType.Enter, collisionEvents));
        foreach(ParticleSystem.Particle i in collisionEvents)
        {
            //waterController.AddWave(i.position.x - waterController.transform.position.x, 0.25f, 0.5f, 0.2f, 0);
        }
    }
}
