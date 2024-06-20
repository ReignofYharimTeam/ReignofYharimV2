using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum ProjectileType
{
    EnemyProjectile,
    PlayerProjectile
}

public class Projectile : MonoBehaviour
{
    [SerializeField] float speed = 1;
    [SerializeField] bool canCollideWithWalls = true;
    [SerializeField] bool customTrajectory = false;
    [SerializeField] ProjectileType type = ProjectileType.EnemyProjectile;
    [SerializeField] int pierces = 0;
    [SerializeField] Rigidbody2D RB;
    [SerializeField] Collider2D col;

    [NonSerialized] Vector2 angle;
    [NonSerialized] bool hasTarget;
    [NonSerialized] NPC target;

    
    public static Projectile SpawnProjectile(Projectile proj, NPC target)
    {
        GameObject newProjectile = Instantiate(proj.gameObject);
        newProjectile.transform.parent = null;
        Projectile projClass = newProjectile.GetComponent<Projectile>();

        if (!proj.customTrajectory)
        {
            projClass.hasTarget = true;
            projClass.target = target;
        }

        SceneManager.MoveGameObjectToScene(newProjectile.gameObject, SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName));
        projClass.onSpawnIn();
        return projClass;
    }

    public static Projectile SpawnProjectile(Projectile proj, Vector2 angle)
    {
        GameObject newProjectile = Instantiate(proj.gameObject);
        newProjectile.transform.parent = null;

        Projectile projClass = newProjectile.GetComponent<Projectile>();

        if (!proj.customTrajectory)
        {
            projClass.angle = angle;
        }

        SceneManager.MoveGameObjectToScene(newProjectile.gameObject, SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName));
        projClass.onSpawnIn();
        return projClass;
    }

    private void FixedUpdate()
    {
        if (!customTrajectory)
        {
            if (hasTarget)
            {
                this.RB.position = Vector2.MoveTowards(this.RB.position, target.position, speed * Time.fixedDeltaTime);
            }
            else
            {
                this.RB.velocity = angle;
            }
        }
        else customTrajectoryUpdate();

        switch (type)
        {
            case ProjectileType.EnemyProjectile:
                break;
            case ProjectileType.PlayerProjectile: 
                break;
        }
    }

    public virtual void customTrajectoryUpdate() { /*...*/ }
    public virtual void onSpawnIn() { /*...*/ }
}
