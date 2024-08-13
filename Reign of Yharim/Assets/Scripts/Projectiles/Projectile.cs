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

    public static T SpawnFriendlyProjectile<T>(T proj, Vector2 spawnPos, Vector2 angle, float damage, NPC parentFriendly = null, NPC target = null) where T : FriendlyProjectile //not all friendly projectiles will be shot by the player 
    {
        GameObject newProjectile = Instantiate(proj.gameObject, spawnPos, Quaternion.AngleAxis(Mathf.Atan2(angle.normalized.y, angle.normalized.x) * Mathf.Rad2Deg, Vector3.forward));
        newProjectile.transform.parent = null;

        T projClass = newProjectile.GetComponent<T>();
        projClass.hurtBox.npcClass = parentFriendly;
        projClass.hurtBox.damage = damage;

        if (SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName).isLoaded)
            SceneManager.MoveGameObjectToScene(newProjectile.gameObject, SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName));
        else Debug.LogWarning("No scene found in biomeTriggerScene, setting projectile " + newProjectile.name + " parent to system scene");

        projClass.target = target;
        projClass.RB.velocity = new Vector2(angle.normalized.x * projClass.speed, angle.normalized.y * projClass.speed);
        projClass.onSpawnIn();
        return projClass;
    }

    public static T SpawnHostileProjectile<T>(T proj, Vector2 spawnPos, Vector2 angle, NPC parentNPC, float damage) where T : HostileProjectile
    {
        GameObject newProjectile = Instantiate(proj.gameObject, spawnPos, Quaternion.AngleAxis(Mathf.Atan2(angle.normalized.y, angle.normalized.x) * Mathf.Rad2Deg, Vector3.forward));
        newProjectile.transform.parent = null;

        T projClass = newProjectile.GetComponent<T>();
        projClass.hurtBox.npcClass = parentNPC;
        projClass.hurtBox.damage = damage;

        if (SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName).isLoaded)
            SceneManager.MoveGameObjectToScene(newProjectile.gameObject, SceneManager.GetSceneByName(BiomeSystem.instance.currentScene.SceneName));
        else Debug.LogWarning("No scene found in biomeTriggerScene, setting projectile " + newProjectile.name + " parent to system scene");

        projClass.RB.velocity = new Vector2(angle.normalized.x * projClass.speed, angle.normalized.y * projClass.speed);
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
    public virtual void AI(float DeltaTime) { /*...*/ }
}