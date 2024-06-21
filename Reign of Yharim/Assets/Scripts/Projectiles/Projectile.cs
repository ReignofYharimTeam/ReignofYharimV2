using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;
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
    [SerializeField] int damage;

    [NonSerialized] bool hasTarget;
    [NonSerialized] NPC target;

    
    public static Projectile SpawnProjectile(Projectile proj, Vector2 spawnPos, NPC target)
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
        projClass.RB.position = spawnPos;
        projClass.onSpawnIn();
        return projClass;
    }

    public static Projectile SpawnProjectile(Projectile proj, Vector2 spawnPos, Vector2 angle)
    {
        GameObject newProjectile = Instantiate(proj.gameObject);
        newProjectile.transform.parent = null;

        Projectile projClass = newProjectile.GetComponent<Projectile>();

        projClass.hasTarget = false;

        SceneManager.MoveGameObjectToScene(newProjectile.gameObject, SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName));
        Debug.Log(angle);
        projClass.RB.velocity = new Vector2(angle.normalized.x * projClass.speed, angle.normalized.y * projClass.speed);
        projClass.RB.position = spawnPos;
        projClass.transform.rotation = Quaternion.AngleAxis(Mathf.Atan2(angle.normalized.y, angle.normalized.x) * Mathf.Rad2Deg, Vector3.forward);
        projClass.onSpawnIn();
        return projClass;
    }

    private void FixedUpdate()
    {
        if (!customTrajectory)
        {
            if (hasTarget)
            {
                this.RB.velocity = ((this.RB.position - target.position).normalized * speed);
                this.transform.rotation = Quaternion.AngleAxis(Mathf.Atan2(RB.velocity.normalized.y, RB.velocity.normalized.x) * Mathf.Rad2Deg, Vector3.forward);
            }
            update();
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

    private void OnDisable()
    {
        Destroy(gameObject);
    }

    public virtual void customTrajectoryUpdate() { /*...*/ }
    public virtual void onSpawnIn() { /*...*/ }
    public virtual void update() { /*...*/ }
}
