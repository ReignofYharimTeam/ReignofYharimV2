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

    public static FriendlyProjectile SpawnFriendlyProjectile(FriendlyProjectile proj, Vector2 spawnPos, Vector2 angle, float damage, NPC parentFriendly = null, NPC target = null) //not all friendly projectiles will be shot by the player 
    {
        GameObject newProjectile = Instantiate(proj.gameObject);
        newProjectile.transform.parent = null;

        FriendlyProjectile projClass = newProjectile.GetComponent<FriendlyProjectile>();
        projClass.hurtBox.npcClass = parentFriendly;
        projClass.hurtBox.damage = damage;

        SceneManager.MoveGameObjectToScene(newProjectile.gameObject, SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName));
        projClass.target = target;
        projClass.RB.position = spawnPos;
        projClass.RB.velocity = new Vector2(angle.normalized.x * projClass.speed, angle.normalized.y * projClass.speed);
        projClass.transform.rotation = Quaternion.AngleAxis(Mathf.Atan2(angle.normalized.y, angle.normalized.x) * Mathf.Rad2Deg, Vector3.forward);
        projClass.onSpawnIn();
        return projClass;
    }

    public static HostileProjectile SpawnHostileProjectile(HostileProjectile proj, Vector2 spawnPos, Vector2 angle, NPC parentNPC, float damage)
    {
        GameObject newProjectile = Instantiate(proj.gameObject);
        newProjectile.transform.parent = null;

        HostileProjectile projClass = newProjectile.GetComponent<HostileProjectile>();
        projClass.hurtBox.npcClass = parentNPC;
        projClass.hurtBox.damage = damage;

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