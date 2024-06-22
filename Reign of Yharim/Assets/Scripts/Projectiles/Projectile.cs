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

public abstract class Projectile : MonoBehaviour, IEntity
{
    public float speed = 1;
    public bool canCollideWithWalls = true;
    public bool customTrajectory = false;
    public ProjectileType type;
    public int pierces = 0;
    public Rigidbody2D RB;
    public Collider2D col;
    public SpriteRenderer Renderer;

    [NonSerialized] private bool hasTarget;
    [NonSerialized] private NPC target;

    SpriteRenderer IEntity.SpriteRenderer => Renderer;

    public static Projectile SpawnPlayerProjectile(Projectile proj, Vector2 spawnPos, NPC target = null)
    {
        GameObject newProjectile = Instantiate(proj.gameObject);
        newProjectile.transform.parent = null;
        Projectile projClass = newProjectile.GetComponent<Projectile>();

        if (!proj.customTrajectory && target)
        {
            projClass.hasTarget = true;
            projClass.target = target;
        }

        SceneManager.MoveGameObjectToScene(newProjectile.gameObject, SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName));
        projClass.RB.position = spawnPos;
        projClass.onSpawnIn();
        return projClass;
    }

    public static Projectile SpawnEnemyProjectile(Projectile proj, Vector2 spawnPos, Vector2 angle)
    {
        GameObject newProjectile = Instantiate(proj.gameObject);
        newProjectile.transform.parent = null;

        Projectile projClass = newProjectile.GetComponent<Projectile>();

        projClass.hasTarget = false;

        SceneManager.MoveGameObjectToScene(newProjectile.gameObject, SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName));
        Debug.Log(angle);
        projClass.RB.velocity = new Vector2(angle.normalized.x * projClass.speed, angle.normalized.y * projClass.speed);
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
        }
        else customTrajectoryUpdate(Time.deltaTime);
    }

    private void OnDisable()
    {
        Destroy(gameObject);
    }

    private void customTrajectoryUpdate(float time) { AI(time); }
    public virtual void onSpawnIn() { /*...*/ }


    public virtual void AI(float DeltaTime) { /*...*/ }
}

public class PlayerProjectile : Projectile
{
    public virtual void onContactWithNPC()
    {
        Debug.Log("contact with npc");
    }

    public override void AI(float DeltaTime)
    {
        if (col.IsTouchingLayers(LayerMask.GetMask("Player"))) onContactWithNPC();
    }
}

public class EnemyProjectile : Projectile
{
    public virtual void onContactWithPlayer()
    {
        Debug.Log("contact with player");
    }

    public override void AI(float DeltaTime)
    {
        if (col.IsTouchingLayers(LayerMask.GetMask("Player"))) onContactWithPlayer();
    }
}