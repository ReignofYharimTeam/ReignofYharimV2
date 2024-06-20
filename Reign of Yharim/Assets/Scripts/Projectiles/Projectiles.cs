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

public abstract class Projectile : MonoBehaviour
{
    float speed { get; } = 1;
    bool canCollideWithWalls { get; } = true;
    bool customTrajectory { get; } = false;
    ProjectileType type { get; } = ProjectileType.EnemyProjectile;
    int pierces { get; } = 0;

    [NonSerialized] Vector2 angle;
    [NonSerialized] bool hasTarget;
    [NonSerialized] NPC target;

    [SerializeField] Rigidbody2D RB;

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
    }

    public virtual void customTrajectoryUpdate() { /*...*/ }
}
