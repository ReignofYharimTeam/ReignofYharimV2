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
    public int pierces = 0;
    public Rigidbody2D RB;
    public Collider2D col;
    public SpriteRenderer Renderer;


    SpriteRenderer IEntity.SpriteRenderer => Renderer;

    public static PlayerProjectile SpawnPlayerProjectile(PlayerProjectile proj, Vector2 spawnPos, Vector2 angle, NPC target = null)
    {
        GameObject newProjectile = Instantiate(proj.gameObject);
        newProjectile.transform.parent = null;
        PlayerProjectile projClass = newProjectile.GetComponent<PlayerProjectile>();

        SceneManager.MoveGameObjectToScene(newProjectile.gameObject, SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName));
        projClass.target = target;
        projClass.RB.position = spawnPos;
        projClass.RB.velocity = new Vector2(angle.normalized.x * projClass.speed, angle.normalized.y * projClass.speed);
        projClass.transform.rotation = Quaternion.AngleAxis(Mathf.Atan2(angle.normalized.y, angle.normalized.x) * Mathf.Rad2Deg, Vector3.forward);
        projClass.onSpawnIn();
        return projClass;
    }

    public static EnemyProjectile SpawnEnemyProjectile(EnemyProjectile proj, Vector2 spawnPos, Vector2 angle, NPC parentNPC)
    {
        GameObject newProjectile = Instantiate(proj.gameObject);
        newProjectile.transform.parent = null;

        EnemyProjectile projClass = newProjectile.GetComponent<EnemyProjectile>();
        projClass.hurtBox.npcClass = parentNPC;

        SceneManager.MoveGameObjectToScene(newProjectile.gameObject, SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName));
        projClass.RB.position = spawnPos;
        projClass.RB.velocity = new Vector2(angle.normalized.x * projClass.speed, angle.normalized.y * projClass.speed);
        projClass.transform.rotation = Quaternion.AngleAxis(Mathf.Atan2(angle.normalized.y, angle.normalized.x) * Mathf.Rad2Deg, Vector3.forward);
        projClass.onSpawnIn();
        return projClass;
    }

    private void FixedUpdate()
    {
        trajectoryUpdate(Time.deltaTime);
    }

    private void OnDisable()
    {
        Destroy(gameObject);
    }

    private void trajectoryUpdate(float time) 
    {
        AI(time);

        if (Vector2.Distance(RB.position, PlayerScript.instance.position) > 30) Destroy(this.gameObject);
    }
    public virtual void onSpawnIn() { /*...*/ }
    public abstract void AI(float DeltaTime);
}